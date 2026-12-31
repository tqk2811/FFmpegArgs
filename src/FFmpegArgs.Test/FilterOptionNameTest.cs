using FFmpegArgs.Filters.AudioSources;

namespace FFmpegArgs.Test
{
    [TestClass]
    public class FilterOptionNameTest
    {
        [TestMethod]
        public void DrawText_Shadow_DoesNotMoveTheText()
        {
            DrawTextFilter filter = new FilterGraph().ColorFilter().MapOut.DrawTextFilter()
                .X("10").Y("20").ShadowX(3).ShadowY(-4);

            Assert.AreEqual("10", filter.Options["x"]);
            Assert.AreEqual("20", filter.Options["y"]);
            Assert.AreEqual("3", filter.Options["shadowx"]);
            Assert.AreEqual("-4", filter.Options["shadowy"]);
        }

        [DataTestMethod]
        [DataRow(ChannelLayout.FL, "FL")]
        [DataRow(ChannelLayout.FR, "FR")]
        [DataRow(ChannelLayout.LFE, "LFE")]
        public void Equalizer_Channels_UsesChannelName(ChannelLayout channel, string expected)
        {
            EqualizerFilter filter = new FilterGraph().AnullsrcFilter().MapOut.EqualizerFilter().Channels(channel);

            Assert.AreEqual(expected, filter.Options["c"]);
        }
    }
}
