using System.Globalization;
using FFmpegArgs.Filters.Generated;

namespace FFmpegArgs.Test
{
    /// <summary>
    /// ffmpeg connects every input of the generated filters with N inputs.<br></br>
    /// Not here: fieldmatch with ppsrc=1, it stops ffmpeg 8.0.1 and 9.0 with "Assertion fm-&gt;got_frame[0] == 0 failed" on any input,
    /// and the filters which need a GPU (qsv, vaapi, OpenCL, libplacebo).
    /// </summary>
    [TestClass]
    public class GeneratedFilterInputRenderTest
    {
        static readonly Dictionary<string, Func<ImageMap[], ImageMap>> _imageFilters = new Dictionary<string, Func<ImageMap[], ImageMap>>
        {
            ["hstack 2"] = x => x[0].HstackFilterGen(x[1]).MapOut,
            ["hstack 3"] = x => x[0].HstackFilterGen(x[1], x[2]).MapOut,
            ["vstack 3"] = x => x[0].VstackFilterGen(x[1], x[2]).MapOut,
            ["xstack 3"] = x => x[0].XstackFilterGen(x[1], x[2]).layout("0_0|w0_0|0_h0").MapOut,
            ["mix 3"] = x => x[0].MixFilterGen(x[1], x[2]).MapOut,
            ["xmedian 3"] = x => x[0].XmedianFilterGen(x[1], x[2]).MapOut,
            ["interleave 3"] = x => x[0].InterleaveFilterGen(x[1], x[2]).MapOut,
            ["signature 3"] = x => x[0].SignatureFilterGen(x[1], x[2]).MapOut,
            ["bm3d 1"] = x => x[0].Bm3dFilterGen().MapOut,
            ["bm3d 2"] = x => x[0].Bm3dFilterGen(x[1]).MapOut,
            ["decimate 2"] = x => x[0].DecimateFilterGen(x[1]).MapOut,
            ["guided 1"] = x => x[0].GuidedFilterGen().MapOut,
            ["guided 2"] = x => x[0].GuidedFilterGen(x[1]).MapOut,
            ["limitdiff 2"] = x => x[0].LimitdiffFilterGen(x[1]).MapOut,
            ["limitdiff 3"] = x => x[0].LimitdiffFilterGen(x[1], x[2]).MapOut,
            ["premultiply 1"] = x => x[0].PremultiplyFilterGen().MapOut,
            ["premultiply 2"] = x => x[0].PremultiplyFilterGen(x[1]).MapOut,
            ["unpremultiply 1"] = x => x[0].UnpremultiplyFilterGen().MapOut,
            ["unpremultiply 2"] = x => x[0].UnpremultiplyFilterGen(x[1]).MapOut,
        };
        static readonly Dictionary<string, Func<AudioMap[], AudioMap>> _audioFilters = new Dictionary<string, Func<AudioMap[], AudioMap>>
        {
            ["amix 3"] = x => x[0].AmixFilterGen(x[1], x[2]).MapOut,
            ["amerge 3"] = x => x[0].AmergeFilterGen(x[1], x[2]).MapOut,
            ["join 3"] = x => x[0].JoinFilterGen(x[1], x[2]).MapOut,
            ["ainterleave 3"] = x => x[0].AinterleaveFilterGen(x[1], x[2]).MapOut,
            ["afir 2"] = x => x[0].AfirFilterGen(x[1]).MapOut,
            ["afir 3"] = x => x[0].AfirFilterGen(x[1], x[2]).MapOut,
            ["acrossfade 2"] = x => x[0].AcrossfadeFilterGen(x[1]).nb_samples(1000).MapOut,
            ["acrossfade 3"] = x => x[0].AcrossfadeFilterGen(x[1], x[2]).nb_samples(1000).MapOut,
        };

        static IEnumerable<object[]> ImageFilters => _imageFilters.Keys.Select(x => new object[] { x });
        static IEnumerable<object[]> AudioFilters => _audioFilters.Keys.Select(x => new object[] { x });

        [DataTestMethod]
        [DynamicData(nameof(ImageFilters))]
        public void ImageInputs_AreConnected(string name)
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            ImageMap[] images = CreateInputs(name, () => ffmpegArg.AddImagesInput(new ImageFilterGraphInput(x => x.TestsrcFilterGen().size(new Size(64, 64)).duration(TimeSpan.FromSeconds(1)))).First());
            ffmpegArg.AddOutput(new ImagePipeOutput(Stream.Null, MuxingFileFormat.rawvideo, _imageFilters[name](images)));

            AssertRenders(ffmpegArg);
        }

        [DataTestMethod]
        [DynamicData(nameof(AudioFilters))]
        public void AudioInputs_AreConnected(string name)
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            AudioMap[] audios = CreateInputs(name, () => ffmpegArg.AddAudiosInput(new AudioFilterGraphInput(x => x.SineFilterGen().duration(TimeSpan.FromSeconds(1)))).First());
            ffmpegArg.AddOutput(new AudioPipeOutput(Stream.Null, MuxingFileFormat.wav, _audioFilters[name](audios)));

            AssertRenders(ffmpegArg);
        }

        static T[] CreateInputs<T>(string name, Func<T> create)
            => Enumerable.Range(0, int.Parse(name.Split(' ')[1], CultureInfo.InvariantCulture)).Select(_ => create()).ToArray();

        static void AssertRenders(FFmpegArg ffmpegArg)
        {
            FFmpegRenderResult result = ffmpegArg.Render().Execute();
            Assert.AreEqual(0, result.ExitCode, string.Join(Environment.NewLine, result.ErrorDatas));
        }
    }
}
