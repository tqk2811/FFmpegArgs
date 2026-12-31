using FFmpegArgs.Executes.Exceptions;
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
            using Process process = Process.Start(info);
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
    }
}
