namespace FFmpegArgs.Test.CoreTest
{
    [TestClass]
    public class StreamFlagTest
    {
        [TestMethod]
        public void Flag_OnStream_HasStreamSpecifier()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            VideoFileInput input = new VideoFileInput("a.mp4");
            VideoMap video = ffmpegArg.AddVideoInput(input);
            VideoFileOutput output = new VideoFileOutput("b.mp4", video.ImageMaps, video.AudioMaps);
            input.ImageStream.SetFlag("-noautorotate");
            output.AudioStream.SetFlag("-copyinkf");

            CollectionAssert.AreEqual(new[] { "-noautorotate:v:0", "-i", "a.mp4" }, input.GetAllArgs().ToArray());
            CollectionAssert.AreEqual(new[] { "-map", "0:v:0", "-copyinkf:a:0", "-map", "0:a:0", "b.mp4" }, output.GetAllArgs().ToArray());
        }
    }
}
