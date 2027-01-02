/*
Advanced global options:
-cpuflags flags     force specific cpu flags
-cpucount count     force specific cpu count
-hide_banner hide_banner  do not show program banner
-copy_unknown       Copy unknown stream types
-recast_media       allow recasting stream type in order to force a decoder of different media type
-benchmark          add timings for benchmarking
-benchmark_all      add timings for each task
-progress url       write program-readable progress information
-stdin              enable or disable interaction on standard input
-timelimit limit    set max runtime in seconds in CPU user time
-dump               dump each input packet
-hex                when dumping packets, also dump the payload
-vsync              video sync method
-frame_drop_threshold   frame drop threshold
-async              audio sync method
-adrift_threshold threshold  audio drift threshold
-copyts             copy timestamps
-start_at_zero      shift input timestamps to start at 0 when using copyts
-copytb mode        copy input stream time base when stream copying
-dts_delta_threshold threshold  timestamp discontinuity delta threshold
-dts_error_threshold threshold  timestamp error delta threshold
-xerror error       exit on error
-abort_on flags     abort on the specified condition flags
-filter_complex graph_description  create a complex filtergraph
-lavfi graph_description  create a complex filtergraph
-filter_complex_script filename  read complex filtergraph description from a file
-auto_conversion_filters  enable automatic conversion filters globally
-stats_period time  set the period at which ffmpeg updates stats and -progress output
-debug_ts           print timestamp debugging info
-psnr               calculate PSNR of compressed frames
-vstats             dump video coding statistics to file
-vstats_file file   dump video coding statistics to file
-vstats_version     Version of the vstats format to use.
-qphist             show QP histogram
-sdp_file file      specify a file in which to print sdp information
-qsv_device device  set QSV hardware device (DirectX adapter index, DRM path or X11 display name)
-init_hw_device args  initialise hardware device
-filter_hw_device device  set hardware device used when filtering
 */
namespace FFmpegArgs
{
    /// <summary>
    /// 
    /// </summary>
    public static class AdvancedGlobalOptionsExtension
    {


        /// <summary>
        /// Override detection of CPU count. This option is intended for testing. Do not use it unless you know what you’re doing.
        /// </summary>
        /// <param name="ffmpegArg"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public static T CpuCount<T>(this T ffmpegArg, int count) where T : BaseOption, IFFmpegArg
            => ffmpegArg.SetOptionRange("-cpucount", count, 0, int.MaxValue);

        /// <summary>
        /// Suppress printing banner.<br>
        /// </br>All FFmpeg tools will normally show a copyright notice, build options and library versions.This option can be used to suppress printing this information.
        /// </summary>
        /// <param name="ffmpegArg"></param>
        /// <returns></returns>
        public static T HideBanner<T>(this T ffmpegArg) where T : BaseArgsOptionFlag, IFFmpegArg
            => ffmpegArg.SetFlag("-hide_banner");

        /// <summary>
        /// Allow forcing a decoder of a different media type than the one detected or designated by the demuxer. Useful for decoding media data muxed as data streams.
        /// </summary>
        /// <param name="ffmpegArg"></param>
        /// <returns></returns>
        public static T RecastMedia<T>(this T ffmpegArg) where T : BaseArgsOptionFlag, IFFmpegArg
          => ffmpegArg.SetFlag("-recast_media");

        /// <summary>
        /// Set period at which encoding progress/statistics are updated. Default is 0.5 seconds.
        /// </summary>
        /// <param name="ffmpegArg"></param>
        /// <param name="time">Set period at which encoding progress/statistics are updated, must be positive. Default is 0.5 seconds.</param>
        /// <returns></returns>
        public static T StatsPeriod<T>(this T ffmpegArg, TimeSpan time) where T : BaseOption, IFFmpegArg
          => ffmpegArg.SetOptionRange("-stats_period", time, TimeSpan.FromTicks(10), TimeSpan.MaxValue);

        /// <summary>
        /// Enable automatically inserting format conversion filters in all filter graphs, including those defined by -vf, -af, -filter_complex and -lavfi. If filter format negotiation requires a conversion, the initialization of the filters will fail. Conversions can still be performed by inserting the relevant conversion filter (scale, aresample) in the graph. On by default, to explicitly disable it you need to specify -noauto_conversion_filters.
        /// </summary>
        /// <param name="ffmpegArg"></param>
        /// <returns></returns>
        public static T NoautoConversionFilters<T>(this T ffmpegArg) where T : BaseArgsOptionFlag, IFFmpegArg
            => ffmpegArg.SetFlag("-noauto_conversion_filters");

        /// <summary>
        /// Video sync method. For compatibility reasons old values can be specified as numbers. Newly added values will have to be specified as strings always.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="output"></param>
        /// <param name="vsync"></param>
        /// <returns></returns>
        [Obsolete("-vsync was removed in ffmpeg 9.0, use FpsMode of the output stream instead.")]
        public static T VSync<T>(this T output, VSyncMethod vsync) where T : BaseOption, IFFmpegArg
            => output.SetOption("-vsync", vsync);

        /// <summary>
        /// -init_hw_device<br></br>
        /// Initialise a new hardware device of the given type, optionally giving it a name and selecting
        /// the underlying device. The full argument form is <c>type[=name][:device[,key=value...]]</c>
        /// (for example <c>cuda</c>, <c>cuda=gpu0</c> or <c>vaapi:/dev/dri/renderD128</c>).<br></br>
        /// Call it once for each device.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffmpegArg"></param>
        /// <param name="args">The device specification, e.g. <c>cuda</c>, <c>cuda=gpu0</c> or <c>vaapi:/dev/dri/renderD128</c>.</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static T InitHwDevice<T>(this T ffmpegArg, string args) where T : BaseArgsOption, IFFmpegArg
            => ffmpegArg.AddOption("-init_hw_device", args);

        /// <summary>
        /// -init_hw_device <c>type[=name][:device]</c><br></br>
        /// Create a hardware device, ex: <c>cuda</c>, <c>cuda=gpu0</c>, <c>cuda:1</c> or <c>vaapi=va:/dev/dri/renderD128</c>.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffmpegArg">The command</param>
        /// <param name="type">The device type</param>
        /// <param name="name">The name to refer to the device, ffmpeg names it itself when null or empty</param>
        /// <param name="device">The underlying device (index, DRM path, ...), the default one when null or empty.<br></br>
        /// It is written as is, so options can follow it: <c>0,key=value</c></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException">The name contains ':', '@' or ','</exception>
        public static T InitHwDevice<T>(this T ffmpegArg, HwDeviceType type, string? name = null, string? device = null) where T : BaseArgsOption, IFFmpegArg
        {
            string spec = HwDeviceSpec(type, name);
            if (!string.IsNullOrEmpty(device)) spec += ":" + device;
            return ffmpegArg.InitHwDevice(spec);
        }

        /// <summary>
        /// -init_hw_device <c>type[=name]@source</c><br></br>
        /// Derive a hardware device from one created before, ex: <c>opencl=ocl@va</c>.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffmpegArg">The command</param>
        /// <param name="type">The type of the new device</param>
        /// <param name="sourceDevice">The name of the existing device</param>
        /// <param name="name">The name of the new device, ffmpeg names it itself when null or empty</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException">sourceDevice is null or empty</exception>
        /// <exception cref="ArgumentException">The name contains ':', '@' or ','</exception>
        public static T InitHwDeviceFrom<T>(this T ffmpegArg, HwDeviceType type, string sourceDevice, string? name = null) where T : BaseArgsOption, IFFmpegArg
        {
            if (string.IsNullOrEmpty(sourceDevice)) throw new ArgumentNullException(nameof(sourceDevice));
            return ffmpegArg.InitHwDevice(HwDeviceSpec(type, name) + "@" + sourceDevice);
        }

        static string HwDeviceSpec(HwDeviceType type, string? name)
        {
            if (string.IsNullOrEmpty(name)) return type.ToString();
            // ffmpeg ends the name at the first of these characters
            if (name!.IndexOfAny(new[] { ':', '@', ',' }) >= 0)
                throw new ArgumentException("A device name cannot contain ':', '@' or ','", nameof(name));
            return $"{type}={name}";
        }

        /// <summary>
        /// -filter_hw_device<br></br>
        /// Pass the hardware device with the given name (created via -init_hw_device) to any filter in any
        /// filter graph that needs it. The name refers to a device created with -init_hw_device.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffmpegArg"></param>
        /// <param name="name">The name of a device previously created with -init_hw_device.</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static T FilterHwDevice<T>(this T ffmpegArg, string name) where T : BaseOption, IFFmpegArg
            => ffmpegArg.SetOption("-filter_hw_device", name);

        /// <summary>
        /// -progress<br></br>
        /// Write the progress in lines of <c>key=value</c> for other programs to a file or url, each <see cref="StatsPeriod{T}(T, TimeSpan)"/> and at the end.<br></br>
        /// OnEncodingProgress of FFmpegRender does not need it and still works. <c>pipe:2</c> fills the error output of the result with these lines, and <c>pipe:1</c> would mix them into an output that is written to a pipe.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffmpegArg">The command</param>
        /// <param name="url">The path of a file, which is overwritten, or a url such as <c>tcp://127.0.0.1:5000</c></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static T Progress<T>(this T ffmpegArg, string url) where T : BaseOption, IFFmpegArg
            => ffmpegArg.SetOption("-progress", url);

        /// <summary>
        /// -copyts<br></br>
        /// Keep the timestamps of the inputs: ffmpeg does not shift them to start at 0.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffmpegArg">The command</param>
        /// <returns></returns>
        public static T Copyts<T>(this T ffmpegArg) where T : BaseArgsOptionFlag, IFFmpegArg
            => ffmpegArg.SetFlag("-copyts");

        /// <summary>
        /// -xerror<br></br>
        /// Stop with an error exit code at the first error, such as a corrupt packet, instead of going on.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffmpegArg">The command</param>
        /// <returns></returns>
        public static T Xerror<T>(this T ffmpegArg) where T : BaseArgsOptionFlag, IFFmpegArg
            => ffmpegArg.SetFlag("-xerror");
    }
}
