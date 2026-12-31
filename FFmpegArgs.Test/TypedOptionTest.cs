using FFmpegArgs.Cores.Streams;

namespace FFmpegArgs.Test
{
    [TestClass]
    public class TypedOptionTest
    {
        [TestMethod]
        public void MaxAlloc_AboveIntMax_IsWritten()
            => Assert.AreEqual("3000000000", new FFmpegArg().MaxAlloc(3000000000).Options["-max_alloc"]);

        [TestMethod]
        public void MaxAlloc_MinusOne_MeansNoLimit()
        {
            Assert.AreEqual("-1", new FFmpegArg().MaxAlloc(-1).Options["-max_alloc"]);
            Assert.AreEqual("-1", new FFplayArg().MaxAlloc(-1).Options["-max_alloc"]);
        }

        [DataTestMethod]
        [DataRow(0L)]
        [DataRow(-2L)]
        public void MaxAlloc_OtherValuesBelowOne_Throw(long maxAlloc)
        {
            Assert.ThrowsException<InvalidRangeException>(() => new FFmpegArg().MaxAlloc(maxAlloc));
            Assert.ThrowsException<InvalidRangeException>(() => new FFplayArg().MaxAlloc(maxAlloc));
        }

        [TestMethod]
        public void SwsFlags_Combined_JoinsNamesWithPlus()
        {
            VideoFileInput input = new VideoFileInput("in.mp4").SwsFlags(SwsFlags.bicubic | SwsFlags.accurate_rnd);

            Assert.AreEqual("bicubic+accurate_rnd", input.Options["-sws_flags"]);
        }

        [TestMethod]
        public void ScaleFilterFlags_Combined_JoinsNamesWithPlus()
        {
            ScaleFilter filter = new FilterGraph().ColorFilter().MapOut.ScaleFilter().Flags(SwsFlags.accurate_rnd | SwsFlags.bicubic);

            Assert.AreEqual("bicubic+accurate_rnd", filter.Options["flags"]);
        }

        [TestMethod]
        public void SwsFlags_Single_UsesName()
        {
            VideoFileInput input = new VideoFileInput("in.mp4").SwsFlags(SwsFlags.fast_bilinear);

            Assert.AreEqual("fast_bilinear", input.Options["-sws_flags"]);
        }

        [TestMethod]
        public void SwsFlags_ErrorDiffusion_IsKnown()
        {
            VideoFileInput input = new VideoFileInput("in.mp4").SwsFlags(SwsFlags.bicubic | SwsFlags.error_diffusion);

            Assert.AreEqual("bicubic+error_diffusion", input.Options["-sws_flags"]);
        }

        [DataTestMethod]
        [DataRow(0)]
        [DataRow(1 << 30)]
        public void SwsFlags_NoneOrUnknown_Throws(int value)
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => new VideoFileInput("in.mp4").SwsFlags((SwsFlags)value));
        }

        [DataTestMethod]
        [DataRow(TargetType.dvd, TargetNorm.pal, "pal-dvd")]
        [DataRow(TargetType.dv50, TargetNorm.ntsc, "ntsc-dv50")]
        public void Target_AddsNormPrefix(TargetType type, TargetNorm norm, string expected)
        {
            ImageMap map = new FFmpegArg().AddImagesInput(new ImageFileInput("in.png")).First();
            ImageFileOutput output = new ImageFileOutput("out.mpg", map).Target(type, norm);

            Assert.AreEqual(expected, output.Options["-target"]);
        }

        [TestMethod]
        public void Aspect_OnlyAcceptsOutputStreams()
            => Assert.AreEqual(typeof(ImageOutputAVStream), GetClassConstraint(typeof(VideoAVStreamOptionsExtension), nameof(VideoAVStreamOptionsExtension.Aspect)));

        [TestMethod]
        public void Delay_OnlyAcceptsOutputStreams()
            => Assert.AreEqual(typeof(OutputAVStream), GetClassConstraint(typeof(CodecOptionsExtension), nameof(CodecOptionsExtension.Delay)));

        static Type GetClassConstraint(Type type, string methodName)
            => type.GetMethod(methodName)
                .GetGenericArguments()[0]
                .GetGenericParameterConstraints()
                .Single(x => x.IsClass);
    }
}
