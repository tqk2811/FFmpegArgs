namespace FFmpegArgs.Test.CoreTest
{
    [TestClass]
    public class LogLevelTest
    {
        [DataTestMethod]
        [DataRow(LogLevel.quiet, "-8")]
        [DataRow(LogLevel.panic, "0")]
        [DataRow(LogLevel.info, "32")]
        [DataRow(LogLevel.level, "level")]
        [DataRow(LogLevel.repeat | LogLevel.level, "repeat+level")]
        [DataRow(LogLevel.level | LogLevel.info, "level+32")]
        [DataRow(LogLevel.repeat | LogLevel.level | LogLevel.trace, "repeat+level+56")]
        public void Flags_AreWrittenByName(LogLevel logLevel, string expected)
        {
            Assert.AreEqual(expected, new FFmpegArg().LogLevel(logLevel).Options["-v"]);
        }

        [TestMethod]
        public void FFplay_WritesTheSameValue()
        {
            Assert.AreEqual("level+32", new FFplayArg().LogLevel(LogLevel.level | LogLevel.info).Options["-v"]);
        }
    }
}
