using FFmpegArgs.Filters.AudioSources;
using FFmpegArgs.Filters.OpenCLVideoFilters;

namespace FFmpegArgs.Test.FilterOptions
{
    /// <summary>
    /// Filters whose number of inputs depends on an option.
    /// </summary>
    [TestClass]
    public class FilterInputTest
    {
        private readonly FilterGraph _graph = new FilterGraph();

        private ImageMap Image() => _graph.ColorFilter().MapOut;
        private AudioMap Audio() => _graph.AnullsrcFilter().MapOut;

        [TestMethod]
        public void Arnndn_HasAName()
        {
            Assert.AreEqual("[f_0]arnndn=m=cb.rnnn[f_1]", Audio().ArnndnFilter().Model("cb.rnnn").ToString());
        }

        [TestMethod]
        public void Afir_CountsTheImpulseStreams()
        {
            Assert.AreEqual("[f_0][f_1]afir=nbirs=1[f_2]", Audio().AfirFilter(Audio()).ToString());
            Assert.AreEqual("[f_3][f_4][f_5]afir=nbirs=2:ir=1[f_6]", Audio().AfirFilter(Audio(), Audio()).Ir(1).ToString());
        }

        [TestMethod]
        public void ProgramOpencl_CountsTheInputs()
        {
            Assert.AreEqual("[f_0]program_opencl=inputs=1[f_1]", Image().ProgramOpenclFilter().ToString());
            Assert.AreEqual("[f_2][f_3]program_opencl=inputs=2[f_4]", Image().ProgramOpenclFilter(Image()).ToString());
        }

        [TestMethod]
        public void Bm3d_TakesTheReferenceStream()
        {
            Assert.AreEqual("[f_0]bm3d[f_1]", Image().Bm3dFilter().ToString());
            Assert.AreEqual("[f_2][f_3]bm3d=ref=1:estim=final[f_4]", Image().Bm3dFilter(Image()).Estim(Bm3dEstim.final).ToString());
        }

        [TestMethod]
        public void Decimate_TakesTheCleanSource()
        {
            Assert.AreEqual("[f_0]decimate[f_1]", Image().DecimateFilter().ToString());
            Assert.AreEqual("[f_2][f_3]decimate=ppsrc=1[f_4]", Image().DecimateFilter(Image()).ToString());
        }
    }
}
