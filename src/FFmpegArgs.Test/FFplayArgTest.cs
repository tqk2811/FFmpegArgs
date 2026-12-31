using FFmpegArgs.Filters.AudioSinks;
using FFmpegArgs.Filters.Generated;
using FFmpegArgs.Filters.VideoSinks;

namespace FFmpegArgs.Test
{
    /// <summary>
    /// ffplay has no -filter_complex: the graph is split into -vf and -af, open ends are labelled [in] and [out].
    /// </summary>
    [TestClass]
    public class FFplayArgTest
    {
        static void AssertArgs(IEnumerable<string> actual, params string[] expected)
            => Assert.AreEqual(string.Join("\n", expected), string.Join("\n", actual));

        static void AssertInvalid(FFplayArg ffplayArg, params string[] messageParts)
        {
            InvalidOperationException ex = Assert.ThrowsException<InvalidOperationException>(() => ffplayArg.GetFullCommandline());
            foreach (string part in messageParts)
                Assert.IsTrue(ex.Message.Contains(part, StringComparison.Ordinal), $"'{part}' not found in: {ex.Message}");
        }

        static void SplitMirror(ImageMap input)
        {
            var maps = input.ScaleFilter().W("160").H("120").MapOut.SplitFilter(2).MapsOut.ToArray();
            maps[0].HstackFilter(maps[1].FpsFilter().Fps(10).MapOut);
        }

        [TestMethod]
        public void NoFilter_OnlyGlobalAndInputArgs()
        {
            FFplayArg ffplayArg = new FFplayArg().AutoExit().Volume(50);
            ffplayArg.AddInput(new VideoFileInput("a.mp4"));
            AssertArgs(ffplayArg.GetFullCommandline(), "-autoexit", "-volume", "50", "-i", "a.mp4");
            Assert.IsNull(ffplayArg.GetVideoFilterArgs());
            Assert.IsNull(ffplayArg.GetAudioFilterArgs());
        }

        [TestMethod]
        public void VideoAndAudioFilters_AreSplitIntoVfAndAf()
        {
            FFplayArg ffplayArg = new FFplayArg();
            VideoMap video = ffplayArg.AddInput(new VideoFileInput("a.mp4"));
            // interleaved on purpose
            ImageMap scaled = video.ImageMaps.First().ScaleFilter().W("160").H("120").MapOut;
            AudioMap quiet = video.AudioMaps.First().VolumeFilter("0.5").MapOut;
            scaled.FpsFilter().Fps(10);
            quiet.AtempoFilter();

            AssertArgs(ffplayArg.GetFullCommandline(),
                "-i", "a.mp4",
                "-vst", "v:0", "-vf", "[in]scale=w=160:h=120,fps=fps=10/1[out]",
                "-ast", "a:0", "-af", "[in]volume=volume=0.5,atempo[out]");
        }

        [TestMethod]
        public void BranchedGraph_WithChain()
        {
            FFplayArg ffplayArg = new FFplayArg();
            SplitMirror(ffplayArg.AddInput(new ImageFileInput("a.png")).First());
            Assert.AreEqual(
                "[in]scale=w=160:h=120,split=outputs=2[f_1_0][f_1_1];[f_1_1]fps=fps=10/1[f_2];[f_1_0][f_2]hstack=inputs=2[out]",
                ffplayArg.GetVideoFilterArgs());
        }

        [TestMethod]
        public void BranchedGraph_WithoutChain()
        {
            FFplayArg ffplayArg = new FFplayArg();
            SplitMirror(ffplayArg.AddInput(new ImageFileInput("a.png")).First());
            string expected = "[in]scale=w=160:h=120[f_0];[f_0]split=outputs=2[f_1_0][f_1_1];[f_1_1]fps=fps=10/1[f_2];[f_1_0][f_2]hstack=inputs=2[out]";
            Assert.AreEqual(expected, ffplayArg.GetVideoFilterArgs(useChain: false));
            CollectionAssert.Contains(ffplayArg.GetFullCommandline(false).ToArray(), expected);
        }

        [TestMethod]
        public void SourceFilterInsideGraph_IsAllowed()
        {
            FFplayArg ffplayArg = new FFplayArg();
            ImageMap input = ffplayArg.AddInput(new ImageFileInput("a.png")).First();
            ImageMap color = ((IImageFilterGraph)ffplayArg.FilterGraph).ColorFilter().Color(Color.Red).MapOut;
            color.OverlayFilter(input);
            Assert.AreEqual("[f_0][in]overlay[out];color=c=0xFF0000FF[f_0]", ffplayArg.GetVideoFilterArgs());
        }

        [TestMethod]
        public void SinkFilterInsideGraph_IsNotAnOpenOutput()
        {
            FFplayArg ffplayArg = new FFplayArg();
            var maps = ffplayArg.AddInput(new ImageFileInput("a.png")).First().SplitFilter(2).MapsOut.ToArray();
            maps[0].NullsinkFilter();
            Assert.AreEqual("[in]split=outputs=2[f_0_0][out];[f_0_0]nullsink", ffplayArg.GetVideoFilterArgs());
        }

        [TestMethod]
        public void SecondStream_IsSelected()
        {
            FFplayArg ffplayArg = new FFplayArg();
            VideoMap video = ffplayArg.AddInput(new VideoFileInput("a.mkv", 2, 3));
            video.ImageMaps.ElementAt(1).FpsFilter();
            video.AudioMaps.ElementAt(2).AtempoFilter();
            AssertArgs(ffplayArg.GetFullCommandline(),
                "-i", "a.mkv", "-vst", "v:1", "-vf", "[in]fps[out]", "-ast", "a:2", "-af", "[in]atempo[out]");
        }

        [TestMethod]
        public void StreamSelectedByUser_IsKept()
        {
            FFplayArg ffplayArg = new FFplayArg().Vst("v:5");
            ffplayArg.AddInput(new VideoFileInput("a.mkv", 2)).ImageMaps.ElementAt(1).FpsFilter();
            AssertArgs(ffplayArg.GetFullCommandline(), "-vst", "v:5", "-i", "a.mkv", "-vf", "[in]fps[out]");
        }

        [TestMethod]
        public void FilterScript_UsesSlashOptions()
        {
            FFplayArg ffplayArg = new FFplayArg();
            VideoMap video = ffplayArg.AddInput(new VideoFileInput("a.mp4"));
            video.ImageMaps.First().FpsFilter();
            video.AudioMaps.First().AtempoFilter();

            AssertArgs(ffplayArg.GetFullCommandlineWithFilterScript("v.txt", "a.txt"),
                "-i", "a.mp4", "-vst", "v:0", "-/vf", "v.txt", "-ast", "a:0", "-/af", "a.txt");
            AssertArgs(ffplayArg.GetFullCommandlineWithFilterScript(null, "a.txt"),
                "-i", "a.mp4", "-vst", "v:0", "-vf", "[in]fps[out]", "-ast", "a:0", "-/af", "a.txt");
            Assert.ThrowsException<ArgumentException>(() => ffplayArg.GetFullCommandlineWithFilterScript(" ", null));
        }

        [TestMethod]
        public void FilterScript_WithoutMatchingFilter_Throws()
        {
            FFplayArg ffplayArg = new FFplayArg();
            ffplayArg.AddInput(new VideoFileInput("a.mp4"));
            Assert.ThrowsException<ArgumentException>(() => ffplayArg.GetFullCommandlineWithFilterScript("v.txt", null));
            Assert.ThrowsException<ArgumentException>(() => ffplayArg.GetFullCommandlineWithFilterScript(null, "a.txt"));
        }

        [TestMethod]
        public void SecondInput_Throws()
        {
            FFplayArg ffplayArg = new FFplayArg();
            ffplayArg.AddInput(new VideoFileInput("a.mp4"));
            Assert.ThrowsException<InvalidOperationException>(() => ffplayArg.AddInput(new VideoFileInput("b.mp4")));
            Assert.ThrowsException<InvalidOperationException>(() => ffplayArg.AddInput(new ImageFileInput("b.png")));
            InvalidOperationException ex = Assert.ThrowsException<InvalidOperationException>(
                () => ffplayArg.AddInput(new AudioFileInput("b.mp3")));
            Assert.IsTrue(ex.Message.Contains("one input", StringComparison.Ordinal), ex.Message);
            Assert.AreEqual(1, ffplayArg.Inputs.Count());
        }

        [TestMethod]
        public void NullInput_Throws()
        {
            FFplayArg ffplayArg = new FFplayArg();
            Assert.ThrowsException<ArgumentNullException>(() => ffplayArg.AddInput((VideoInput)null!));
            Assert.ThrowsException<ArgumentNullException>(() => ffplayArg.AddInput((ImageInput)null!));
            Assert.ThrowsException<ArgumentNullException>(() => ffplayArg.AddInput((AudioInput)null!));
        }

        [TestMethod]
        public void NoInput_Throws() => AssertInvalid(new FFplayArg(), "Input is empty");

        /// <summary>
        /// ffplay fails on "-c:v:0" with "Option not found".
        /// </summary>
        [TestMethod]
        public void CodecOfInputStream_Throws()
        {
            VideoFileInput input = new VideoFileInput("a.mp4");
            input.ImageStream.Codec("h264_cuvid");
            FFplayArg ffplayArg = new FFplayArg();
            ffplayArg.AddInput(input);
            AssertInvalid(ffplayArg, "video stream 0", "Vcodec(\"h264_cuvid\")", "Codec(CodecMediaType.Video, \"h264_cuvid\")", "FFplayArg");
            Assert.ThrowsException<InvalidOperationException>(() => ffplayArg.GetInputsArgs());

            input = new VideoFileInput("a.mp4", 1, 2);
            input.AudioStreams.Last().Codec("aac");
            ffplayArg = new FFplayArg();
            ffplayArg.AddInput(input);
            AssertInvalid(ffplayArg, "audio stream 1", "Acodec(\"aac\")", "Codec(CodecMediaType.Audio, \"aac\")", "FFplayArg");
        }

        [TestMethod]
        public void DecoderClassOfInputStream_Throws()
        {
            VideoFileInput input = new VideoFileInput("a.mp4");
            input.ImageStream.H264_Codec();
            FFplayArg ffplayArg = new FFplayArg();
            ffplayArg.AddInput(input);
            AssertInvalid(ffplayArg, "Vcodec(\"h264\")");
        }

        [TestMethod]
        public void CodecOfFFplayArg_IsWritten()
        {
            FFplayArg ffplayArg = new FFplayArg().Vcodec("h264").Acodec("aac");
            VideoFileInput input = new VideoFileInput("a.mp4");
            input.ImageStream.Threads(2);
            ffplayArg.AddInput(input);
            AssertArgs(ffplayArg.GetFullCommandline(), "-vcodec", "h264", "-acodec", "aac", "-threads:v:0", "2", "-i", "a.mp4");
        }

        [TestMethod]
        public void GraphWithoutInput_Throws()
        {
            FFplayArg ffplayArg = new FFplayArg();
            ffplayArg.AddInput(new VideoFileInput("a.mp4"));
            ((IImageFilterGraph)ffplayArg.FilterGraph).ColorFilter().MapOut.FpsFilter();
            AssertInvalid(ffplayArg, "\"color\", \"fps\"", "not connected to the input", "lavfi");
        }

        [TestMethod]
        public void SeveralOpenOutputs_Throws()
        {
            FFplayArg ffplayArg = new FFplayArg();
            ffplayArg.AddInput(new ImageFileInput("a.png")).First().SplitFilter(2);
            AssertInvalid(ffplayArg, "\"split\"", "2 open outputs", "nullsink");
        }

        [TestMethod]
        public void NoOpenOutput_Throws()
        {
            FFplayArg ffplayArg = new FFplayArg();
            ffplayArg.AddInput(new AudioFileInput("a.mp3")).First().AnullsinkFilter();
            AssertInvalid(ffplayArg, "\"anullsink\"", "no open output", "audio");
        }

        [TestMethod]
        public void InputMapUsedTwice_Throws()
        {
            FFplayArg ffplayArg = new FFplayArg();
            ImageMap input = ffplayArg.AddInput(new ImageFileInput("a.png")).First();
            input.FpsFilter().MapOut.HstackFilter(input);
            AssertInvalid(ffplayArg, "\"fps\", \"hstack\"", "2 times", "\"split\"");
        }

        [TestMethod]
        public void SeveralInputStreams_Throws()
        {
            FFplayArg ffplayArg = new FFplayArg();
            var maps = ffplayArg.AddInput(new VideoFileInput("a.mkv", 2)).ImageMaps.ToArray();
            maps[0].HstackFilter(maps[1]);
            AssertInvalid(ffplayArg, "\"hstack\"", "several streams");
        }

        [TestMethod]
        public void SeparateVideoGraphs_Throws()
        {
            FFplayArg ffplayArg = new FFplayArg();
            var maps = ffplayArg.AddInput(new VideoFileInput("a.mkv", 2)).ImageMaps.ToArray();
            maps[0].FpsFilter();
            maps[1].ScaleFilter();
            AssertInvalid(ffplayArg, "2 separate video", "\"fps\"", "\"scale\"", "-vf");
        }

        [TestMethod]
        public void SeparateAudioGraphs_Throws()
        {
            FFplayArg ffplayArg = new FFplayArg();
            var maps = ffplayArg.AddInput(new AudioFileInput("a.mka", 2)).ToArray();
            maps[0].AtempoFilter();
            maps[1].VolumeFilter();
            AssertInvalid(ffplayArg, "2 separate audio", "\"atempo\"", "\"volume\"", "-af");
        }

        [TestMethod]
        public void MixedAudioAndVideo_Throws()
        {
            FFplayArg ffplayArg = new FFplayArg();
            ffplayArg.AddInput(new AudioFileInput("a.mp3")).First().ShowwavesFilterGen();
            AssertInvalid(ffplayArg, "\"showwaves\"", "mixes audio and video", "lavfi");
        }

        [TestMethod]
        public void RawFilterTogetherWithGraph_Throws()
        {
            FFplayArg ffplayArg = new FFplayArg().Vf("hflip");
            ffplayArg.AddInput(new ImageFileInput("a.png")).First().FpsFilter();
            AssertInvalid(ffplayArg, "-vf", "\"fps\"");
        }

        [TestMethod]
        public void TestStringEscape()
        {
            FFplayArg ffplayArg = new FFplayArg();
            ImageFilterGraphInput filterInput = new ImageFilterGraphInput();
            filterInput.FilterGraph.ColorFilter().Color(Color.Red).Size(new Size(1280, 720)).MapOut
                .FpsFilter().Fps(25);
            ffplayArg.AddImagesInput(filterInput).First()
                .DrawTextFilter()
                    .Text("this is a 'string\\': m\\: \n\t\rabc,\" [or more], 的 日本国 日本;")
                    .X("100")
                    .Y("100")
                    .FontFile("C:\\Windows\\Fonts\\arial.ttf")
                    .FontSize("36");
            CollectionAssert.IsSubsetOf(new[] { "-f", "lavfi", "-vf" }, ffplayArg.GetFullCommandline().ToArray());
        }

        [TestMethod]
        public void FilterValues_AreEscaped()
        {
            FFplayArg ffplayArg = new FFplayArg();
            ffplayArg.AddInput(new ImageFileInput("a.png")).First()
                .DrawTextFilter().Text("it's [a], b;");
            Assert.AreEqual(@"[in]drawtext=text=it\\\'s \[a\]\, b\;[out]", ffplayArg.GetVideoFilterArgs());
        }

        [TestMethod]
        public void FFmpegArg_KeepsStreamLabels()
        {
            // the [in]/[out] labels are only for ffplay
            FFmpegArg ffmpegArg = new FFmpegArg();
            ImageMap map = ffmpegArg.AddInput(new ImageFileInput("a.png")).First().FpsFilter().MapOut;
            ffmpegArg.AddOutput(new ImageFileOutput("b.png", map));
            Assert.AreEqual("[0:v:0]fps[f_0]", ffmpegArg.FilterGraph.GetFiltersArgs());
        }
    }
}
