namespace FFmpegArgs
{
    /// <summary>
    /// Options of an output file, and of all its streams of a type<br></br>
    /// https://ffmpeg.org/ffmpeg.html#Main-options
    /// </summary>
    public static class OutputOptionsExtension
    {
        /// <summary>
        /// -frames<br></br>
        /// Set the number of frames to write of the streams of a type, ex: <c>-frames:v 1</c>. Replaces <c>-vframes</c>, <c>-aframes</c> and <c>-dframes</c>.<br></br>
        /// The whole output ends when one of its streams has its number of frames.<br></br>
        /// A frame of audio has many samples, how many depends on the encoder.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="output">The output</param>
        /// <param name="type">The type of the streams</param>
        /// <param name="count">The number of frames of each stream</param>
        /// <returns></returns>
        /// <exception cref="InvalidRangeException"></exception>
        public static T Frames<T>(this T output, StreamType type, long count) where T : BaseOutput
            => output.SetOptionRange($"-frames:{type.GetEnumAttribute<NameAttribute>().Name}", count, 0, MaxFrames);

        /// <summary>
        /// -vtag<br></br>
        /// Force the tag (fourcc) of all video streams of the output. Use <see cref="OutputStreamOptionsExtension.Tag{T}(T, string)"/> for one stream.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="output">The output</param>
        /// <param name="tag">Four characters such as <c>hvc1</c>, or a number such as <c>0x31637668</c>. ffmpeg ignores what follows the fourth character.</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static T Vtag<T>(this T output, string tag) where T : BaseOutput, IImage
            => output.SetOption("-vtag", tag);

        /// <summary>
        /// -stag<br></br>
        /// Force the tag (fourcc) of all subtitle streams of the output. Use <see cref="OutputStreamOptionsExtension.Tag{T}(T, string)"/> for one stream.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="output">The output</param>
        /// <param name="tag">Four characters such as <c>text</c>, or a number such as <c>0x31637668</c>. ffmpeg ignores what follows the fourth character.</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static T Stag<T>(this T output, string tag) where T : BaseOutput, ISubtitle
            => output.SetOption("-stag", tag);

        /// <summary>
        /// The largest number that ffmpeg reads: it compares as double, and rejects what rounds up to 2^63
        /// </summary>
        internal const long MaxFrames = long.MaxValue - 512;
    }
}
