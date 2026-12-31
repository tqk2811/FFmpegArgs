using System.Reflection;
using FFmpegArgs.Filters.Generated;

namespace FFmpegArgs.Test
{
    /// <summary>
    /// The generated filters with N inputs tell ffmpeg how many they have, otherwise it fails with
    /// "More input link labels specified for filter 'hstack' than it has inputs".
    /// </summary>
    [TestClass]
    public class GeneratedFilterInputTest
    {
        /// <summary>
        /// The inputs of headphone, lv2 and mergeplanes follow from other options, which only the caller knows.
        /// </summary>
        [DataTestMethod]
        [DataRow("Hstack", 2, "inputs=2")]
        [DataRow("Hstack", 3, "inputs=3")]
        [DataRow("Hstack_qsv", 2, "inputs=2")]
        [DataRow("Hstack_qsv", 3, "inputs=3")]
        [DataRow("Hstack_vaapi", 2, "inputs=2")]
        [DataRow("Hstack_vaapi", 3, "inputs=3")]
        [DataRow("Vstack", 2, "inputs=2")]
        [DataRow("Vstack", 3, "inputs=3")]
        [DataRow("Vstack_qsv", 2, "inputs=2")]
        [DataRow("Vstack_qsv", 3, "inputs=3")]
        [DataRow("Vstack_vaapi", 2, "inputs=2")]
        [DataRow("Vstack_vaapi", 3, "inputs=3")]
        [DataRow("Xstack", 2, "inputs=2")]
        [DataRow("Xstack", 3, "inputs=3")]
        [DataRow("Xstack_qsv", 2, "inputs=2")]
        [DataRow("Xstack_qsv", 3, "inputs=3")]
        [DataRow("Xstack_vaapi", 2, "inputs=2")]
        [DataRow("Xstack_vaapi", 3, "inputs=3")]
        [DataRow("Mix", 2, "inputs=2")]
        [DataRow("Mix", 3, "inputs=3")]
        [DataRow("Amix", 2, "inputs=2")]
        [DataRow("Amix", 3, "inputs=3")]
        [DataRow("Amerge", 2, "inputs=2")]
        [DataRow("Amerge", 3, "inputs=3")]
        [DataRow("Join", 2, "inputs=2")]
        [DataRow("Join", 3, "inputs=3")]
        [DataRow("Program_opencl", 2, "inputs=2")]
        [DataRow("Program_opencl", 3, "inputs=3")]
        [DataRow("Interleave", 2, "nb_inputs=2")]
        [DataRow("Interleave", 3, "nb_inputs=3")]
        [DataRow("Ainterleave", 2, "nb_inputs=2")]
        [DataRow("Ainterleave", 3, "nb_inputs=3")]
        [DataRow("Signature", 2, "nb_inputs=2")]
        [DataRow("Signature", 3, "nb_inputs=3")]
        [DataRow("Xmedian", 3, "inputs=3")]
        [DataRow("Xmedian", 4, "inputs=4")]
        [DataRow("Afir", 2, "")]
        [DataRow("Afir", 3, "nbirs=2")]
        [DataRow("Acrossfade", 2, "")]
        [DataRow("Acrossfade", 3, "inputs=3")]
        [DataRow("Libplacebo", 1, "")]
        [DataRow("Libplacebo", 3, "inputs=3")]
        [DataRow("Bm3d", 1, "")]
        [DataRow("Bm3d", 2, "ref=1")]
        [DataRow("Decimate", 1, "")]
        [DataRow("Decimate", 2, "ppsrc=1")]
        [DataRow("Fieldmatch", 1, "")]
        [DataRow("Fieldmatch", 2, "ppsrc=1")]
        [DataRow("Guided", 1, "")]
        [DataRow("Guided", 2, "guidance=on")]
        [DataRow("Limitdiff", 2, "")]
        [DataRow("Limitdiff", 3, "reference=1")]
        [DataRow("Premultiply", 1, "inplace=1")]
        [DataRow("Premultiply", 2, "")]
        [DataRow("Unpremultiply", 1, "inplace=1")]
        [DataRow("Unpremultiply", 2, "")]
        [DataRow("Headphone", 2, "")]
        [DataRow("Lv2", 2, "")]
        [DataRow("Mergeplanes", 2, "")]
        public void Inputs_AreWritten(string name, int inputCount, string expected)
        {
            MethodInfo method = GetMethod(name);
            BaseFilter filter = Create(method, inputCount);

            Assert.AreEqual(inputCount, ((IFilter)filter).MapsIn.Count());
            Assert.AreEqual(expected, filter.GetFilterOptions());
        }

        [TestMethod]
        public void EveryFilterWithNInputs_IsTested()
        {
            string[] tested = typeof(GeneratedFilterInputTest).GetMethod(nameof(Inputs_AreWritten))!.GetCustomAttributes<DataRowAttribute>()
                .Select(x => $"{x.Data[0]}FilterGen").Distinct().ToArray();
            string[] filters = typeof(FilterGeneratedExtensions).GetMethods()
                .Where(x => x.GetParameters().LastOrDefault()?.IsDefined(typeof(ParamArrayAttribute)) == true)
                .Select(x => x.Name).ToArray();

            CollectionAssert.AreEquivalent(filters, tested);
        }

        [TestMethod]
        public void OptionMethod_OverridesTheCount()
        {
            ImageMap[] images = CreateMaps<ImageMap>(3);

            Assert.AreEqual("inputs=2", images[0].HstackFilterGen(images[1], images[2]).inputs(2).GetFilterOptions());
            Assert.AreEqual("inplace=0", CreateMaps<ImageMap>(1)[0].PremultiplyFilterGen().inplace(false).GetFilterOptions());
        }

        /// <summary>
        /// ffmpeg connects an unused stream to a missing input, and rejects the ones it does not have.
        /// </summary>
        [DataTestMethod]
        [DataRow("Hstack", 1)]
        [DataRow("Afir", 1)]
        [DataRow("Limitdiff", 1)]
        [DataRow("Limitdiff", 4)]
        [DataRow("Bm3d", 3)]
        [DataRow("Decimate", 3)]
        [DataRow("Fieldmatch", 3)]
        [DataRow("Guided", 3)]
        [DataRow("Premultiply", 3)]
        [DataRow("Unpremultiply", 3)]
        public void WrongNumberOfInputs_Throws(string name, int inputCount)
        {
            TargetInvocationException ex = Assert.ThrowsException<TargetInvocationException>(() => Create(GetMethod(name), inputCount));
            Assert.IsInstanceOfType(ex.InnerException, typeof(InvalidRangeException));
        }

        static MethodInfo GetMethod(string name) => typeof(FilterGeneratedExtensions).GetMethod($"{name}FilterGen")!;

        static BaseFilter Create(MethodInfo method, int inputCount)
        {
            if (method.GetParameters()[0].ParameterType == typeof(AudioMap))
            {
                AudioMap[] audios = CreateMaps<AudioMap>(inputCount);
                return (BaseFilter)method.Invoke(null, new object[] { audios[0], audios.Skip(1).ToArray() })!;
            }
            ImageMap[] images = CreateMaps<ImageMap>(inputCount);
            return (BaseFilter)method.Invoke(null, new object[] { images[0], images.Skip(1).ToArray() })!;
        }

        static T[] CreateMaps<T>(int count) where T : BaseMap
        {
            FilterGraph graph = new FilterGraph();
            return Enumerable.Range(0, count)
                .Select(x => (T)(BaseMap)(typeof(T) == typeof(AudioMap) ? new AudioMap(graph, $"m{x}") : new ImageMap(graph, $"m{x}")))
                .ToArray();
        }
    }
}
