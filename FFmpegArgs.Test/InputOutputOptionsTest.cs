namespace FFmpegArgs.Test
{
    [TestClass]
    public class InputOutputOptionsTest
    {
        [DataTestMethod]
        [DataRow("video.mp4")]
        [DataRow("C:\\My Videos\\a b.mp4")]
        public void Input_KeepsRawValue(string path)
        {
            VideoFileInput input = new VideoFileInput("main.mp4").Input(path);

            Assert.AreEqual(path, input.Options["-i"]);
        }

        [TestMethod]
        public void Timestamp_KeepsRawValue()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            ImageMap map = ffmpegArg.AddImagesInput(new ImageFileInput("in.png")).First();
            ImageFileOutput output = new ImageFileOutput("out.mkv", map).Timestamp(new DateTime(2026, 1, 2, 3, 4, 5));

            Assert.AreEqual("2026-01-02 03:04:05", output.Options["-timestamp"]);
        }
    }
}
