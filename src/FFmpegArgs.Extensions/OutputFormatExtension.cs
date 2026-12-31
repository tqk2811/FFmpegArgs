using FFmpegArgs.Cores;

namespace FFmpegArgs
{
    /// <summary>
    /// The output format by name.<br></br>
    /// Not in <see cref="InputOutputOptionsExtension"/>: the methods of the input format there have the same signature,
    /// C# does not count the constraints (<see cref="IDemux"/>, <see cref="IMux"/>) as a part of it.
    /// </summary>
    public static class OutputFormatExtension
    {
        /// <summary>
        /// -f<br></br>
        /// Force the output format by name, for a format which <see cref="MuxingFileFormat"/> does not have, such as the devices of
        /// Linux and macOS: <c>alsa</c>, <c>pulse</c>, <c>v4l2</c>, <c>audiotoolbox</c>.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c> or <c>ffmpeg -devices</c></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static T F<T>(this T t, string format) where T : BaseOption, IMux
            => t.SetOption("-f", string.IsNullOrWhiteSpace(format) ? throw new ArgumentNullException(nameof(format)) : format);

        /// <summary>
        /// Alias of <see cref="F{T}(T, string)"/> (<c>-f</c>).
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c> or <c>ffmpeg -devices</c></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static T Format<T>(this T t, string format) where T : BaseOption, IMux
            => F(t, format);
    }
}
