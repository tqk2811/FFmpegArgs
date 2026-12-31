namespace FFmpegArgs.Test
{
    [TestClass]
    public class FFmpegArgConstructorTest
    {
        [TestMethod]
        public void OverWriteOutput_AddsY()
        {
            AssertArgs(new FFmpegArg());
            AssertArgs(new FFmpegArg(false));
            AssertArgs(new FFmpegArg(true), "-y");
            AssertArgs(new FFmpegArg(overWriteOutput: true), "-y");
        }

        [TestMethod]
        public void OverWriteOutput_WithExtension_WritesYOnce()
        {
            AssertArgs(new FFmpegArg().OverWriteOutput(), "-y");
            AssertArgs(new FFmpegArg(false).Y(), "-y");
            AssertArgs(new FFmpegArg(true).OverWriteOutput().Y(), "-y");
        }

        [TestMethod]
        public void ParameterlessConstructor_FitsNewConstraint()
        {
            AssertArgs(Create<FFmpegArg>());

            static T Create<T>() where T : new() => new T();
        }

        static void AssertArgs(FFmpegArg ffmpegArg, params string[] expected)
            => CollectionAssert.AreEqual(expected, ffmpegArg.GetGlobalArgs().ToArray());
    }
}
