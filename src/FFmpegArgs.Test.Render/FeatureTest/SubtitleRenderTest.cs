using System.Text;
using FFmpegArgs.Executes.Exceptions;
using FFmpegArgs.Test.ProcessTest;

namespace FFmpegArgs.Test.FeatureTest
{
    /// <summary>
    /// Typed subtitle streams with the real ffmpeg, the results are read with ffprobe
    /// </summary>
    [TestClass]
    public class SubtitleRenderTest
    {
        string _directory = string.Empty;

        [TestInitialize]
        public void CreateDirectory()
        {
            _directory = Directory.CreateDirectory(Path.GetFullPath($"{nameof(SubtitleRenderTest)} {Guid.NewGuid():N}")).FullName;
            WriteSrt("vi.srt", "xin chào");
            WriteSrt("en.srt", "hello");
        }

        [TestCleanup]
        public void DeleteDirectory() => Directory.Delete(_directory, true);

        string GetPath(string name) => Path.Combine(_directory, name);

        void WriteSrt(string name, string text, Encoding encoding = null)
            => File.WriteAllText(GetPath(name), $"1\n00:00:00,000 --> 00:00:00,900\n{text}\n", encoding ?? new UTF8Encoding(false));

        static VideoMap AddTestVideo(FFmpegArg ffmpegArg)
            => ffmpegArg.AddVideoInput(new FilterStringInput("color=s=64x64:d=1[out0];sine=d=1[out1]"));

        SubtitleMap AddSrt(FFmpegArg ffmpegArg, string name)
            => ffmpegArg.AddSubtitlesInput(new SubtitleFileInput(GetPath(name))).First();

        static FFmpegRenderResult Run(FFmpegArg ffmpegArg) => HardTimeout.Execute(ffmpegArg.Render(), false);

        /// <summary>
        /// ex: mpeg4 aac mov_text,vie
        /// </summary>
        string Probe(string name)
        {
            ProcessStartInfo info = new ProcessStartInfo(Path.Combine(AppContext.BaseDirectory, "ffprobe.exe"))
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            foreach (string arg in new[] { "-v", "error", "-show_entries", "stream=codec_name:stream_tags=language", "-of", "csv=p=0", GetPath(name) })
                info.ArgumentList.Add(arg);
            using Process process = Process.Start(info);
            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();
            Assert.AreEqual(0, process.ExitCode);
            return string.Join(" ", output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries));
        }

        /// <summary>
        /// mkv with the subtitles vi.srt and en.srt
        /// </summary>
        string CreateMkv()
        {
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            VideoMap video = AddTestVideo(ffmpegArg);
            VideoFileOutput output = new VideoFileOutput(GetPath("two.mkv"), video.ImageMaps, video.AudioMaps, [AddSrt(ffmpegArg, "vi.srt"), AddSrt(ffmpegArg, "en.srt")]);
            output.ImageStream.Codec("mpeg4");
            output.AudioStream.Codec("aac");
            output.CopySubtitle();
            ffmpegArg.AddOutput(output);
            Run(ffmpegArg).EnsureSuccess();
            return GetPath("two.mkv");
        }

        [DataTestMethod]
        [DataRow("a.mp4", "mov_text", "mov_text")]
        [DataRow("a.mkv", "copy", "subrip")]
        public void Srt_IntoVideo(string name, string codec, string expected)
        {
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            SubtitleMap subtitle = AddSrt(ffmpegArg, "vi.srt");
            VideoMap video = AddTestVideo(ffmpegArg);
            VideoFileOutput output = new VideoFileOutput(GetPath(name), video.ImageMaps, video.AudioMaps, [subtitle]);
            output.ImageStream.Codec("mpeg4");
            output.AudioStream.Codec("aac");
            output.SubtitleStreams.First().Codec(codec).AddOption("-metadata:s", "language=vie");
            ffmpegArg.AddOutput(output);

            Run(ffmpegArg).EnsureSuccess();

            string streams = Probe(name);
            StringAssert.StartsWith(streams, "mpeg4");
            StringAssert.EndsWith(streams, $"{expected},vie");
            Assert.AreEqual(3, streams.Split(' ').Length, streams);
            StringAssert.Contains(Extract(name, 1, 0), "xin chào");
        }

        [TestMethod]
        public void TwoSubtitles_WithDifferentCodecs()
        {
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            VideoMap video = ffmpegArg.AddVideoInput(new VideoFileInput(CreateMkv(), 1, 1, subtitleCount: 2));
            VideoFileOutput output = new VideoFileOutput(GetPath("b.mkv"), video.ImageMaps, video.AudioMaps, video.SubtitleMaps);
            output.ImageStream.Codec("copy");
            output.AudioStream.Codec("copy");
            output.SubtitleStreams.First().Codec("ass");
            output.SubtitleStreams.Last().Codec("webvtt");
            ffmpegArg.AddOutput(output);

            Run(ffmpegArg).EnsureSuccess();

            Assert.AreEqual("mpeg4 aac ass webvtt", Probe("b.mkv"));
        }

        [TestMethod]
        public void RawMap_IsTheNextSubtitle()
        {
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            VideoMap video = ffmpegArg.AddVideoInput(new VideoFileInput(CreateMkv(), subtitleCount: 1));
            VideoFileOutput output = new VideoFileOutput(GetPath("b.mkv"), video.ImageMaps.First(), video.AudioMaps.First(), video.SubtitleMaps.First().Optional())
                .Scodec("srt")
                .AddOption("-map", "0:s:1");
            output.SubtitleStream.Codec("ass");
            ffmpegArg.AddOutput(output);

            Run(ffmpegArg).EnsureSuccess();

            StringAssert.EndsWith(Probe("b.mkv"), " ass subrip");
        }

        [DataTestMethod]
        [DataRow(true, "mpeg4 aac subrip subrip")]
        [DataRow(false, "mpeg4 aac")]
        public void MapAllSubtitles(bool hasSubtitles, string expected)
        {
            string file = CreateMkv();
            if (!hasSubtitles)
            {
                FFmpegArg copy = new FFmpegArg(true);
                VideoMap source = copy.AddVideoInput(new VideoFileInput(file));
                VideoFileOutput target = new VideoFileOutput(file = GetPath("none.mkv"), source.ImageMaps, source.AudioMaps);
                target.SetOption("-c", "copy");
                copy.AddOutput(target);
                Run(copy).EnsureSuccess();
            }
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            VideoMap video = ffmpegArg.AddVideoInput(new VideoFileInput(file));
            VideoFileOutput output = new VideoFileOutput(GetPath("b.mkv"), video.ImageMaps, video.AudioMaps).MapAllSubtitles(video);
            output.SetOption("-c", "copy");
            ffmpegArg.AddOutput(output);

            Run(ffmpegArg).EnsureSuccess();

            Assert.AreEqual(expected, Probe("b.mkv"));
        }

        [TestMethod]
        public void Extract_OneSubtitle()
        {
            CreateMkv();
            string vi = Extract("two.mkv", 2, 0), en = Extract("two.mkv", 2, 1);
            StringAssert.Contains(vi, "xin chào");
            StringAssert.Contains(en, "hello");
            Assert.IsFalse(en.Contains("xin", StringComparison.Ordinal));
        }

        string Extract(string name, int count, int index)
        {
            string file = GetPath($"extracted{index}.srt");
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            SubtitleMap map = ffmpegArg.AddSubtitlesInput(new SubtitleFileInput(GetPath(name), count)).ElementAt(index);
            ffmpegArg.AddOutput(new SubtitleFileOutput(file, map));
            Run(ffmpegArg).EnsureSuccess();
            return File.ReadAllText(file);
        }

        [DataTestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void MissingSubtitle(bool isOptional)
        {
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            VideoMap video = ffmpegArg.AddVideoInput(new VideoFileInput(CreateMkv(), subtitleCount: 3));
            SubtitleMap missing = video.SubtitleMaps.Last();
            VideoFileOutput output = new VideoFileOutput(GetPath("b.mkv"), video.ImageMaps, video.AudioMaps,
                [video.SubtitleMaps.First(), isOptional ? missing.Optional() : missing]);
            output.SubtitleStreams.Last().Codec("ass");
            ffmpegArg.AddOutput(output);

            FFmpegRenderResult result = Run(ffmpegArg);

            if (isOptional)
            {
                result.EnsureSuccess();
                Assert.AreEqual(3, Probe("b.mkv").Split(' ').Length);
            }
            else Assert.ThrowsException<FFmpegRenderException>(() => result.EnsureSuccess());
        }

        [TestMethod]
        public void SubCharenc_DecodesTheFile()
        {
            WriteSrt("latin.srt", "café", Encoding.Latin1);
            FFmpegArg ffmpegArg = new FFmpegArg(true);
            SubtitleMap map = ffmpegArg.AddSubtitlesInput(new SubtitleFileInput(GetPath("latin.srt")).SubCharenc("CP1252")).First();
            ffmpegArg.AddOutput(new SubtitleFileOutput(GetPath("utf8.vtt"), map));

            Run(ffmpegArg).EnsureSuccess();

            StringAssert.Contains(File.ReadAllText(GetPath("utf8.vtt")), "café");
        }
    }
}
