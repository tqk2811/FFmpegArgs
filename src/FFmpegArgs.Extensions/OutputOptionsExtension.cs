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
        /// <param name="count">The number of frames of each stream. With 0 ffmpeg can fail when the output has other streams to encode.</param>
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
        /// <param name="tag">Four characters such as <c>tx3g</c> (mp4) or <c>text</c> (mov), or their number. ffmpeg ignores what follows the fourth character.</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static T Stag<T>(this T output, string tag) where T : BaseOutput, ISubtitle
            => output.SetOption("-stag", tag);

        /// <summary>
        /// -metadata<br></br>
        /// Set a metadata entry of the output file, such as title, artist or creation_time. May be called many times; the last value of a key wins.<br></br>
        /// It replaces the entry that ffmpeg copies from the input. Which keys are kept depends on the format of the output.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="output">The output</param>
        /// <param name="key">The name of the entry, without =</param>
        /// <param name="value">The value. An empty value deletes the entry.</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        public static T Metadata<T>(this T output, string key, string value) where T : BaseOutput
            => output.AddOption("-metadata", MetadataEntry.Create(key, value));

        /// <summary>
        /// -map_metadata<br></br>
        /// Copy the metadata of the file from an input. Without it ffmpeg copies the metadata of the first input.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="output">The output</param>
        /// <param name="inputIndex">The index of the input, in the order of the inputs of the command. -1 copies no metadata, also none of the streams and chapters.</param>
        /// <returns></returns>
        /// <exception cref="InvalidRangeException"></exception>
        public static T MapMetadata<T>(this T output, int inputIndex) where T : BaseOutput
            => output.SetOptionRange("-map_metadata", inputIndex, -1, int.MaxValue);

        /// <summary>
        /// -map_metadata<br></br>
        /// Copy metadata to the metadata of the file from any place of an input.<br></br>
        /// From a stream, ffmpeg then no longer copies the metadata of the streams of the output by itself.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="output">The output</param>
        /// <param name="source">The input and the place in it: <c>0:g</c> file, <c>0:s:a:0</c> first audio stream, <c>0:c:0</c> first chapter</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static T MapMetadata<T>(this T output, string source) where T : BaseOutput
            => output.SetOption("-map_metadata", source);

        /// <summary>
        /// -map_chapters<br></br>
        /// Copy the chapters of an input. Without it ffmpeg copies the chapters of the first input that has some.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="output">The output</param>
        /// <param name="inputIndex">The index of the input, in the order of the inputs of the command. -1 copies no chapters.</param>
        /// <returns></returns>
        /// <exception cref="InvalidRangeException"></exception>
        public static T MapChapters<T>(this T output, int inputIndex) where T : BaseOutput
            => output.SetOptionRange("-map_chapters", inputIndex, -1, int.MaxValue);

        /// <summary>
        /// The largest number that ffmpeg reads: it compares as double, and rejects what rounds up to 2^63
        /// </summary>
        internal const long MaxFrames = long.MaxValue - 512;
    }
}
