using FFmpegArgs.Cores.Streams;
using System.Reflection;

namespace FFmpegArgs.Test
{
    /// <summary>
    /// Subtitle streams of inputs and outputs (-map 0:s:0). No ffmpeg execution.
    /// </summary>
    [TestClass]
    public class SubtitleStreamTest
    {
        static void AssertCommand(string expected, FFmpegArg ffmpegArg)
            => Assert.AreEqual(expected, string.Join(" ", ffmpegArg.GetFullCommandline()));

        static FFmpegArg Create(out VideoMap video, out SubtitleMap subtitle)
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            video = ffmpegArg.AddVideoInput(new VideoFileInput("in.mkv", 1, 1, subtitleCount: 2));
            subtitle = ffmpegArg.AddSubtitlesInput(new SubtitleFileInput("vi.srt")).First();
            return ffmpegArg;
        }

        #region Command
        [TestMethod]
        public void SubtitleFile_IntoVideo()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            SubtitleMap sub = ffmpegArg.AddSubtitlesInput(new SubtitleFileInput("vi.srt")).First();
            VideoMap video = ffmpegArg.AddVideoInput(new VideoFileInput("in.mkv", 1, 1, subtitleCount: 2));
            VideoFileOutput output = new VideoFileOutput("out.mp4", video.ImageMaps, video.AudioMaps, [sub]);
            output.SubtitleStreams.First().Codec("mov_text");
            ffmpegArg.AddOutput(output);

            AssertCommand("-i vi.srt -i in.mkv -map 1:v:0 -map 1:a:0 -c:s:0 mov_text -map 0:s:0 out.mp4", ffmpegArg);
            Assert.AreEqual(0, ffmpegArg.Validate().Count);
            Assert.AreEqual(2, video.SubtitleMaps.Count());
            Assert.IsTrue(sub.IsMapped);
        }

        [TestMethod]
        public void SeveralSubtitles_HaveTheirOwnOptions()
        {
            FFmpegArg ffmpegArg = Create(out VideoMap video, out SubtitleMap subtitle);
            VideoFileOutput output = new VideoFileOutput("out.mkv", video.ImageMaps, video.AudioMaps, [.. video.SubtitleMaps, subtitle]);
            SubtitleOutputAVStream[] streams = output.SubtitleStreams.ToArray();
            streams[0].Codec("copy");
            streams[1].Codec("ass").SetOption("-disposition", "default");
            streams[2].Codec("srt").AddOption("-metadata:s", "language=vie");
            ffmpegArg.AddOutput(output);

            AssertCommand("-i in.mkv -i vi.srt -map 0:v:0 -map 0:a:0"
                + " -c:s:0 copy -map 0:s:0"
                + " -c:s:1 ass -disposition:s:1 default -map 0:s:1"
                + " -c:s:2 srt -metadata:s:s:2 language=vie -map 1:s:0 out.mkv", ffmpegArg);
            Assert.AreSame(streams[0], output.SubtitleStream);
            Assert.AreSame(video.SubtitleMaps.First(), output.SubtitleMap);
            Assert.AreSame(subtitle, streams[2].SubtitleMap);
        }

        [TestMethod]
        public void InputStreamOptions_ComeBeforeTheInput()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            VideoFileInput input = new VideoFileInput("in.mkv", subtitleCount: 2);
            input.SubtitleStreams.Last().Codec("dvbsub");
            SubtitleFileInput subtitle = new SubtitleFileInput("vi.srt").SubCharenc("CP1258");
            subtitle.SubtitleStream.SetOption("-sub_charenc_mode", "pre_decoder");
            VideoMap video = ffmpegArg.AddInput(input);
            SubtitleMap map = ffmpegArg.AddInput(subtitle).Single();
            ffmpegArg.AddOutput(new VideoFileOutput("out.mkv", video.ImageMaps.First(), video.AudioMaps.First(), map));

            AssertCommand("-c:s:1 dvbsub -i in.mkv -sub_charenc CP1258 -sub_charenc_mode:s:0 pre_decoder -i vi.srt"
                + " -map 0:v:0 -map 0:a:0 -map 1:s:0 out.mkv", ffmpegArg);
        }

        [TestMethod]
        public void SubtitleOnly_InputAndOutput()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            ffmpegArg.AddOutput(new SubtitleFileOutput("a.vtt", ffmpegArg.AddSubtitlesInput(new SubtitleFileInput("a.srt"))));

            AssertCommand("-i a.srt -map 0:s:0 a.vtt", ffmpegArg);
            Assert.AreEqual(0, ffmpegArg.Validate().Count);
        }

        [TestMethod]
        public void Extract_EverySubtitle()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            foreach (SubtitleMap map in ffmpegArg.AddSubtitlesInput(new SubtitleFileInput("in.mkv", 2)))
                ffmpegArg.AddOutput(new SubtitleFileOutput($"{map.InputAVStream.StreamIndex}.srt", map));

            AssertCommand("-i in.mkv -map 0:s:0 0.srt -map 0:s:1 1.srt", ffmpegArg);
        }

        [TestMethod]
        public void WithFilterGraph()
        {
            FFmpegArg ffmpegArg = Create(out VideoMap video, out SubtitleMap subtitle);
            ffmpegArg.AddOutput(new VideoFileOutput("out.mkv", video.ImageMaps.First().FpsFilter().Fps(25).MapOut, video.AudioMaps.First(), subtitle));

            AssertCommand("-i in.mkv -i vi.srt -filter_complex [0:v:0]fps=fps=25/1[f_0] -map [f_0] -map 0:a:0 -map 1:s:0 out.mkv", ffmpegArg);
            Assert.AreEqual(0, ffmpegArg.Validate().Count);
        }

        [TestMethod]
        public void VideoWithoutAudio()
        {
            FFmpegArg ffmpegArg = Create(out VideoMap video, out SubtitleMap subtitle);
            ffmpegArg.AddOutput(new VideoFileOutput("out.mkv", video.ImageMaps, [], [subtitle]));
            AssertCommand("-i in.mkv -i vi.srt -map 0:v:0 -map 1:s:0 out.mkv", ffmpegArg);
        }

        [TestMethod]
        public void RawMap_ComesAfterTheTypedStreams()
        {
            FFmpegArg ffmpegArg = Create(out VideoMap video, out SubtitleMap subtitle);
            VideoFileOutput output = new VideoFileOutput("out.mkv", video.ImageMaps, video.AudioMaps, [subtitle])
                .Scodec("srt")
                .AddOption("-map", "0:s:1");
            output.SubtitleStream.Codec("ass");
            ffmpegArg.AddOutput(output);

            // the stream of the raw map is s:1, so it does not take the options of the typed one
            AssertCommand("-i in.mkv -i vi.srt -c:s srt -map 0:v:0 -map 0:a:0 -c:s:0 ass -map 1:s:0 -map 0:s:1 out.mkv", ffmpegArg);
        }

        [TestMethod]
        public void PipeAndUrl()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            VideoMap pipe = ffmpegArg.AddInput(new VideoPipeInput(new MemoryStream(), DemuxingFileFormat.matroska, subtitleCount: 1));
            VideoMap url = ffmpegArg.AddInput(new VideoUrlInput(new Uri("http://a/b.ts"), DemuxingFileFormat.mpegts, 1, 1, 1));
            VideoMap concat = ffmpegArg.AddInput(VideoFilesConcatInput.ConcatDemuxer("l.txt", subtitleCount: 1));
            VideoMap protocol = ffmpegArg.AddInput(VideoFilesConcatInput.ConcatProtocol(new[] { "a.ts", "b.ts" }, 1, 1, 1));
            ffmpegArg.AddOutput(new VideoPipeOutput(new MemoryStream(), MuxingFileFormat.matroska,
                pipe.ImageMaps, pipe.AudioMaps, [.. pipe.SubtitleMaps, .. url.SubtitleMaps]));
            ffmpegArg.AddOutput(new VideoUrlOutput(new Uri("srt://a:1"), MuxingFileFormat.mpegts,
                url.ImageMaps.First(), url.AudioMaps.First(), [.. concat.SubtitleMaps, .. protocol.SubtitleMaps]));

            AssertCommand("-f matroska -i pipe:0 -f mpegts -i http://a/b.ts -safe 0 -f concat -i l.txt -i concat:a.ts|b.ts"
                + " -f matroska -map 0:v:0 -map 0:a:0 -map 0:s:0 -map 1:s:0 pipe:1"
                + " -f mpegts -map 1:v:0 -map 1:a:0 -map 2:s:0 -map 3:s:0 srt://a:1", ffmpegArg);
        }

        [TestMethod]
        public void FFplay_HasNoSubtitleArgs()
        {
            FFplayArg ffplayArg = new FFplayArg();
            VideoMap video = ffplayArg.AddInput(new VideoFileInput("a.mkv", subtitleCount: 1));
            video.ImageMaps.First().FpsFilter().Fps(25);

            Assert.AreEqual("0:s:0", video.SubtitleMaps.Single().MapName);
            Assert.AreEqual("-i a.mkv -vst v:0 -vf [in]fps=fps=25/1[out]", string.Join(" ", ffplayArg.GetFullCommandline()));
        }
        #endregion

        #region Optional
        [TestMethod]
        public void Optional_WritesQuestionMark_AndKeepsTheOriginal()
        {
            FFmpegArg ffmpegArg = Create(out VideoMap video, out SubtitleMap subtitle);
            SubtitleMap optional = subtitle.Optional();
            ffmpegArg.AddOutput(new VideoFileOutput("a.mkv", video.ImageMaps, video.AudioMaps, video.SubtitleMaps.Select(x => x.Optional())));
            ffmpegArg.AddOutput(new SubtitleFileOutput("a.srt", subtitle));

            AssertCommand("-i in.mkv -i vi.srt -map 0:v:0 -map 0:a:0 -map 0:s:0? -map 0:s:1? a.mkv -map 1:s:0 a.srt", ffmpegArg);
            Assert.IsTrue(optional.IsOptional);
            Assert.IsTrue(optional.Optional().IsOptional);
            Assert.IsFalse(subtitle.IsOptional);
            Assert.AreEqual("1:s:0", optional.MapName);
        }

        /// <summary>
        /// When ffmpeg skips every map, it selects streams by itself: 0:s:5? wrote subtitle 0.
        /// </summary>
        [TestMethod]
        public void OnlyOptionalMaps_Throws()
        {
            Create(out VideoMap video, out SubtitleMap subtitle);

            Assert.ThrowsException<InvalidOperationException>(() => new SubtitleFileOutput("b.srt", subtitle.Optional()));
            Assert.ThrowsException<InvalidOperationException>(() => new VideoFileOutput("b.mkv", [], [], video.SubtitleMaps.Select(x => x.Optional())));
            new SubtitleFileOutput("b.mks", subtitle, video.SubtitleMaps.First().Optional());
        }

        [TestMethod]
        public void SingleMaps_WithTheSubtitlesOfTheInput()
        {
            FFmpegArg ffmpegArg = Create(out VideoMap video, out SubtitleMap subtitle);
            ImageMap image = video.ImageMaps.First();
            AudioMap audio = video.AudioMaps.First();
            IEnumerable<SubtitleMap> subtitles = video.SubtitleMaps;
            ffmpegArg.AddOutput(new VideoFileOutput("a.mkv", image, audio, subtitles));
            ffmpegArg.AddOutput(new VideoFileOutput("b.mkv", image, audio, [subtitle]));
            ffmpegArg.AddOutput(new VideoFileOutput("c.mkv", image, audio, subtitle));
            Assert.ThrowsException<ArgumentNullException>(() => new VideoFileOutput("d.mkv", image, audio, null));

            AssertCommand("-i in.mkv -i vi.srt -map 0:v:0 -map 0:a:0 -map 0:s:0 -map 0:s:1 a.mkv"
                + " -map 0:v:0 -map 0:a:0 -map 1:s:0 b.mkv -map 0:v:0 -map 0:a:0 -map 1:s:0 c.mkv", ffmpegArg);
        }

        [TestMethod]
        public void NoMap_ThrowsTheCause()
        {
            InvalidOperationException ex = Assert.ThrowsException<InvalidOperationException>(() => new SubtitleFileOutput("b.srt", new SubtitleMap[0]));
            StringAssert.Contains(ex.Message, "at least one map");
        }
        #endregion

        [DataTestMethod]
        [DataRow(Codecs.srt, "subrip")]
        [DataRow(Codecs.ssa, "ass")]
        public void Codec_NameOfAnEncoderOnly_TellsTheCodec(Codecs codec, string expected)
        {
            Create(out _, out SubtitleMap subtitle);
            SubtitleFileOutput output = new SubtitleFileOutput("a.mks", subtitle);

            InvalidException ex = Assert.ThrowsException<InvalidException>(() => output.SubtitleStream.Codec(codec));

            StringAssert.Contains(ex.Message, $"Codecs.{expected}");
            output.SubtitleStream.Codec(Enum.Parse<Codecs>(expected));
        }

        #region MapAllSubtitles
        [TestMethod]
        public void MapAllSubtitles_ComesAfterTheStreams()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            SubtitleMap subtitle = ffmpegArg.AddSubtitlesInput(new SubtitleFileInput("vi.srt")).First();
            VideoMap video = ffmpegArg.AddVideoInput(new VideoFileInput("in.mkv"));
            VideoFileOutput output = new VideoFileOutput("out.mkv", video.ImageMaps, video.AudioMaps, [subtitle])
                .MapAllSubtitles(video)
                .CopySubtitle();
            output.SubtitleStream.Codec("ass");
            ffmpegArg.AddOutput(output);

            AssertCommand("-i vi.srt -i in.mkv -c:s copy -map 1:v:0 -map 1:a:0 -c:s:0 ass -map 0:s:0 -map 1:s? out.mkv", ffmpegArg);
        }

        [TestMethod]
        public void MapAllSubtitles_WrongMaps_Throws()
        {
            FFmpegArg ffmpegArg = Create(out VideoMap video, out SubtitleMap subtitle);
            VideoMap second = ffmpegArg.AddVideoInput(new VideoFileInput("second.mkv"));
            VideoMap other = new FFmpegArg().AddVideoInput(new VideoFileInput("other.mkv"));
            VideoFileOutput output = new VideoFileOutput("out.mkv", video.ImageMaps, video.AudioMaps, [subtitle]);
            VideoFileOutput withSubtitles = new VideoFileOutput("out.mkv", video.ImageMaps, video.AudioMaps, video.SubtitleMaps);

            Assert.ThrowsException<ArgumentNullException>(() => output.MapAllSubtitles(null));
            Assert.ThrowsException<ArgumentException>(() => output.MapAllSubtitles(new VideoMap(video.ImageMaps, second.AudioMaps)));
            Assert.ThrowsException<ArgumentException>(() => output.MapAllSubtitles(new VideoMap([video.ImageMaps.First().ScaleFilter().W("64").MapOut], [])));
            Assert.ThrowsException<InvalidOperationException>(() => output.MapAllSubtitles(other));
            Assert.ThrowsException<InvalidOperationException>(() => withSubtitles.MapAllSubtitles(video));
            Assert.AreEqual(0, output.RepeatedOptions.Count);

            output.MapAllSubtitles(video).MapAllSubtitles(second);
            Assert.ThrowsException<InvalidOperationException>(() => output.MapAllSubtitles(video));
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Calls without subtitles must neither become ambiguous nor change their command
        /// </summary>
        [TestMethod]
        public void OutputConstructors_WithoutSubtitles_StillCompile()
        {
            const string Expected = "-map 0:v:0 -map 0:a:0";
            FFmpegArg ffmpegArg = Create(out VideoMap video, out _);
            ImageMap image = video.ImageMaps.First();
            AudioMap audio = video.AudioMaps.First();
            List<ImageMap> images = new List<ImageMap>() { image };
            List<AudioMap> audios = new List<AudioMap>() { audio };
            Uri url = new Uri("http://a");
            VideoOutputArgs(new VideoFileOutput("a", image, audio));
            VideoOutputArgs(new VideoFileOutput("a", video.ImageMaps, video.AudioMaps));
            VideoOutputArgs(new VideoFileOutput("a", new[] { image }, new[] { audio }));
            VideoOutputArgs(new VideoFileOutput("a", images, audios));
            VideoOutputArgs(new VideoFileOutput("a", images, new[] { audio }));
            VideoOutputArgs(new VideoFileOutput("a", new[] { image }, audios));
            VideoOutputArgs(new VideoFileOutput("a", [image], [audio]));
            VideoOutputArgs(new VideoFileOutput("a", [image], audios));
            VideoOutputArgs(new VideoFileOutput("a", new[] { image }, [audio]));
            VideoOutputArgs(new VideoFileOutput(filePath: "a", audioMaps: audios, imageMaps: images));
            VideoOutputArgs(new VideoFileOutput(filePath: "a", audioMap: audio, imageMap: image));
            VideoOutputArgs(new VideoPipeOutput(Stream.Null, MuxingFileFormat.mpegts, image, audio));
            VideoOutputArgs(new VideoPipeOutput(Stream.Null, MuxingFileFormat.mpegts, images, audios));
            VideoOutputArgs(new VideoPipeOutput(Stream.Null, MuxingFileFormat.mpegts, new[] { image }, new[] { audio }));
            VideoOutputArgs(new VideoPipeOutput(Stream.Null, MuxingFileFormat.mpegts, [image], [audio]));
            VideoOutputArgs(new VideoUrlOutput(url, MuxingFileFormat.mpegts, image, audio));
            VideoOutputArgs(new VideoUrlOutput(url, MuxingFileFormat.mpegts, images, audios));
            VideoOutputArgs(new VideoUrlOutput(url, MuxingFileFormat.mpegts, new[] { image }, new[] { audio }));
            VideoOutputArgs(new VideoUrlOutput(url, MuxingFileFormat.mpegts, [image], [audio]));
            _ = new VideoMap(images, audios);
            _ = new VideoMap(new[] { image }, new[] { audio });
            _ = new VideoMap([image], [audio]);

            static void VideoOutputArgs(Cores.Outputs.VideoOutput output)
            {
                Assert.AreEqual(Expected, string.Join(" ", output.GetAVStreamArgs()));
                Assert.AreEqual(0, output.SubtitleStreams.Count());
                Assert.AreEqual(0, output.SubtitleMaps.Count());
                Assert.ThrowsException<InvalidOperationException>(() => output.SubtitleStream);
            }
        }

        [TestMethod]
        public void OutputConstructors_WithSubtitles()
        {
            FFmpegArg ffmpegArg = Create(out VideoMap video, out SubtitleMap sub);
            ImageMap image = video.ImageMaps.First();
            AudioMap audio = video.AudioMaps.First();
            List<SubtitleMap> subs = new List<SubtitleMap>() { sub };
            AssertArgs(new VideoFileOutput("a", image, audio, sub));
            AssertArgs(new VideoFileOutput("a", image, audio, [sub]));
            AssertArgs(new VideoFileOutput("a", image, audio, new[] { sub }));
            AssertArgs(new VideoFileOutput("a", video.ImageMaps, video.AudioMaps, [sub]));
            AssertArgs(new VideoFileOutput("a", video.ImageMaps, video.AudioMaps, subs));
            AssertArgs(new VideoFileOutput("a", new[] { image }, new[] { audio }, new[] { sub }));
            AssertArgs(new VideoFileOutput("a", [image], [audio], [sub]));
            AssertArgs(new VideoFileOutput("a", [image], video.AudioMaps, subs));
            AssertArgs(new VideoPipeOutput(Stream.Null, MuxingFileFormat.mpegts, image, audio, sub));
            AssertArgs(new VideoPipeOutput(Stream.Null, MuxingFileFormat.mpegts, [image], [audio], [sub]));
            AssertArgs(new VideoUrlOutput(new Uri("http://a"), MuxingFileFormat.mpegts, image, audio, sub));
            AssertArgs(new VideoUrlOutput(new Uri("http://a"), MuxingFileFormat.mpegts, video.ImageMaps, video.AudioMaps, subs));
            foreach (SubtitleFileOutput output in new[]
            {
                new SubtitleFileOutput("a", sub), new SubtitleFileOutput("a", [sub]),
                new SubtitleFileOutput("a", new[] { sub }), new SubtitleFileOutput("a", subs),
            })
                Assert.AreEqual("-map 1:s:0 a", string.Join(" ", output.GetAllArgs()));

            static void AssertArgs(Cores.Outputs.VideoOutput output)
                => Assert.AreEqual("-map 0:v:0 -map 0:a:0 -map 1:s:0", string.Join(" ", output.GetAVStreamArgs()));
        }

        [TestMethod]
        public void SubtitleCount_IsZeroByDefault()
        {
            foreach (VideoInput input in new VideoInput[]
            {
                new VideoFileInput("a"), new VideoFileInput("a", 2), new VideoFileInput("a", 2, 3), new VideoFileInput("a", audioStreamCount: 2),
                new VideoPipeInput(Stream.Null, DemuxingFileFormat.mpegts, 1, 1),
                new VideoUrlInput(new Uri("http://a"), DemuxingFileFormat.mpegts, 1, 1),
                VideoFilesConcatInput.ConcatProtocol(new[] { "a" }, 1, 1), VideoFilesConcatInput.ConcatDemuxer("a", true, 1, 1),
                VideoFilesConcatInput.FromFilesSearch("a", 1, 1), new FilterStringInput("testsrc", 1, 1),
            })
                Assert.AreEqual(0, new FFmpegArg().AddInput(input).SubtitleMaps.Count());
        }

        [TestMethod]
        public void InvalidArguments_Throw()
        {
            FFmpegArg ffmpegArg = Create(out VideoMap video, out SubtitleMap sub);
            SubtitleFileInput input = new SubtitleFileInput("a.srt");
            ffmpegArg.AddSubtitlesInput(input);
            Assert.ThrowsException<InvalidOperationException>(() => ffmpegArg.AddSubtitlesInput(input));
            Assert.ThrowsException<ArgumentNullException>(() => ffmpegArg.AddSubtitlesInput(null));
            Assert.ThrowsException<ArgumentNullException>(() => new SubtitleFileInput(""));
            Assert.ThrowsException<InvalidRangeException>(() => new SubtitleFileInput("a", 0));
            Assert.ThrowsException<InvalidRangeException>(() => new VideoFileInput("a", subtitleCount: -1));
            Assert.ThrowsException<ArgumentNullException>(() => new SubtitleFileOutput("", sub));
            Assert.ThrowsException<InvalidOperationException>(() => new SubtitleFileOutput("a"));
            Assert.ThrowsException<ArgumentNullException>(() => new VideoFileOutput("a", video.ImageMaps, video.AudioMaps, (IEnumerable<SubtitleMap>)null));
            Assert.ThrowsException<ArgumentNullException>(() => new VideoFileOutput("a", video.ImageMaps, video.AudioMaps, [null]));

            SubtitleMap other = new FFmpegArg().AddSubtitlesInput(new SubtitleFileInput("b.srt")).First();
            Assert.ThrowsException<InvalidOperationException>(() => new VideoFileOutput("a", video.ImageMaps, video.AudioMaps, [other]));
            Assert.ThrowsException<InvalidOperationException>(() => new VideoMap(video.ImageMaps, video.AudioMaps, [other]));
            Assert.ThrowsException<InvalidOperationException>(() => ffmpegArg.AddOutput(new SubtitleFileOutput("a", other)));
        }
        #endregion

        #region What does not compile
        [TestMethod]
        public void NoFilter_TakesSubtitles()
        {
            Assembly[] assemblies = Directory.GetFiles(AppContext.BaseDirectory, "FFmpegArgs.Filters*.dll")
                .Select(x => Assembly.Load(Path.GetFileNameWithoutExtension(x))).ToArray();
            Assert.IsTrue(assemblies.Length > 10);
            MethodBase[] methods = assemblies.SelectMany(x => x.GetExportedTypes())
                .SelectMany(x => x.GetConstructors().Concat<MethodBase>(x.GetMethods()))
                .ToArray();
            Assert.IsTrue(methods.Any(x => x.GetParameters().Any(y => Accepts(y.ParameterType, typeof(ImageMap)))));

            Assert.AreEqual("", string.Join("\n", methods
                .Where(x => x.GetParameters().Any(y => Accepts(y.ParameterType, typeof(SubtitleMap))))
                .Select(x => $"{x.DeclaringType}.{x}")));
        }

        /// <summary>
        /// Methods of video or audio streams must not be offered on subtitle streams
        /// </summary>
        [TestMethod]
        public void StreamExtensions_OfSubtitles()
        {
            Assert.AreEqual("Bsf, Codec, Delay, Disposition, Frames, MapMetadata, Metadata, Tag, Threads", GetExtensions(typeof(SubtitleOutputAVStream)));
            Assert.AreEqual("Codec, Threads", GetExtensions(typeof(SubtitleInputAVStream)));

            static string GetExtensions(Type type) => string.Join(", ",
                new[] { typeof(CodecOptionsExtension).Assembly, typeof(ImageEncoderExtensions).Assembly }
                    .SelectMany(x => x.GetExportedTypes())
                    .SelectMany(x => x.GetMethods(BindingFlags.Public | BindingFlags.Static))
                    .Where(x => x.IsDefined(typeof(System.Runtime.CompilerServices.ExtensionAttribute), false))
                    .Where(x => Accepts(x.GetParameters()[0].ParameterType, type))
                    .Select(x => x.Name).Distinct().OrderBy(x => x, StringComparer.Ordinal));
        }

        static bool Accepts(Type parameter, Type argument)
        {
            if (parameter == typeof(object)) return false;
            if (parameter.IsArray) return Accepts(parameter.GetElementType(), argument);
            if (parameter.IsGenericParameter)
            {
                Type[] constraints = parameter.GetGenericParameterConstraints();
                return constraints.Length > 0 && constraints.All(x => x.IsAssignableFrom(argument));
            }
            if (parameter.IsGenericType && typeof(IEnumerable).IsAssignableFrom(parameter))
                return parameter.GetGenericArguments().Any(x => Accepts(x, argument));
            return parameter.IsAssignableFrom(argument);
        }
        #endregion
    }
}
