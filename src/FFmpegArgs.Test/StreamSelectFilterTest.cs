using FFmpegArgs.Filters.AudioSources;

namespace FFmpegArgs.Test
{
    [TestClass]
    public class StreamSelectFilterTest
    {
        [TestMethod]
        public void StreamSelect_Video_RemapsAndCountsOutputs()
        {
            FilterGraph graph = new FilterGraph { AutoSinkUnusedMapOut = true };
            var in0 = graph.NullsrcFilter().MapOut;
            var in1 = graph.NullsrcFilter().MapOut;

            var ss = new[] { in0, in1 }.StreamSelectFilter(1, 0);//swap: out0=in1, out1=in0

            Assert.AreEqual(2, ss.MapsOut.Count());
            string args = graph.GetFiltersArgs(false, false);
            Assert.IsTrue(args.Contains("streamselect"), args);
            Assert.IsTrue(args.Contains("inputs=2"), args);
            Assert.IsTrue(args.Contains("map=1 0"), args);
        }

        [TestMethod]
        public void AStreamSelect_Audio_RemapsAndCountsOutputs()
        {
            FilterGraph graph = new FilterGraph { AutoSinkUnusedMapOut = true };
            var in0 = graph.AnullsrcFilter().MapOut;
            var in1 = graph.AnullsrcFilter().MapOut;

            var ass = new[] { in0, in1 }.AStreamSelectFilter(0);//1 output = in0

            Assert.AreEqual(1, ass.MapsOut.Count());
            string args = graph.GetFiltersArgs(false, false);
            Assert.IsTrue(args.Contains("astreamselect"), args);
            Assert.IsTrue(args.Contains("inputs=2"), args);
            Assert.IsTrue(args.Contains("map=0"), args);
        }

        [TestMethod]
        public void StreamSelect_RequiresAtLeastTwoInputs()
        {
            FilterGraph graph = new FilterGraph { AutoSinkUnusedMapOut = true };
            var in0 = graph.NullsrcFilter().MapOut;
            Assert.ThrowsException<InvalidRangeException>(() => new[] { in0 }.StreamSelectFilter(0));
        }

        [TestMethod]
        public void StreamSelect_MapIndexOutOfRangeThrows()
        {
            FilterGraph graph = new FilterGraph { AutoSinkUnusedMapOut = true };
            var in0 = graph.NullsrcFilter().MapOut;
            var in1 = graph.NullsrcFilter().MapOut;
            Assert.ThrowsException<InvalidRangeException>(() => new[] { in0, in1 }.StreamSelectFilter(2));
        }
    }
}
