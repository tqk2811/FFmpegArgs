namespace FFmpegArgs.Test.CoreTest
{
    [TestClass]
    public class ConcatInputTest
    {
        [TestMethod]
        public void ConcatDemuxer_Default_AcceptsAnyPath()
        {
            CollectionAssert.AreEqual(new[] { "-safe", "0", "-f", "concat", "-i", "l.txt" }, ImageFilesConcatInput.ConcatDemuxer("l.txt").GetAllArgs().ToArray());
            CollectionAssert.AreEqual(new[] { "-safe", "0", "-f", "concat", "-i", "l.txt" }, VideoFilesConcatInput.ConcatDemuxer("l.txt").GetAllArgs().ToArray());
        }

        [DataTestMethod]
        [DataRow(true, "1")]
        [DataRow(false, "0")]
        public void ConcatDemuxer_Safe_IsPassedAsIs(bool safe, string expected)
        {
            Assert.AreEqual(expected, ImageFilesConcatInput.ConcatDemuxer("l.txt", safe).Options["-safe"]);
            Assert.AreEqual(expected, VideoFilesConcatInput.ConcatDemuxer("l.txt", safe).Options["-safe"]);
        }

        [TestMethod]
        public void Image2PatternType_HasOnlyTheValuesOfFFmpeg9()
        {
            CollectionAssert.AreEquivalent(
                new[] { "sequence", "glob", "none" },
                Enum.GetNames(typeof(FFmpegArgs.Inputs.Demuxers.Image2PatternType)));
        }
    }
}
