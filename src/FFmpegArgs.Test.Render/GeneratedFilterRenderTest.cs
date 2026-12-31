using FFmpegArgs.Filters.Generated;

namespace FFmpegArgs.Test
{
    /// <summary>
    /// ffmpeg checks the options and the order of the outputs of the generated filters.
    /// </summary>
    [TestClass]
    public class GeneratedFilterRenderTest
    {
        [TestMethod]
        public void Ebur128_Video()
            => RenderMixed(nameof(Ebur128_Video), audio => audio.Ebur128FilterGen(video: true).peak(Ebur128FilterGenPeak.sample | Ebur128FilterGenPeak._true));

        [TestMethod]
        public void Aphasemeter_Video()
            => RenderMixed(nameof(Aphasemeter_Video), audio => audio.AphasemeterFilterGen());

        [TestMethod]
        public void Aiir_Response()
            => RenderMixed(nameof(Aiir_Response), audio => audio.AiirFilterGen(response: true));

        [TestMethod]
        public void Avsynctest()
        {
            FFmpegArg ffmpegArg = new FFmpegArg().OverWriteOutput();
            CreateAudio(ffmpegArg);// a command needs an input
            var filter = ffmpegArg.FilterGraph.AvsynctestFilterGen().duration(TimeSpan.FromSeconds(1));
            RenderOutputs(nameof(Avsynctest), ffmpegArg, filter.ImageMapOut, filter.AudioMapOut);
        }

        [TestMethod]
        public void Flags_NegativeDuration_Array()
        {
            FFmpegArg ffmpegArg = new FFmpegArg().OverWriteOutput();
            ImageMap image = ffmpegArg.FilterGraph.ColorFilterGen().duration(TimeSpan.FromSeconds(1)).MapOut
                .TrimFilterGen().starti(TimeSpan.FromSeconds(-1)).MapOut
                .NoiseFilterGen().alls(20).allf(NoiseFilterGenAllf.t | NoiseFilterGenAllf.u).MapOut
                .HflipFilterGen().MapOut;
            AudioMap audio = CreateAudio(ffmpegArg)
                .AformatFilterGen().sample_fmts(AVSampleFormat.AV_SAMPLE_FMT_S16, AVSampleFormat.AV_SAMPLE_FMT_FLT).sample_rates(44100, 48000).MapOut;
            RenderOutputs(nameof(Flags_NegativeDuration_Array), ffmpegArg, image, audio);
        }

        static AudioMap CreateAudio(FFmpegArg ffmpegArg)
        {
            AudioFilterGraphInput input = new AudioFilterGraphInput();
            input.FilterGraph.SineFilterGen().duration(TimeSpan.FromSeconds(1)).MapOut
                .AformatFilterGen().channel_layouts(ChannelLayout.AV_CH_LAYOUT_STEREO);
            return ffmpegArg.AddAudiosInput(input).First();
        }

        static void RenderMixed(string name, Func<AudioMap, MixedOutputFilter<AudioMap>> createFilter)
        {
            FFmpegArg ffmpegArg = new FFmpegArg().OverWriteOutput();
            MixedOutputFilter<AudioMap> filter = createFilter(CreateAudio(ffmpegArg));
            RenderOutputs(name, ffmpegArg, filter.ImageMapOut, filter.AudioMapOut);
        }

        static void RenderOutputs(string name, FFmpegArg ffmpegArg, ImageMap image, AudioMap audio)
        {
            string outputFileName = $"{name}.mkv";
            ffmpegArg.AddOutput(new VideoFileOutput(outputFileName, image, audio));
            ffmpegArg.TestRender($"{name}.txt", outputFileName);
        }
    }
}
