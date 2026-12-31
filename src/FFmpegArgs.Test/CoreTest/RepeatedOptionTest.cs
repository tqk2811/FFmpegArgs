namespace FFmpegArgs.Test.CoreTest
{
    [TestClass]
    public class RepeatedOptionTest
    {
        [TestMethod]
        public void InitHwDevice_KeepsEveryDevice()
        {
            FFmpegArg ffmpegArg = new FFmpegArg().InitHwDevice("d3d11va=a").InitHwDevice("vulkan=b");

            CollectionAssert.AreEqual(
                new[] { "-init_hw_device", "d3d11va=a", "-init_hw_device", "vulkan=b" },
                ffmpegArg.GetGlobalArgs().ToArray());
        }

        [TestMethod]
        public void AddOption_KeepsOrder_AfterSetOption()
        {
            ImageFileOutput output = CreateOutput()
                .AddOption("-metadata", "title=a")
                .SetOption("-fs", "1")
                .AddOption("-metadata", "artist=b")
                .SetOption("-fs", "2");

            CollectionAssert.AreEqual(
                new[] { "-fs", "2", "-map", "[v]", "-metadata", "title=a", "-metadata", "artist=b", "a.mp4" },
                output.GetAllArgs().ToArray());
        }

        [TestMethod]
        public void AddedMap_ComesAfterTheStreams()
        {
            ImageFileOutput output = CreateOutput().AddOption("-map", "1:v");
            output.ImageStream.SetOption("-c", "mpeg4");

            CollectionAssert.AreEqual(
                new[] { "-c:v:0", "mpeg4", "-map", "[v]", "-map", "1:v", "a.mp4" },
                output.GetAllArgs().ToArray());
        }

        [TestMethod]
        public void AddOption_OnStream_HasStreamSpecifier()
        {
            ImageFileOutput output = CreateOutput();
            output.ImageStream.AddOption("-metadata:s", "language=vie").AddOption("-metadata:s", "title=t");

            CollectionAssert.AreEqual(
                new[] { "-metadata:s:v:0", "language=vie", "-metadata:s:v:0", "title=t", "-map", "[v]", "a.mp4" },
                output.GetAllArgs().ToArray());
        }

        [TestMethod]
        public void Timestamp_IsObsolete()
        {
            var attribute = (ObsoleteAttribute)typeof(InputOutputOptionsExtension).GetMethod("Timestamp")
                .GetCustomAttributes(typeof(ObsoleteAttribute), false).Single();

            StringAssert.Contains(attribute.Message, "Metadata(\"creation_time\"");
        }

        [TestMethod]
        public void AddOption_RejectsEmpty()
        {
            Assert.ThrowsException<ArgumentNullException>(() => CreateOutput().AddOption("", "a"));
            Assert.ThrowsException<ArgumentNullException>(() => CreateOutput().AddOption("-metadata", ""));
        }

        static ImageFileOutput CreateOutput() => new ImageFileOutput("a.mp4", new ImageMap(new FilterGraph(), "v"));
    }
}
