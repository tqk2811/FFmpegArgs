namespace FFmpegArgs.Test.CoreTest
{
    [TestClass]
    public class OptionalMapTest
    {
        [TestMethod]
        public void Optional_WritesQuestionMark_AndKeepsTheOriginal()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            VideoMap video = ffmpegArg.AddInput(new VideoFileInput("in.mkv", 2, 1));
            AudioMap audio = video.AudioMaps.First();
            ImageMap second = video.ImageMaps.Last();
            VideoFileOutput output = new VideoFileOutput("a.mkv", [video.ImageMaps.First(), second.Optional()], [audio.Optional()]);
            output.AudioStream.Codec("aac");
            ffmpegArg.AddOutput(output);
            ffmpegArg.AddOutput(new AudioFileOutput("b.wav", audio));

            Assert.AreEqual("-i in.mkv -map 0:v:0 -map 0:v:1? -c:a:0 aac -map 0:a:0? a.mkv -map 0:a:0 b.wav",
                string.Join(" ", ffmpegArg.GetFullCommandline()));
            Assert.IsTrue(audio.Optional().IsOptional);
            Assert.IsTrue(second.Optional().Optional().IsOptional);
            Assert.IsFalse(audio.IsOptional);
            Assert.IsFalse(second.IsOptional);
            Assert.AreEqual("0:v:1", second.Optional().MapName);
            Assert.AreEqual(0, ffmpegArg.Validate().Count);
        }

        [TestMethod]
        public void Optional_OfAFilterOutput_Throws()
        {
            VideoMap video = new FFmpegArg().AddInput(new VideoFileInput("in.mkv"));
            ImageMap image = video.ImageMaps.First().FpsFilter().Fps(25).MapOut;
            AudioMap audio = video.AudioMaps.First().VolumeFilter("0.5").MapOut;

            InvalidOperationException ex = Assert.ThrowsException<InvalidOperationException>(() => image.Optional());
            StringAssert.Contains(ex.Message, "only a map of an input can be optional", StringComparison.Ordinal);
            Assert.ThrowsException<InvalidOperationException>(() => audio.Optional());
        }

        /// <summary>
        /// ffmpeg reads [0:a:0?] but still fails when the stream does not exist
        /// </summary>
        [TestMethod]
        public void OptionalMap_IntoAFilter_Throws()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            VideoMap video = ffmpegArg.AddInput(new VideoFileInput("in.mkv"));
            ImageMap image = video.ImageMaps.First();
            AudioMap audio = video.AudioMaps.First();

            InvalidOperationException ex = Assert.ThrowsException<InvalidOperationException>(() => audio.Optional().VolumeFilter("0.5"));
            StringAssert.Contains(ex.Message, "[0:a:0] is optional", StringComparison.Ordinal);
            StringAssert.Contains(ex.Message, "\"volume\"", StringComparison.Ordinal);
            Assert.ThrowsException<InvalidOperationException>(() => image.Optional().ScaleFilter());
            Assert.ThrowsException<InvalidOperationException>(() => image.OverlayFilterOn(image.Optional()));
            Assert.ThrowsException<InvalidOperationException>(() => new ConcatFilter(new ConcatGroup(image, audio.Optional())));
            Assert.ThrowsException<InvalidOperationException>(() => new FFplayArg().AddInput(new VideoFileInput("a")).AudioMaps.First().Optional().VolumeFilter("0.5"));
            Assert.AreEqual(0, ffmpegArg.FilterGraph.Filters.Count());
        }

        /// <summary>
        /// When ffmpeg skips every map, it selects streams by itself: 0:a:0? of a file without audio wrote the video.
        /// </summary>
        [TestMethod]
        public void OnlyOptionalMaps_Throws()
        {
            VideoMap video = new FFmpegArg().AddInput(new VideoFileInput("in.mkv", 1, 1, 1));
            ImageMap image = video.ImageMaps.First();
            AudioMap audio = video.AudioMaps.First();
            SubtitleMap subtitle = video.SubtitleMaps.First();

            foreach (Func<object> create in new Func<object>[]
            {
                () => new AudioFileOutput("a.wav", audio.Optional()),
                () => new ImageFileOutput("a.mp4", image.Optional()),
                () => new VideoFileOutput("a.mkv", image.Optional(), audio.Optional()),
                () => new VideoFileOutput("a.mkv", image.Optional(), audio.Optional(), subtitle.Optional()),
            })
            {
                InvalidOperationException ex = Assert.ThrowsException<InvalidOperationException>(create);
                StringAssert.Contains(ex.Message, "not optional", StringComparison.Ordinal);
            }
            new VideoFileOutput("a.mkv", image.Optional(), audio);
            new VideoFileOutput("a.mkv", image.Optional(), audio.Optional(), subtitle);
        }
    }
}
