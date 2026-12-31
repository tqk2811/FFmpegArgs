namespace FFmpegArgs.Test.CodecTest
{
    /// <summary>
    /// The escaped strings were checked with ffmpeg 8.0.1 and 9.0: libx264 and libx265 wrote their stats file to
    /// the path given, librav1e reported the value unescaped.
    /// </summary>
    [TestClass]
    public class CodecParamsTest
    {
        private const string _path = @"C:\it's a=b\s.log";
        private const string _escapedPath = @"C\:\\it\'s a=b\\s.log";

        private static readonly Dictionary<string, string> _stats = new Dictionary<string, string>
        {
            ["pass"] = "1",
            ["stats"] = _path,
        };

        [TestMethod]
        public void DictionaryOptionsAreEscaped()
        {
            string expected = $"pass=1:stats={_escapedPath}";
            ImageFileOutput output = CreateOutput();
            output.ImageStream.H264_libx264_Codec().X264Params(_stats);
            output.ImageStream.Hevc_libx265_Codec().X265Params(_stats);
            output.ImageStream.Av1_libaom_Codec().AomParams(_stats);
            output.ImageStream.Av1_librav1e_Codec().Rav1eParams(_stats);

            foreach (string key in new[] { "-x264-params", "-x265-params", "-aom-params", "-rav1e-params" })
                Assert.AreEqual(expected, output.ImageStream.Options[key], key);
        }

        [TestMethod]
        [DataRow(" a", @"k=\ a")]
        [DataRow("a ", @"k=a\ ")]
        [DataRow(" ", @"k=\ ")]
        [DataRow("a b", "k=a b")]
        [DataRow("1,2/3", "k=1,2/3")]
        public void OuterSpacesAreEscaped(string value, string expected)
        {
            ImageFileOutput output = CreateOutput();
            output.ImageStream.H264_libx264_Codec().X264Params(new Dictionary<string, string> { ["k"] = value });
            Assert.AreEqual(expected, output.ImageStream.Options["-x264-params"]);
        }

        [TestMethod]
        [DataRow("", "1")]
        [DataRow("k", "")]
        [DataRow("k", null)]
        public void DictionaryOptionRejectsEmptyText(string key, string value)
            => Assert.ThrowsException<ArgumentException>(() => CreateOutput().ImageStream.H264_libx264_Codec()
                .X264Params(new Dictionary<string, string> { [key] = value }));

        /// <summary>-x264opts has no escape character at all.</summary>
        [TestMethod]
        [DataRow("stats", _path)]
        [DataRow("a:b", "1")]
        [DataRow("a=b", "1")]
        [DataRow("", "1")]
        public void X264OptsRejectsSeparators(string key, string value)
            => Assert.ThrowsException<ArgumentException>(() => CreateOutput().ImageStream.H264_libx264_Codec()
                .X264Opts(new Dictionary<string, string> { [key] = value }));

        [TestMethod]
        public void X264OptsKeepsTextAsIs()
        {
            ImageFileOutput output = CreateOutput();
            output.ImageStream.H264_libx264_Codec().X264Opts(new Dictionary<string, string>
            {
                ["stats"] = @"dir\it's.log",
                ["no-mbtree"] = "",
            });
            Assert.AreEqual(@"stats=dir\it's.log:no-mbtree=", output.ImageStream.Options["-x264opts"]);
        }

        private static ImageFileOutput CreateOutput()
            => new ImageFileOutput("abc", new ImageMap(new FilterGraph(), "def"));
    }
}
