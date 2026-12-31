namespace FFmpegArgs.Test.CoreTest
{
    /// <summary>
    /// A video input whose file has no audio: audioStreamCount 0
    /// </summary>
    [TestClass]
    public class NoAudioInputTest
    {
        static IEnumerable<VideoInput> CreateInputs(int audioStreamCount) => new VideoInput[]
        {
            new VideoFileInput("a", 1, audioStreamCount),
            new VideoFileInput("a", audioStreamCount: audioStreamCount),
            new VideoPipeInput(Stream.Null, DemuxingFileFormat.mpegts, audioStreamCount: audioStreamCount),
            new VideoUrlInput(new Uri("http://a"), DemuxingFileFormat.mpegts, audioStreamCount: audioStreamCount),
            new FilterStringInput("testsrc", audioStreamCount: audioStreamCount),
            VideoFilesConcatInput.ConcatProtocol(new[] { "a" }, audioStreamCount: audioStreamCount),
            VideoFilesConcatInput.ConcatDemuxer("a", audioStreamCount: audioStreamCount),
            VideoFilesConcatInput.FromFilesSearch("a", audioStreamCount: audioStreamCount),
        };

        [TestMethod]
        public void EveryVideoInput_CanHaveNoAudio()
        {
            foreach (VideoInput input in CreateInputs(0))
            {
                FFmpegArg ffmpegArg = new FFmpegArg();
                VideoMap video = ffmpegArg.AddInput(input);
                Assert.AreEqual(0, video.AudioMaps.Count());
                Assert.AreEqual(0, input.AudioStreams.Count());
                InvalidOperationException ex = Assert.ThrowsException<InvalidOperationException>(() => input.AudioStream);
                StringAssert.Contains(ex.Message, "audioStreamCount", StringComparison.Ordinal);

                VideoFileOutput output = new VideoFileOutput("out.mkv", video.ImageMaps, video.AudioMaps);
                ffmpegArg.AddOutput(output);
                Assert.AreEqual("-map 0:v:0 out.mkv", string.Join(" ", ffmpegArg.GetOutputsArgs()));
                Assert.ThrowsException<InvalidOperationException>(() => output.AudioStream);
                Assert.AreEqual(0, ffmpegArg.Validate().Count);
            }
        }

        [TestMethod]
        public void NegativeAudioStreamCount_Throws()
            => Assert.ThrowsException<InvalidRangeException>(() => new VideoFileInput("a", 1, -1));

        [TestMethod]
        public void AudioStreamCount_IsOneByDefault()
            => Assert.AreEqual(1, new FFmpegArg().AddInput(new VideoFileInput("a")).AudioMaps.Count());

        [TestMethod]
        public void NoAudio_WithFilterAndSubtitles()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            VideoMap video = ffmpegArg.AddInput(new VideoFileInput("in.mkv", 1, 0));
            ImageMap fps = video.ImageMaps.First().FpsFilter().Fps(25).MapOut;
            ffmpegArg.AddOutput(new VideoFileOutput("out.mkv", [fps], video.AudioMaps).MapAllSubtitles(video));

            Assert.AreEqual("-i in.mkv -filter_complex [0:v:0]fps=fps=25/1[f_0] -map [f_0] -map 0:s? out.mkv",
                string.Join(" ", ffmpegArg.GetFullCommandline()));
        }

        [TestMethod]
        public void FFplay()
        {
            FFplayArg ffplayArg = new FFplayArg();
            VideoMap video = ffplayArg.AddInput(new VideoFileInput("a.mkv", 1, 0));
            video.ImageMaps.First().FpsFilter().Fps(25);

            Assert.AreEqual("-i a.mkv -vst v:0 -vf [in]fps=fps=25/1[out]", string.Join(" ", ffplayArg.GetFullCommandline()));
        }
    }
}
