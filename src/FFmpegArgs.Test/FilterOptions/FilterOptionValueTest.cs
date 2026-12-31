using FFmpegArgs.Filters.AudioSources;
using FFmpegArgs.Filters.OpenCLVideoFilters;

namespace FFmpegArgs.Test.FilterOptions
{
    /// <summary>
    /// Option values that ffmpeg 9.0 rejected before they were fixed.
    /// </summary>
    [TestClass]
    public class FilterOptionValueTest
    {
        private readonly FilterGraph _graph = new FilterGraph();

        private ImageMap Image() => _graph.ColorFilter().MapOut;
        private AudioMap Audio() => _graph.AnullsrcFilter().MapOut;

        [TestMethod]
        public void NegativeTime_IsAccepted()
        {
            TimeSpan time = TimeSpan.FromSeconds(-1);

            Assert.IsNotNull(Image().TrimFilter().Start(time).End(time));
            Assert.IsNotNull(Audio().AtrimFilter().Start(time).End(time));
            Assert.IsNotNull(Image().XfadeFilter(Image()).Offset(time));
            Assert.IsNotNull(Image().XfadeOpenclFilter(Image()).Offset(time));
        }

        [TestMethod]
        public void Duration_OutOfRange_Throws()
        {
            TimeSpan negative = TimeSpan.FromSeconds(-1), tooLong = TimeSpan.FromSeconds(61);

            Assert.ThrowsException<InvalidRangeException>(() => _graph.SineFilter().Duration(negative));
            Assert.ThrowsException<InvalidRangeException>(() => _graph.AnullsrcFilter().Duration(negative));
            Assert.ThrowsException<InvalidRangeException>(() => Audio().AcrossfadeFilter(Audio()).Duration(tooLong));
            Assert.ThrowsException<InvalidRangeException>(() => Image().XfadeOpenclFilter(Image()).Duration(tooLong));
        }

        [TestMethod]
        public void ZeroRate_Throws()
        {
            Assert.ThrowsException<InvalidRangeException>(() => _graph.CellautoFilter().Rate(0));
            Assert.ThrowsException<InvalidRangeException>(() => _graph.GradientsFilter().Rate(0));
            Assert.ThrowsException<InvalidRangeException>(() => _graph.LifeFilter().Rate(0));
            Assert.ThrowsException<InvalidRangeException>(() => _graph.MandelbrotFilter().Rate(0));
        }

        [TestMethod]
        public void Buffer_HeightDoesNotReplaceWidth()
        {
            BufferFilter filter = _graph.BufferFilter().Width(1920).Height(1080);

            Assert.AreEqual("width=1920:height=1080", filter.GetFilterOptions());
        }

        [TestMethod]
        public void Adynamicequalizer_RangeDoesNotReplaceAttack()
        {
            AdynamicequalizerFilter filter = Audio().AdynamicequalizerFilter().Attack(20).Range(100).Mode(AdynamicequalizerMode.BoostAbove);

            Assert.AreEqual("attack=20:range=100:mode=boostabove", filter.GetFilterOptions());
        }

        [TestMethod]
        public void Blackdetect_DurationIsANumberOfSeconds()
        {
            Assert.AreEqual("d=1.5", Image().BlackdetectFilter().BlackMinDuration(TimeSpan.FromSeconds(1.5)).GetFilterOptions());
        }

        [TestMethod]
        public void Afirsrc_TakesFractions()
        {
            AfirsrcFilter filter = _graph.AfirsrcFilter().Frequency(0, 0.25, 1).Magnitude(1, 0.5, 0);

            Assert.AreEqual("f=0 0.25 1:m=1 0.5 0", filter.GetFilterOptions());
        }

        [TestMethod]
        public void Codecview_WritesTheNamesOfFFmpeg()
        {
            CodecviewFilter filter = Image().CodecviewFilter().MV(CodecviewMotionVector.bf).FrameType(CodecviewFrameType._if);

            Assert.AreEqual("mv=bf:ft=if", filter.GetFilterOptions());
        }

        [TestMethod]
        public void Aresample_WritesTheOptionsOfTheResampler()
        {
            AresampleFilter filter = Audio().AresampleFilter()
                .InChannelLayout(ChannelLayout.AV_CH_LAYOUT_STEREO)
                .OutChannelLayout(ChannelLayout.AV_CH_LAYOUT_MONO)
                .CenterMixLevel(0.5f)
                .DitherScale(0.5f)
                .FirstPts(-1024)
                .Cheby(true);

            Assert.AreEqual("ichl=stereo:ochl=mono:clev=0.5:dither_scale=0.5:first_pts=-1024:cheby=1", filter.GetFilterOptions());
        }
    }
}
