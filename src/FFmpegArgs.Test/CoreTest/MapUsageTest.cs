namespace FFmpegArgs.Test.CoreTest
{
    [TestClass]
    public class MapUsageTest
    {
        [TestMethod]
        public void VideoOutput_EnumeratesLazyMapsOnce()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            VideoMap video = ffmpegArg.AddVideoInput(new VideoFileInput("a.mp4"));

            ffmpegArg.AddOutput(new VideoFileOutput("b.mp4",
                video.ImageMaps.Select(x => x.AvgblurFilter().MapOut),
                video.AudioMaps.Select(x => x.AreverseFilter().MapOut)));

            Assert.AreEqual(2, ffmpegArg.FilterGraph.Filters.Count());
            ffmpegArg.GetFullCommandline().ToArray();// throws when a filter is not bound
        }

        [TestMethod]
        public void VideoMap_EnumeratesLazyMapsOnce()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            VideoMap video = ffmpegArg.AddVideoInput(new VideoFileInput("a.mp4"));

            _ = new VideoMap(
                video.ImageMaps.Select(x => x.AvgblurFilter().MapOut),
                video.AudioMaps.Select(x => x.AreverseFilter().MapOut));

            Assert.AreEqual(2, ffmpegArg.FilterGraph.Filters.Count());
        }

        [TestMethod]
        public void SameMapTwice_InOneCall_IsRejected()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            ImageMap input = ffmpegArg.AddImagesInput(new ImageFileInput("a.mp4")).First();
            ImageMap map = input.AvgblurFilter().MapOut;

            Assert.ThrowsException<InvalidOperationException>(() => new ImageFileOutput("b.mp4", map, map));
            Assert.ThrowsException<InvalidOperationException>(() => map.OverlayFilterOn(map));
        }

        [TestMethod]
        public void SameInputMapTwice_InOneCall_IsAllowed()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            ImageMap input = ffmpegArg.AddImagesInput(new ImageFileInput("a.mp4")).First();

            ffmpegArg.AddOutput(new ImageFileOutput("b.mp4", input, input));
            ffmpegArg.AddOutput(new ImageFileOutput("c.mp4", input.OverlayFilterOn(input).MapOut));

            ffmpegArg.GetFullCommandline().ToArray();
        }
    }
}
