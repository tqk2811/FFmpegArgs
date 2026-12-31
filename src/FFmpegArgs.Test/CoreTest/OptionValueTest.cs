using FFmpegArgs.Filters.Generated;

namespace FFmpegArgs.Test.CoreTest
{
    [TestClass]
    public class OptionValueTest
    {
        [DataTestMethod]
        [DataRow(0L, "00:00:00")]
        [DataRow(15000000L, "00:00:01.5000000")]
        [DataRow(-10000000L, "-00:00:01")]
        [DataRow(863990000000L, "23:59:59")]
        [DataRow(864000000000L, "86400")]
        [DataRow(936005000000L, "93600.5")]
        [DataRow(-936005000000L, "-93600.5")]
        [DataRow(long.MaxValue, "922337203685.4775807")]
        [DataRow(long.MinValue, "-922337203685.4775808")]
        public void TimeSpan_IsReadableByFFmpeg(long ticks, string expected)
        {
            VideoFileInput input = new VideoFileInput("a.mp4").SetOption("-x", TimeSpan.FromTicks(ticks));

            Assert.AreEqual(expected, input.Options["-x"]);
        }

        [TestMethod]
        public void Duration_LongerThanOneDay()
        {
            Assert.AreEqual("93600", new VideoFileInput("a.mp4").Duration(TimeSpan.FromHours(26)).Options["-t"]);
        }

        [TestMethod]
        public void ItsOffset_AcceptsNegative()
        {
            Assert.AreEqual("-00:00:01", new VideoFileInput("a.mp4").ItsOffset(TimeSpan.FromSeconds(-1)).Options["-itsoffset"]);
        }

        [DataTestMethod]
        [DataRow(1.5, "1.5")]
        [DataRow(0.0, "0")]
        [DataRow(90000.0, "90000")]
        public void ShortestBufDuration_IsInSeconds(double seconds, string expected)
        {
            ImageFileOutput output = new ImageFileOutput("a.mp4", new FilterGraph().NullsrcFilter().MapOut)
                .ShortestBufDuration(TimeSpan.FromSeconds(seconds));

            Assert.AreEqual(expected, output.Options["-shortest_buf_duration"]);
        }

        [TestMethod]
        public void StatsPeriod_MustBePositive()
        {
            Assert.ThrowsException<InvalidRangeException>(() => new FFmpegArg().StatsPeriod(TimeSpan.Zero));
            Assert.AreEqual("00:00:00.5000000", new FFmpegArg().StatsPeriod(TimeSpan.FromSeconds(0.5)).Options["-stats_period"]);
        }

        [TestMethod]
        public void TimeSpan_RangeMessage_ShowsRealLimits()
        {
            InvalidRangeException exception = Assert.ThrowsException<InvalidRangeException>(
                () => new VideoFileInput("a.mp4").Duration(TimeSpan.FromSeconds(-1)));

            StringAssert.Contains(exception.Message, "00:00:00 <= -t <= 922337203685.4775807");
        }

        [TestMethod]
        public void FloatMinimums_ArePositive()
        {
            FilterGraph filterGraph = new FilterGraph();
            TonemapFilterGen tonemap = filterGraph.NullsrcFilter().MapOut.TonemapFilterGen();
            Assert.ThrowsException<InvalidRangeException>(() => tonemap.param(-1));
            Assert.ThrowsException<InvalidRangeException>(() => tonemap.param(0));
            tonemap.param(2.2250738585072014E-308);

            ShowfreqsFilterGen showfreqs = new AudioMap(filterGraph, "a").ShowfreqsFilterGen();
            Assert.ThrowsException<InvalidRangeException>(() => showfreqs.minamp(0));
            showfreqs.minamp(1.17549435E-38f);
        }
    }
}
