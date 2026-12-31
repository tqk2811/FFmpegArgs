namespace FFmpegArgs.Test.CodecTest
{
    [TestClass]
    public class Av1DecoderTest
    {
        [TestMethod]
        public void OperatingPointIsWrittenAsAnOption()
        {
            ImageFilterGraphInput input = new ImageFilterGraphInput();
            input.ImageStream.Av1_Codec().OperatingPoint(3);

            Assert.AreEqual("3", input.ImageStream.Options["-operating_point"]);
            Assert.IsFalse(input.ImageStream.Options.ContainsKey("operating_point"));
        }
    }
}
