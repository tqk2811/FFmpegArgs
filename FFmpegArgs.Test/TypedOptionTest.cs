using FFmpegArgs.Cores.Streams;

namespace FFmpegArgs.Test
{
    [TestClass]
    public class TypedOptionTest
    {
        [TestMethod]
        public void SwsFlags_Combined_JoinsNamesWithPlus()
        {
            VideoFileInput input = new VideoFileInput("in.mp4").SwsFlags(SwsFlags.bicubic | SwsFlags.accurate_rnd);
            ScaleFilter filter = new FilterGraph().ColorFilter().MapOut.ScaleFilter().Flags(SwsFlags.accurate_rnd | SwsFlags.bicubic);

            Assert.AreEqual("bicubic+accurate_rnd", input.Options["-sws_flags"]);
            Assert.AreEqual("bicubic+accurate_rnd", filter.Options["flags"]);
        }

        [TestMethod]
        public void SwsFlags_Single_UsesName()
        {
            VideoFileInput input = new VideoFileInput("in.mp4").SwsFlags(SwsFlags.fast_bilinear);

            Assert.AreEqual("fast_bilinear", input.Options["-sws_flags"]);
        }

        [DataTestMethod]
        [DataRow(0)]
        [DataRow(1 << 16)]
        public void SwsFlags_NoneOrUnknown_Throws(int value)
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new VideoFileInput("in.mp4").SwsFlags((SwsFlags)value));
        }

        [DataTestMethod]
        [DataRow(TargetType.dvd, null, "dvd")]
        [DataRow(TargetType.dvd, TargetNorm.pal, "pal-dvd")]
        [DataRow(TargetType.dv50, TargetNorm.ntsc, "ntsc-dv50")]
        public void Target_AddsNormPrefix(TargetType type, TargetNorm? norm, string expected)
        {
            ImageMap map = new FFmpegArg().AddImagesInput(new ImageFileInput("in.png")).First();
            ImageFileOutput output = new ImageFileOutput("out.mpg", map).Target(type, norm);

            Assert.AreEqual(expected, output.Options["-target"]);
        }

        [TestMethod]
        public void Aspect_OnlyAcceptsOutputStreams()
        {
            Type constraint = typeof(VideoAVStreamOptionsExtension)
                .GetMethod(nameof(VideoAVStreamOptionsExtension.Aspect))
                .GetGenericArguments()[0]
                .GetGenericParameterConstraints()
                .Single(x => x.IsClass);

            Assert.AreEqual(typeof(ImageOutputAVStream), constraint);
        }
    }
}
