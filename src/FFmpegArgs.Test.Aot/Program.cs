namespace FFmpegArgs.Test.Aot
{
    /// <summary>
    /// The library reads names and attributes of enums with reflection. Each check goes through one of those places.
    /// </summary>
    internal static class Program
    {
        static int _failed;

        static int Main()
        {
            Check("generated filter, name", "tri", () => CreateAudio().AcrossfadeFilterGen().curve1(AcrossfadeFilterGenCurve1.tri).Options["curve1"]);
            Check("generated filter, flags", "sample+true",
                () => CreateAudio().Ebur128FilterGen().peak(Ebur128FilterGenPeak.sample | Ebur128FilterGenPeak._true).Options["peak"]);
            Check("-fflags", "+genpts+igndts", () => CreateInput().Fflags(Fflags.genpts | Fflags.igndts).Options["-fflags"]);
            Check("-rtsp_transport", "tcp", () => CreateInput().RtspTransport(RtspTransport.tcp).Options["-rtsp_transport"]);
            Check("sws_flags", "bicubic+accurate_rnd", () => (SwsFlags.bicubic | SwsFlags.accurate_rnd).ToFFmpegFlags());
            Check("sample format", "s16", () => AVSampleFormat.AV_SAMPLE_FMT_S16.GetEnumAttribute<NameAttribute>().Name);
            Check("ffplay", "lavfi", () => new FFplayArg().F(DemuxingFileFormat.lavfi).Options["-f"]);
            Check("sei", "identifier+timing",
                () => CreateOutput().ImageStream.H264_vaapi_Codec().Sei(H264_vaapi_Sei.Identifier, H264_vaapi_Sei.Timing).Options["-sei"]);
            Check("disposition", "default+forced", () =>
            {
                ImageFileOutput output = CreateOutput();
                output.ImageStream.Disposition(Disposition.@default | Disposition.forced);
                return output.ImageStream.Options["-disposition"];
            });
            Check("-init_hw_device", "-init_hw_device opencl=ocl@va",
                () => string.Join(" ", new FFmpegArg().InitHwDeviceFrom(HwDeviceType.opencl, "va", "ocl").GetGlobalArgs()));
            Check("hwmap", "read+direct", () => CreateImage().HwmapFilter().Mode(HwmapMode.read | HwmapMode.direct).Options["mode"]);
            Check("vaapi color name", "arib-std-b67", () => CreateImage().TonemapVaapiFilter().Transfer(ColorTrc.arib_std_b67).Options["transfer"]);
            Check("full command",
                "-i a.mp4 -filter_complex [0:v:0]fps=fps=25/1[f_0] -c:v:0 h264_nvenc -preset:v:0 p4 -rc:v:0 cbr -map [f_0] out.mp4", () =>
            {
                FFmpegArg ffmpegArg = new FFmpegArg();
                ImageMap map = ffmpegArg.AddInput(new VideoFileInput("a.mp4")).ImageMaps.First().FpsFilter().Fps(25).MapOut;
                ImageFileOutput output = new ImageFileOutput("out.mp4", map);
                output.ImageStream.H264_nvenc_Codec().Preset(H264_nvenc_Preset.p4).Rc(H264_nvenc_RateControl.cbr);
                ffmpegArg.AddOutput(output);
                return string.Join(" ", ffmpegArg.GetFullCommandline(false));
            });

            Console.WriteLine(_failed == 0 ? "All checks passed" : $"{_failed} checks failed");
            return _failed == 0 ? 0 : 1;
        }

        static void Check(string name, string expected, Func<string> getActual)
        {
            string actual;
            try
            {
                actual = getActual();
            }
            catch (Exception ex)
            {
                actual = ex.ToString();
            }
            bool isPassed = actual == expected;
            if (!isPassed) _failed++;
            Console.WriteLine(isPassed ? $"ok   {name}" : $"FAIL {name}: expected '{expected}', got '{actual}'");
        }

        static AudioMap CreateAudio() => new AudioMap(new FilterGraph(), "a");
        static VideoFileInput CreateInput() => new VideoFileInput("a.mp4");
        static ImageFileOutput CreateOutput() => new ImageFileOutput("out.mp4", CreateImage());
        static ImageMap CreateImage() => new ImageMap(new FilterGraph(), "v");
    }
}
