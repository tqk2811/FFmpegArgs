using FFmpegArgs.Executes.Exceptions;
using FFmpegArgs.Inputs.Demuxers;
using FFmpegArgs.Test.ProcessTest;

namespace FFmpegArgs.Test.FeatureTest
{
    /// <summary>
    /// Inputs and their maps with the real ffmpeg, the results are read with ffprobe
    /// </summary>
    [TestClass]
    public class InputRenderTest
    {
        string _directory = string.Empty;

        [TestInitialize]
        public void CreateDirectory()
            => _directory = Directory.CreateDirectory(Path.GetFullPath($"{nameof(InputRenderTest)} {Guid.NewGuid():N}")).FullName;

        [TestCleanup]
        public void DeleteDirectory() => Directory.Delete(_directory, true);

        string GetPath(string name) => Path.Combine(_directory, name);

        static FFmpegRenderResult Run(FFmpegArg ffmpegArg) => HardTimeout.Execute(ffmpegArg.Render(), false);

        string Probe(string name, string entries)
        {
            ProcessStartInfo info = new ProcessStartInfo(Path.Combine(AppContext.BaseDirectory, "ffprobe.exe"))
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            foreach (string arg in new[] { "-v", "error", "-count_frames", "-show_entries", $"stream={entries}", "-of", "csv=p=0", GetPath(name) })
                info.ArgumentList.Add(arg);
            using Process process = Process.Start(info)!;
            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();
            Assert.AreEqual(0, process.ExitCode);
            return string.Join(" ", output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries));
        }

        string ProbeCodecs(string name) => Probe(name, "codec_name");

        /// <summary>
        /// A video of one second, mpeg4 with or without aac
        /// </summary>
        string CreateVideo(string name, bool hasAudio)
        {
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            VideoMap video = ffmpegArg.AddVideoInput(hasAudio
                ? new FilterStringInput("color=s=64x64:d=1[out0];sine=d=1[out1]")
                : new FilterStringInput("color=s=64x64:d=1", audioStreamCount: 0));
            VideoFileOutput output = new VideoFileOutput(GetPath(name), video.ImageMaps, video.AudioMaps);
            output.ImageStream.Codec("mpeg4");
            if (hasAudio) output.AudioStream.Codec("aac");
            ffmpegArg.AddOutput(output);
            Run(ffmpegArg).EnsureSuccess();
            return GetPath(name);
        }

        [TestMethod]
        public void VideoWithoutAudio()
        {
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            VideoMap video = ffmpegArg.AddVideoInput(new VideoFileInput(CreateVideo("a.mp4", false), audioStreamCount: 0));
            VideoFileOutput output = new VideoFileOutput(GetPath("b.mkv"), video.ImageMaps, video.AudioMaps).MapAllSubtitles(video);
            output.ImageStream.Codec("copy");
            ffmpegArg.AddOutput(output);

            Run(ffmpegArg).EnsureSuccess();

            Assert.AreEqual("mpeg4", ProbeCodecs("b.mkv"));
        }

        [DataTestMethod]
        [DataRow(true, true, "mpeg4 flac")]
        [DataRow(false, true, "mpeg4")]
        [DataRow(false, false, null)]
        public void AudioMap_OfAnInputWithOrWithoutAudio(bool hasAudio, bool isOptional, string expected)
        {
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            VideoMap video = ffmpegArg.AddVideoInput(new VideoFileInput(CreateVideo("a.mp4", hasAudio)));
            VideoFileOutput output = new VideoFileOutput(GetPath("b.mkv"), video.ImageMaps, video.AudioMaps.Select(x => isOptional ? x.Optional() : x));
            output.ImageStream.Codec("copy");
            output.AudioStream.Codec("flac");
            ffmpegArg.AddOutput(output);

            FFmpegRenderResult result = Run(ffmpegArg);

            if (expected == null)
            {
                Assert.ThrowsException<FFmpegRenderException>(() => result.EnsureSuccess());
                return;
            }
            result.EnsureSuccess();
            Assert.AreEqual(expected, ProbeCodecs("b.mkv"));
        }

        [TestMethod]
        public void OptionalImageMap_IsSkipped()
        {
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            VideoMap video = ffmpegArg.AddVideoInput(new VideoFileInput(CreateVideo("a.mp4", true), imageStreamCount: 2));
            VideoFileOutput output = new VideoFileOutput(GetPath("b.mkv"), [video.ImageMaps.First(), video.ImageMaps.Last().Optional()], video.AudioMaps);
            output.SetOption("-c", "copy");
            ffmpegArg.AddOutput(output);

            Run(ffmpegArg).EnsureSuccess();

            Assert.AreEqual("mpeg4 aac", ProbeCodecs("b.mkv"));
        }

        [DataTestMethod]
        [DataRow(true, "30000/1001,5")]
        [DataRow(false, "30000/1001,1")]
        public void Image2_LoopAndFramerate(bool loop, string expected)
        {
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            ImageMap image = ffmpegArg.AddImagesInput(new ImageFileInput("Resources\\img0.jpg")
                .Image2Demux(d => d.Loop(loop).Framerate(new Rational(30000, 1001)))).First();
            ImageFileOutput output = new ImageFileOutput(GetPath("a.mkv"), image.TrimFilter().EndFrame(5).MapOut);
            output.ImageStream.Codec("mpeg4");
            ffmpegArg.AddOutput(output);

            Run(ffmpegArg).EnsureSuccess();

            Assert.AreEqual(expected, Probe("a.mkv", "r_frame_rate,nb_read_frames"));
        }

        [TestMethod]
        public void Pipes_WithTheNameOfTheFormat()
        {
            using FileStream source = File.OpenRead("Resources\\img0.jpg");
            using (FileStream target = File.Create(GetPath("a.mkv")))
            {
                FFmpegArg ffmpegArg = new FFmpegArg();
                ImageMap image = ffmpegArg.AddImagesInput(new ImagePipeInput(source, "mjpeg")).First();
                ImagePipeOutput output = new ImagePipeOutput(target, "matroska", image);
                output.ImageStream.Codec("copy");
                ffmpegArg.AddOutput(output);
                Run(ffmpegArg).EnsureSuccess();
            }

            Assert.AreEqual("mjpeg", ProbeCodecs("a.mkv"));
        }

        /// <summary>
        /// Without -f ffmpeg detects the format
        /// </summary>
        [TestMethod]
        public void UrlInput_WithoutFormat()
        {
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            VideoMap video = ffmpegArg.AddVideoInput(new VideoUrlInput(new Uri(CreateVideo("a.mp4", false)), audioStreamCount: 0));
            VideoFileOutput output = new VideoFileOutput(GetPath("b.out"), video.ImageMaps, video.AudioMaps).Format("matroska");
            output.ImageStream.Codec("copy");
            ffmpegArg.AddOutput(output);

            Run(ffmpegArg).EnsureSuccess();

            Assert.AreEqual("mpeg4", ProbeCodecs("b.out"));
        }

        [TestMethod]
        public void Rawvideo_FractionalFramerate()
        {
            File.WriteAllBytes(GetPath("a.raw"), new byte[3 * 64 * 64]);
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            ImageMap image = ffmpegArg.AddImagesInput(new ImageFileInput(GetPath("a.raw"))
                .RawvideoDemux(d => d.PixelFormat(PixFmt.gray).VideoSize(new Size(64, 64)).Framerate(new Rational(30000, 1001)))).First();
            ImageFileOutput output = new ImageFileOutput(GetPath("a.mkv"), image);
            output.ImageStream.Codec("mpeg4");
            ffmpegArg.AddOutput(output);

            Run(ffmpegArg).EnsureSuccess();

            Assert.AreEqual("30000/1001,3", Probe("a.mkv", "r_frame_rate,nb_read_frames"));
        }
    }
}
