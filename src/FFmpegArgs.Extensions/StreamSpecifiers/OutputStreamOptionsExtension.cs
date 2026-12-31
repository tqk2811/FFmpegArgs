namespace FFmpegArgs
{
    /// <summary>
    /// Options of one output stream<br></br>
    /// https://ffmpeg.org/ffmpeg.html#Main-options
    /// </summary>
    public static class OutputStreamOptionsExtension
    {
        /// <summary>
        /// -frames<br></br>
        /// Set the number of frames to write of the stream, ex: <c>-frames:v:0 1</c><br></br>
        /// The whole output ends when one of its streams has its number of frames.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="stream">The output stream</param>
        /// <param name="count">The number of frames</param>
        /// <returns></returns>
        /// <exception cref="InvalidRangeException"></exception>
        public static T Frames<T>(this T stream, long count) where T : OutputAVStream // (output,per-stream)
            => stream.SetOptionRange("-frames", count, 0, OutputOptionsExtension.MaxFrames);

        /// <summary>
        /// -tag<br></br>
        /// Force the tag (fourcc) of the stream, ex: <c>-tag:v:0 hvc1</c> for HEVC in mp4 on Apple devices
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="stream">The output stream</param>
        /// <param name="tag">Four characters such as <c>hvc1</c>, or a number such as <c>0x31637668</c>. ffmpeg ignores what follows the fourth character.</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static T Tag<T>(this T stream, string tag) where T : OutputAVStream // (output,per-stream)
            => stream.SetOption("-tag", tag);
    }
}
