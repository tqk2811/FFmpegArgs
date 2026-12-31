namespace FFmpegArgs.Test.CoreTest
{
    [TestClass]
    public class ThrowIfDuplicateTest
    {
        [TestMethod]
        public void SetOption_Throws_AndKeepsTheValue()
        {
            FFmpegArg ffmpegArg = new FFmpegArg().SetOption("-a", "1", throwIfDuplicate: true);

            InvalidOperationException ex = Assert.ThrowsException<InvalidOperationException>(
                () => ffmpegArg.SetOption("-a", "2", throwIfDuplicate: true));

            Assert.AreEqual("Option '-a' already exists with value 1", ex.Message);
            Assert.AreEqual("1", ffmpegArg.Options["-a"]);
            Assert.AreEqual("2", ffmpegArg.SetOption("-a", "2").Options["-a"]);
        }

        [TestMethod]
        public void SetOption_Size_Throws_AndKeepsTheValue()
        {
            FFmpegArg ffmpegArg = new FFmpegArg().SetOption("-s", new Size(1, 2), throwIfDuplicate: true);

            InvalidOperationException ex = Assert.ThrowsException<InvalidOperationException>(
                () => ffmpegArg.SetOption("-s", new Size(3, 4), throwIfDuplicate: true));

            Assert.AreEqual("Option '-s' already exists with value 1x2", ex.Message);
            Assert.AreEqual("1x2", ffmpegArg.Options["-s"]);
            Assert.AreEqual("3x4", ffmpegArg.SetOption("-s", new Size(3, 4)).Options["-s"]);
        }

        [TestMethod]
        public void SetFlag_Throws_AndKeepsOneFlag()
        {
            FFmpegArg ffmpegArg = new FFmpegArg().SetFlag("-y", throwIfDuplicate: true);

            InvalidOperationException ex = Assert.ThrowsException<InvalidOperationException>(
                () => ffmpegArg.SetFlag("-y", throwIfDuplicate: true));

            Assert.AreEqual("Flag '-y' already exists", ex.Message);
            CollectionAssert.AreEqual(new[] { "-y" }, ffmpegArg.SetFlag("-y").Flags.ToArray());
        }
    }
}
