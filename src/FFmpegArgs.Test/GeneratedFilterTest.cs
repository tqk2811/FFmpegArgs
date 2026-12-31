using System.Reflection;
using FFmpegArgs.Filters.Generated;

namespace FFmpegArgs.Test
{
    /// <summary>
    /// The code which Autogens writes in FFmpegArgs.Filters.Generated.
    /// </summary>
    [TestClass]
    public class GeneratedFilterTest
    {
        /// <summary>
        /// ffmpeg 9.0 cannot read a number for this option: "const_values array too small for transition".
        /// </summary>
        [TestMethod]
        public void XfadeTransition_TakesOnlyNames()
        {
            Type[] types = typeof(XfadeFilterGen).GetMethods().Where(x => x.Name == nameof(XfadeFilterGen.transition))
                .Select(x => x.GetParameters().Single().ParameterType).ToArray();

            CollectionAssert.AreEqual(new[] { typeof(XfadeFilterGenTransition) }, types);
        }

        /// <summary>
        /// ffmpeg 8.0 removed pp. The others are still in ffmpeg 9.0, for builds with their library, so they are not obsolete.
        /// </summary>
        [DataTestMethod]
        [DataRow("PpFilterGen", true)]
        [DataRow("DerainFilterGen", false)]
        [DataRow("Dnn_classifyFilterGen", false)]
        [DataRow("Dnn_detectFilterGen", false)]
        [DataRow("Dnn_processingFilterGen", false)]
        [DataRow("SrFilterGen", false)]
        [DataRow("WhisperFilterGen", false)]
        public void FilterMissingInTheBuild_IsObsoleteOnlyIfRemoved(string name, bool isRemoved)
        {
            Type type = typeof(XfadeFilterGen).Assembly.GetType($"FFmpegArgs.Filters.Generated.{name}", throwOnError: true)!;
            MethodInfo method = typeof(FilterGeneratedExtensions).GetMethod(name)!;

            Assert.AreEqual(isRemoved, type.IsDefined(typeof(ObsoleteAttribute)));
            Assert.AreEqual(isRemoved, method.IsDefined(typeof(ObsoleteAttribute)));
        }

        static ImageMap CreateImage() => new ImageMap(new FilterGraph(), "v");
        static AudioMap CreateAudio() => new AudioMap(new FilterGraph(), "a");

        [TestMethod]
        public void Flags_AreJoinedWithPlus()
        {
            var filter = CreateImage().DrawtextFilterGen()
                .ft_load_flags(DrawtextFilterGenFt_load_flags.no_hinting | DrawtextFilterGenFt_load_flags.monochrome);

            Assert.AreEqual("no_hinting+monochrome", filter.Options["ft_load_flags"]);
        }

        [TestMethod]
        public void Flags_SingleValue_IsItsName()
        {
            var filter = CreateAudio().Ebur128FilterGen().peak(Ebur128FilterGenPeak._true);

            Assert.AreEqual("true", filter.Options["peak"]);
        }

        [TestMethod]
        public void Flags_None_IsZeroAndNotWrittenWithOthers()
        {
            Assert.AreEqual(0, (int)Ebur128FilterGenPeak.none);
            Assert.AreEqual("none", CreateAudio().Ebur128FilterGen().peak(Ebur128FilterGenPeak.none).Options["peak"]);
            Assert.AreEqual("sample", CreateAudio().Ebur128FilterGen().peak(Ebur128FilterGenPeak.none | Ebur128FilterGenPeak.sample).Options["peak"]);
        }

        [TestMethod]
        public void Flags_ZeroWithoutNone_IsNumber()
        {
            Assert.AreEqual("0", CreateImage().DrawtextFilterGen().ft_load_flags(0).Options["ft_load_flags"]);
        }

        [TestMethod]
        public void Flags_UnknownBit_Throws()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => CreateImage().DrawtextFilterGen().ft_load_flags((DrawtextFilterGenFt_load_flags)(1 << 30)));
        }

        [TestMethod]
        public void FlagsEnums_HaveOneBitPerMember()
        {
            List<Type> enums = typeof(DrawtextFilterGen).Assembly.GetTypes()
                .Where(x => x.IsEnum && x.GetCustomAttribute<FlagsAttribute>() != null)
                .ToList();

            Assert.IsTrue(enums.Count > 0);
            foreach (Type type in enums)
            {
                int[] bits = Enum.GetNames(type).Where(x => x != "none").Select(x => (int)Enum.Parse(type, x)).ToArray();
                Assert.IsTrue(bits.All(x => x != 0 && (x & (x - 1)) == 0), type.Name);
                Assert.AreEqual(bits.Length, bits.Distinct().Count(), type.Name);
            }
        }

        [TestMethod]
        public void Duration_Negative_IsAllowedWhenFFmpegTakesIt()
        {
            var filter = CreateImage().TrimFilterGen().starti(TimeSpan.FromSeconds(-1.5));

            StringAssert.StartsWith(filter.Options["starti"], "-");
        }

        [TestMethod]
        public void Duration_OutOfRangeOfFFmpeg_Throws()
        {
            Assert.ThrowsException<InvalidRangeException>(() => CreateImage().FadeFilterGen().duration(TimeSpan.FromSeconds(-1)));
            Assert.ThrowsException<InvalidRangeException>(() => CreateAudio().AcrossfadeFilterGen().duration(TimeSpan.FromSeconds(61)));
        }

        [TestMethod]
        public void IntWithConstants_TakesNameOrNumber()
        {
            Assert.AreEqual("tri", CreateAudio().AcrossfadeFilterGen().curve1(AcrossfadeFilterGenCurve1.tri).Options["curve1"]);
            Assert.AreEqual("22", CreateAudio().AcrossfadeFilterGen().curve1(22).Options["curve1"]);
            Assert.ThrowsException<InvalidRangeException>(() => CreateAudio().AcrossfadeFilterGen().curve1(23));
        }

        [TestMethod]
        public void Float_AtTheBound_IsAllowed()
        {
            // as a double, 0.01f is less than 0.01
            Assert.AreEqual("0.01", CreateAudio().A3dscopeFilterGen().xzoom(0.01f).Options["xzoom"]);
        }

        [TestMethod]
        public void Zmq_HasTheOptionsOfTheFilter()
        {
            Assert.AreEqual("tcp://*:5555", CreateImage().ZmqFilterGen().bind_address("tcp://*:5555").Options["bind_address"]);
        }

        [TestMethod]
        public void SharedOptions_AreGenerated()
        {
            Assert.AreEqual("0", CreateImage().ErosionFilterGen().threshold0(0).Options["threshold0"]);
            FilterGraph graph = new FilterGraph();
            Assert.AreEqual("nearest", new ImageMap(graph, "v0").BlendFilterGen(new ImageMap(graph, "v1")).ts_sync_mode(BlendFilterGenTs_sync_mode.nearest).Options["ts_sync_mode"]);
            Assert.AreEqual("1", CreateAudio().AresampleFilterGen()._async(1).Options["async"]);
        }

        [TestMethod]
        public void Array_IsJoinedWithPipe()
        {
            var filter = CreateAudio().AformatFilterGen()
                .sample_fmts(AVSampleFormat.AV_SAMPLE_FMT_S16, AVSampleFormat.AV_SAMPLE_FMT_FLT)
                .sample_rates(44100, 48000);

            Assert.AreEqual("s16|flt", filter.Options["sample_fmts"]);
            Assert.AreEqual("44100|48000", filter.Options["sample_rates"]);
        }

        [TestMethod]
        public void ShortAlias_IsNotGenerated()
        {
            Assert.IsNotNull(typeof(SetdarFilterGen).GetMethod("ratio"));
            Assert.IsNull(typeof(SetdarFilterGen).GetMethod("r"));// ratio, declared 3 times by ffmpeg
        }

        [TestMethod]
        public void ReadOnlyOption_IsNotGenerated()
        {
            Assert.IsNull(typeof(Ebur128FilterGen).GetMethod("true_peak"));
        }

        [TestMethod]
        public void FilterWithoutOption_IsGenerated()
        {
            Assert.AreEqual("[v]hflip[f_0]", CreateImage().HflipFilterGen().GetFilterValue());
        }

        [TestMethod]
        public void Ebur128_VideoIsTheFirstOutput()
        {
            var filter = CreateAudio().Ebur128FilterGen(video: true);

            Assert.AreEqual("[a]ebur128=video=1[f_0_v][f_0_a]", filter.GetFilterValue());
            Assert.AreEqual("f_0_v", filter.ImageMapOut.MapName);
            Assert.AreEqual("f_0_a", filter.AudioMapOut.MapName);
        }

        [TestMethod]
        public void Ebur128_WithoutVideo_HasOnlyAudio()
        {
            var filter = CreateAudio().Ebur128FilterGen();

            Assert.AreEqual("[a]ebur128=video=0[f_0_a]", filter.GetFilterValue());
            Assert.ThrowsException<InvalidOperationException>(() => filter.ImageMapOut);
        }

        [TestMethod]
        public void Aphasemeter_AudioIsTheFirstOutput()
        {
            Assert.AreEqual("[a]aphasemeter=video=1[f_0_a][f_0_v]", CreateAudio().AphasemeterFilterGen().GetFilterValue());
        }

        [TestMethod]
        public void Avsynctest_HasAudioAndVideo()
        {
            Assert.AreEqual("avsynctest[f_0_a][f_0_v]", new FilterGraph().AvsynctestFilterGen().GetFilterValue());
        }
    }
}
