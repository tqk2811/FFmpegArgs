namespace FFplayArgs
{
    /// <summary>
    /// "Advanced options" of ffplay -h (https://ffmpeg.org/ffplay.html#Advanced-options)
    /// </summary>
    public static class FFplayAdvancedOptionsExtension
    {
        /// <summary>
        /// Generate a report (log file in the working directory).
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <returns></returns>
        public static T Report<T>(this T ffplayArg) where T : FFplayArg
            => ffplayArg.SetFlag("-report");

        /// <summary>
        /// Set maximum size of a single allocated block, in bytes.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="maxAlloc">In bytes, at least 1, or -1 for no limit. The limit is for each block, not for the total memory.<br></br>
        /// ffplay on 64-bit Windows lowers values above 2147483647 to that number: only -1 allows larger blocks there</param>
        /// <returns></returns>
        public static T MaxAlloc<T>(this T ffplayArg, long maxAlloc) where T : FFplayArg
            => maxAlloc == -1 ? ffplayArg.SetOption("-max_alloc", "-1") : ffplayArg.SetOptionRange("-max_alloc", maxAlloc, 1, long.MaxValue);

        /// <summary>
        /// Force specific cpu flags.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="flags"></param>
        /// <returns></returns>
        public static T CpuFlags<T>(this T ffplayArg, string flags) where T : FFplayArg
            => ffplayArg.SetOption("-cpuflags", flags);

        /// <summary>
        /// Force specific cpu count.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="count">From 0 to INT_MAX</param>
        /// <returns></returns>
        public static T CpuCount<T>(this T ffplayArg, int count) where T : FFplayArg
            => ffplayArg.SetOptionRange("-cpucount", count, 0, int.MaxValue);

        /// <summary>
        /// Do not show program banner.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <returns></returns>
        public static T HideBanner<T>(this T ffplayArg) where T : FFplayArg
            => ffplayArg.SetFlag("-hide_banner");

        /// <summary>
        /// Select desired audio stream. Overrides the stream used by the audio filters.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="streamSpecifier">ex: a:1</param>
        /// <returns></returns>
        public static T Ast<T>(this T ffplayArg, string streamSpecifier) where T : FFplayArg
            => ffplayArg.SetOption("-ast", streamSpecifier);

        /// <summary>
        /// Select desired video stream. Overrides the stream used by the video filters.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="streamSpecifier">ex: v:1</param>
        /// <returns></returns>
        public static T Vst<T>(this T ffplayArg, string streamSpecifier) where T : FFplayArg
            => ffplayArg.SetOption("-vst", streamSpecifier);

        /// <summary>
        /// Select desired subtitle stream.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="streamSpecifier">ex: s:1</param>
        /// <returns></returns>
        public static T Sst<T>(this T ffplayArg, string streamSpecifier) where T : FFplayArg
            => ffplayArg.SetOption("-sst", streamSpecifier);

        /// <summary>
        /// Show status (stream duration, codec parameters, current position, audio/video synchronisation drift). Shown by default unless the log level is lower than info.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="enable">false: -nostats</param>
        /// <returns></returns>
        public static T Stats<T>(this T ffplayArg, bool enable = true) where T : FFplayArg
            => ffplayArg.SetToggle("stats", enable);

        /// <summary>
        /// Non spec compliant optimizations.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <returns></returns>
        public static T Fast<T>(this T ffplayArg) where T : FFplayArg
            => ffplayArg.SetFlag("-fast");

        /// <summary>
        /// Generate pts.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <returns></returns>
        public static T Genpts<T>(this T ffplayArg) where T : FFplayArg
            => ffplayArg.SetFlag("-genpts");

        /// <summary>
        /// Let decoder reorder pts.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="mode"></param>
        /// <returns></returns>
        public static T Drp<T>(this T ffplayArg, OnOffAuto mode) where T : FFplayArg
            => ffplayArg.SetOption("-drp", mode.GetEnumAttribute<NameAttribute>().Name);

        /// <summary>
        /// Decode at a lower resolution, if the decoder supports it.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="lowres">0: full size, 1: 1/2, 2: 1/4, 3: 1/8</param>
        /// <returns></returns>
        public static T Lowres<T>(this T ffplayArg, int lowres) where T : FFplayArg
            => ffplayArg.SetOptionRange("-lowres", lowres, 0, int.MaxValue);

        /// <summary>
        /// Set the master clock of the audio-video sync. Default is <see cref="SyncType.Audio"/>.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static T Sync<T>(this T ffplayArg, SyncType type) where T : FFplayArg
            => ffplayArg.SetOption("-sync", type.GetEnumAttribute<NameAttribute>().Name);

        /// <summary>
        /// Exit at the end.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <returns></returns>
        public static T AutoExit<T>(this T ffplayArg) where T : FFplayArg
            => ffplayArg.SetFlag("-autoexit");

        /// <summary>
        /// Exit on key down.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <returns></returns>
        public static T ExitOnKeyDown<T>(this T ffplayArg) where T : FFplayArg
            => ffplayArg.SetFlag("-exitonkeydown");

        /// <summary>
        /// Exit on mouse down.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <returns></returns>
        public static T ExitOnMouseDown<T>(this T ffplayArg) where T : FFplayArg
            => ffplayArg.SetFlag("-exitonmousedown");

        /// <summary>
        /// Set number of times the playback shall be looped.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="count">0: forever</param>
        /// <returns></returns>
        public static T Loop<T>(this T ffplayArg, int count) where T : FFplayArg
            => ffplayArg.SetOptionRange("-loop", count, 0, int.MaxValue);

        /// <summary>
        /// Drop video frames when cpu is too slow. By default frames are dropped only if the master clock is not video.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="enable">false: -noframedrop</param>
        /// <returns></returns>
        public static T Framedrop<T>(this T ffplayArg, bool enable = true) where T : FFplayArg
            => ffplayArg.SetToggle("framedrop", enable);

        /// <summary>
        /// Do not limit the input buffer size (useful with realtime streams). Enabled by default for realtime streams.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="enable">false: -noinfbuf</param>
        /// <returns></returns>
        public static T Infbuf<T>(this T ffplayArg, bool enable = true) where T : FFplayArg
            => ffplayArg.SetToggle("infbuf", enable);

        /// <summary>
        /// Set the x position for the left of the window. Default is a centered window.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="x"></param>
        /// <returns></returns>
        public static T Left<T>(this T ffplayArg, int x) where T : FFplayArg
            => ffplayArg.SetOption("-left", x);

        /// <summary>
        /// Set the y position for the top of the window. Default is a centered window.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        public static T Top<T>(this T ffplayArg, int y) where T : FFplayArg
            => ffplayArg.SetOption("-top", y);

        /// <summary>
        /// Set the video filters from a raw filtergraph. Not allowed together with video filters in <see cref="FFplayArg.FilterGraph"/>.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="filterGraph"></param>
        /// <returns></returns>
        public static T Vf<T>(this T ffplayArg, string filterGraph) where T : FFplayArg
            => ffplayArg.SetOption("-vf", filterGraph);

        /// <summary>
        /// Rdft speed.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="milliseconds">From 1 to INT_MAX</param>
        /// <returns></returns>
        public static T RdftSpeed<T>(this T ffplayArg, int milliseconds) where T : FFplayArg
            => ffplayArg.SetOptionRange("-rdftspeed", milliseconds, 1, int.MaxValue);

        /// <summary>
        /// Force audio decoder.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="decoderName">Name of the decoder (ffplay -decoders)</param>
        /// <returns></returns>
        public static T Acodec<T>(this T ffplayArg, string decoderName) where T : FFplayArg
            => ffplayArg.SetOption("-acodec", decoderName);

        /// <summary>
        /// Force subtitle decoder.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="decoderName">Name of the decoder (ffplay -decoders)</param>
        /// <returns></returns>
        public static T Scodec<T>(this T ffplayArg, string decoderName) where T : FFplayArg
            => ffplayArg.SetOption("-scodec", decoderName);

        /// <summary>
        /// Force video decoder.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="decoderName">Name of the decoder (ffplay -decoders)</param>
        /// <returns></returns>
        public static T Vcodec<T>(this T ffplayArg, string decoderName) where T : FFplayArg
            => ffplayArg.SetOption("-vcodec", decoderName);

        /// <summary>
        /// Read and decode the streams to fill missing information with heuristics. Enabled by default.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="enable">false: -nofind_stream_info</param>
        /// <returns></returns>
        public static T FindStreamInfo<T>(this T ffplayArg, bool enable = true) where T : FFplayArg
            => ffplayArg.SetToggle("find_stream_info", enable);

        /// <summary>
        /// Number of filter threads per graph.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="threads">0: number of available CPUs</param>
        /// <returns></returns>
        public static T FilterThreads<T>(this T ffplayArg, int threads) where T : FFplayArg
            => ffplayArg.SetOptionRange("-filter_threads", threads, 0, int.MaxValue);

        /// <summary>
        /// Vulkan configuration using a list of key=value pairs separated by ':'.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public static T VulkanParams<T>(this T ffplayArg, string parameters) where T : FFplayArg
            => ffplayArg.SetOption("-vulkan_params", parameters);

        /// <summary>
        /// Use HW accelerated decoding. Enables the vulkan renderer.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="hwaccel">ex: auto, vulkan, d3d11va, cuda</param>
        /// <returns></returns>
        public static T Hwaccel<T>(this T ffplayArg, string hwaccel) where T : FFplayArg
            => ffplayArg.SetOption("-hwaccel", hwaccel);
    }
}
