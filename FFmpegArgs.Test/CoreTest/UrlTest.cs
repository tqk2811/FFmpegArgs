namespace FFmpegArgs.Test.CoreTest
{
    [TestClass]
    public class UrlTest
    {
        [DataTestMethod]
        [DataRow("http://h/a%20b/c.mp4?sig=a%2Bb%3D&x=%2F")]
        [DataRow("rtsp://user:p%40ss@h:554/live")]
        [DataRow("udp://@239.0.0.1:1234/?pkt_size=1316")]
        [DataRow("srt://h:9000/?streamid=%23%21%3A%3Ar%3Dlive")]
        public void AbsoluteUrl_KeepsEscapes(string url) => AssertUrl(new Uri(url), url);

        [DataTestMethod]
        [DataRow("concat:a.ts|b.ts")]
        [DataRow("async:file:a{b}.mp4")]
        [DataRow("rtmp://h/app/x live=1")]
        public void FFmpegProtocol_IsPassedAsIs(string url) => AssertUrl(new Uri(url), url);

        [TestMethod]
        public void HttpUrl_IsEscaped() => AssertUrl(new Uri("http://h/a b.mp4"), "http://h/a%20b.mp4");

        [TestMethod]
        public void FileUrl_IsPassedAsPath()
        {
            string path = Path.Combine(Path.GetTempPath(), "a b#c.mp4");
            AssertUrl(new Uri(path), path);
            AssertUrl(new Uri("file:///dir/a%20b.mp4"), new Uri("file:///dir/a%20b.mp4").LocalPath);
        }

        [TestMethod]
        public void RelativeUrl_IsPassedAsIs() => AssertUrl(new Uri("dir/a%20b.mp4", UriKind.Relative), "dir/a%20b.mp4");

        static void AssertUrl(Uri uri, string expected)
        {
            FilterGraph filterGraph = new FilterGraph();
            Assert.AreEqual(expected, new VideoUrlInput(uri, DemuxingFileFormat.mpegts).GetAllArgs().Last());
            Assert.AreEqual(expected, new ImageUrlOutput(uri, MuxingFileFormat.mpegts, new ImageMap(filterGraph, "v0")).GetAllArgs().Last());
            Assert.AreEqual(expected, new AudioUrlOutput(uri, MuxingFileFormat.mpegts, new AudioMap(filterGraph, "a0")).GetAllArgs().Last());
            Assert.AreEqual(expected, new VideoUrlOutput(uri, MuxingFileFormat.mpegts, new ImageMap(filterGraph, "v1"), new AudioMap(filterGraph, "a1")).GetAllArgs().Last());
        }
    }
}
