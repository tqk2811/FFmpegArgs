namespace FFmpegArgs.Test.OptionsTest
{
    [TestClass]
    public class GlobalOptionsTest
    {
        [TestMethod]
        public void NewGlobalOptions_Emitted()
        {
            FFmpegArg ffmpegArg = new FFmpegArg().NoStats().Progress("a b.txt").Copyts().Xerror();

            CollectionAssert.AreEquivalent(new[] { "-nostats", "-progress", "a b.txt", "-copyts", "-xerror" }, ffmpegArg.GetGlobalArgs().ToArray());
            Assert.ThrowsException<ArgumentNullException>(() => ffmpegArg.Progress(""));
        }
    }
}
