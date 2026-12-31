using FFmpegArgs.Filters.AudioSinks;
using FFmpegArgs.Filters.AudioSources;
using FFmpegArgs.Filters.VideoSinks;

namespace FFmpegArgs.Test
{
    [TestClass]
    public class SinkFilterTest
    {
        [DataTestMethod]
        [DataRow(true, "color,nullsink")]
        [DataRow(false, "color[f_0];[f_0]nullsink")]
        public void Nullsink_HasNoOutput(bool useChain, string expected)
        {
            FilterGraph graph = new FilterGraph();
            graph.ColorFilter().MapOut.NullsinkFilter();

            Assert.AreEqual(expected, graph.GetFiltersArgs(false, useChain));
        }

        [DataTestMethod]
        [DataRow(true, "anullsrc,anullsink")]
        [DataRow(false, "anullsrc[f_0];[f_0]anullsink")]
        public void Anullsink_HasNoOutput(bool useChain, string expected)
        {
            FilterGraph graph = new FilterGraph();
            graph.AnullsrcFilter().MapOut.AnullsinkFilter();

            Assert.AreEqual(expected, graph.GetFiltersArgs(false, useChain));
        }

        /// <summary>
        /// buffersink/abuffersink are for the libavfilter API: the ffmpeg command line hangs on them.
        /// </summary>
        [TestMethod]
        public void Buffersinks_AreNotOffered()
        {
            string[] names = new[] { typeof(NullsinkFilter), typeof(AnullsinkFilter) }
                .SelectMany(x => x.Assembly.GetExportedTypes())
                .Select(x => x.Name)
                .Where(x => x.Contains("buffersink", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            Assert.AreEqual("", string.Join(",", names));
        }
    }
}
