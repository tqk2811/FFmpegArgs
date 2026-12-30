using FFmpegArgs.Executes.Exceptions;

namespace FFmpegArgs.Test
{
    [TestClass]
    public class FFmpegRenderExceptionTest
    {
        [TestMethod]
        public void Message_HasExitCodeAndLastLines()
        {
            string[] lines = { "line 1", "line 2", "line 3", "", "line 4", "line 5", "line 6", " " };
            FFmpegRenderException exception = new FFmpegRenderException(exitCode: -22, lines);
            Assert.AreEqual(-22, exception.ExitCode);
            CollectionAssert.AreEqual(lines, exception.OutputDatas.ToArray());
            Assert.AreEqual(
                string.Join(Environment.NewLine, "ffmpeg exited with code -22", "line 2", "line 3", "line 4", "line 5", "line 6"),
                exception.Message);
        }

        [TestMethod]
        public void Message_WithoutOutput_HasExitCode()
            => Assert.AreEqual("ffmpeg exited with code 1", new FFmpegRenderException(1, Array.Empty<string>()).Message);
    }
}
