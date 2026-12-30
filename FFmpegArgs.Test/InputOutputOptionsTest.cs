namespace FFmpegArgs.Test
{
    [TestClass]
    public class InputOutputOptionsTest
    {
        [TestMethod]
        public void Timestamp_KeepsRawValue()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            ImageMap map = ffmpegArg.AddImagesInput(new ImageFileInput("in.png")).First();
            ImageFileOutput output = new ImageFileOutput("out.mkv", map).Timestamp(new DateTime(2026, 1, 2, 3, 4, 5));

            Assert.AreEqual("2026-01-02 03:04:05", output.Options["-timestamp"]);
        }

        [TestMethod]
        public void Threads_IsWrittenForTheStreamOfTheCodec()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            VideoFileInput input = new VideoFileInput("in.mp4");
            input.ImageStream.Threads(2);
            VideoMap map = ffmpegArg.AddVideoInput(input);
            VideoFileOutput output = new VideoFileOutput("out.mkv", map.ImageMaps.First(), map.AudioMaps.First());
            output.ImageStream.Threads(4);
            output.AudioStream.Threads(1);
            ffmpegArg.AddOutput(output);

            string[] args = ffmpegArg.GetAllArgs().ToArray();
            int inputIndex = Array.IndexOf(args, "-i");

            Assert.IsTrue(IndexOf(args, "-threads:v:0", "2") is int decoder && decoder >= 0 && decoder < inputIndex);
            Assert.IsTrue(IndexOf(args, "-threads:v:0", "4") > inputIndex);
            Assert.IsTrue(IndexOf(args, "-threads:a:0", "1") > inputIndex);
            Assert.ThrowsException<InvalidRangeException>(() => output.ImageStream.Threads(-1));
        }

        static int IndexOf(string[] args, string name, string value)
            => Enumerable.Range(0, args.Length - 1).Where(i => args[i] == name && args[i + 1] == value).DefaultIfEmpty(-1).First();
    }
}
