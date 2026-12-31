namespace FFplayArgs
{
    /// <summary>
    /// "Main options" of ffplay -h (https://ffmpeg.org/ffplay.html#Main-options)
    /// </summary>
    public static class FFplayMainOptionsExtension
    {
        /// <summary>
        /// Set logging level (-v).
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="logLevel"></param>
        /// <returns></returns>
        public static T LogLevel<T>(this T ffplayArg, LogLevel logLevel) where T : FFplayArg
            => ffplayArg.SetOption("-v", logLevel.ToFFmpegLogLevel());

        /// <summary>
        /// Force displayed width.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="width">From 1 to INT_MAX</param>
        /// <returns></returns>
        public static T X<T>(this T ffplayArg, int width) where T : FFplayArg
            => ffplayArg.SetOptionRange("-x", width, 1, int.MaxValue);

        /// <summary>
        /// Force displayed height.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="height">From 1 to INT_MAX</param>
        /// <returns></returns>
        public static T Y<T>(this T ffplayArg, int height) where T : FFplayArg
            => ffplayArg.SetOptionRange("-y", height, 1, int.MaxValue);

        /// <summary>
        /// Start in fullscreen mode.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <returns></returns>
        public static T Fs<T>(this T ffplayArg) where T : FFplayArg
            => ffplayArg.SetFlag("-fs");

        /// <summary>
        /// Disable audio.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <returns></returns>
        public static T An<T>(this T ffplayArg) where T : FFplayArg
            => ffplayArg.SetFlag("-an");

        /// <summary>
        /// Disable video.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <returns></returns>
        public static T Vn<T>(this T ffplayArg) where T : FFplayArg
            => ffplayArg.SetFlag("-vn");

        /// <summary>
        /// Disable subtitles.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <returns></returns>
        public static T Sn<T>(this T ffplayArg) where T : FFplayArg
            => ffplayArg.SetFlag("-sn");

        /// <summary>
        /// Seek to a given position. Most formats are not exactly seekable, ffplay seeks to the nearest seek point.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="position">Zero or greater</param>
        /// <returns></returns>
        public static T Ss<T>(this T ffplayArg, TimeSpan position) where T : FFplayArg
            => ffplayArg.SetOption("-ss", position.ToSecondsArg(nameof(position)));

        /// <summary>
        /// Play only this duration of audio/video.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="duration">Zero or greater</param>
        /// <returns></returns>
        public static T T<T>(this T ffplayArg, TimeSpan duration) where T : FFplayArg
            => ffplayArg.SetOption("-t", duration.ToSecondsArg(nameof(duration)));

        /// <summary>
        /// Seek by bytes.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="mode"></param>
        /// <returns></returns>
        public static T Bytes<T>(this T ffplayArg, OnOffAuto mode) where T : FFplayArg
            => ffplayArg.SetOption("-bytes", mode.GetEnumAttribute<NameAttribute>().Name);

        /// <summary>
        /// Set the seek interval of the left/right keys. Default is 10 seconds.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="interval">Zero or greater</param>
        /// <returns></returns>
        public static T SeekInterval<T>(this T ffplayArg, TimeSpan interval) where T : FFplayArg
            => ffplayArg.SetOption("-seek_interval", interval.ToSecondsArg(nameof(interval)));

        /// <summary>
        /// Disable graphical display.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <returns></returns>
        public static T Nodisp<T>(this T ffplayArg) where T : FFplayArg
            => ffplayArg.SetFlag("-nodisp");

        /// <summary>
        /// Borderless window.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <returns></returns>
        public static T Noborder<T>(this T ffplayArg) where T : FFplayArg
            => ffplayArg.SetFlag("-noborder");

        /// <summary>
        /// Window always on top.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <returns></returns>
        public static T AlwaysOnTop<T>(this T ffplayArg) where T : FFplayArg
            => ffplayArg.SetFlag("-alwaysontop");

        /// <summary>
        /// Set the startup volume. Default is 100.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="volume">From 0 (silence) to 100 (no volume reduction)</param>
        /// <returns></returns>
        public static T Volume<T>(this T ffplayArg, int volume) where T : FFplayArg
            => ffplayArg.SetOptionRange("-volume", volume, 0, 100);

        /// <summary>
        /// Force the input format. An input which has its own format (ex: lavfi input) wins over this option.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        public static T F<T>(this T ffplayArg, DemuxingFileFormat format) where T : FFplayArg
            => ffplayArg.SetOption("-f", format.GetEnumAttribute<NameAttribute>().Name);

        /// <summary>
        /// Force the input format by name, for a format which <see cref="DemuxingFileFormat"/> does not have, such as <c>v4l2</c> or <c>alsa</c>.
        /// An input which has its own format (ex: lavfi input) wins over this option.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="format">Name of the demuxer as in <c>ffplay -demuxers</c> or <c>ffplay -devices</c></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static T F<T>(this T ffplayArg, string format) where T : FFplayArg
            => ffplayArg.SetOption("-f", string.IsNullOrWhiteSpace(format) ? throw new ArgumentNullException(nameof(format)) : format);

        /// <summary>
        /// Set window title. Default is the input filename.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="title"></param>
        /// <returns></returns>
        public static T WindowTitle<T>(this T ffplayArg, string title) where T : FFplayArg
            => ffplayArg.SetOption("-window_title", title);

        /// <summary>
        /// Set the audio filters from a raw filtergraph. Not allowed together with audio filters in <see cref="FFplayArg.FilterGraph"/>.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="filterGraph"></param>
        /// <returns></returns>
        public static T Af<T>(this T ffplayArg, string filterGraph) where T : FFplayArg
            => ffplayArg.SetOption("-af", filterGraph);

        /// <summary>
        /// Set the show mode. Default is <see cref="Enums.ShowMode.Video"/>, or <see cref="Enums.ShowMode.Rdft"/> when there is no video to show.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="mode"></param>
        /// <returns></returns>
        public static T ShowMode<T>(this T ffplayArg, ShowMode mode) where T : FFplayArg
            => ffplayArg.SetOption("-showmode", mode.GetEnumAttribute<NameAttribute>().Name);

        /// <summary>
        /// Force a decoder for the streams of a media type.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="mediaType"></param>
        /// <param name="decoderName">Name of the decoder (ffplay -decoders)</param>
        /// <returns></returns>
        public static T Codec<T>(this T ffplayArg, CodecMediaType mediaType, string decoderName) where T : FFplayArg
            => ffplayArg.SetOption($"-codec:{mediaType.GetEnumAttribute<NameAttribute>().Name}", decoderName);

        /// <summary>
        /// Automatically rotate the video according to file metadata. Enabled by default.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <param name="enable">false: -noautorotate</param>
        /// <returns></returns>
        public static T Autorotate<T>(this T ffplayArg, bool enable = true) where T : FFplayArg
            => ffplayArg.SetToggle("autorotate", enable);

        /// <summary>
        /// Use the vulkan renderer rather than the SDL builtin renderer.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffplayArg"></param>
        /// <returns></returns>
        public static T EnableVulkan<T>(this T ffplayArg) where T : FFplayArg
            => ffplayArg.SetFlag("-enable_vulkan");
    }
}
