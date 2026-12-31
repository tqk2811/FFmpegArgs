namespace FFmpegArgs
{
    /// <summary>
    /// https://ffmpeg.org/ffmpeg.html#Audio-Options<br>
    /// </br>https://ffmpeg.org/ffmpeg.html#Advanced-Audio-options
    /// </summary>
    public static class AudioAVStreamOptionsExtension
    {
        #region Audio Options
        /// <summary>
        /// Set the number of audio frames to output. This is an obsolete alias for -frames:a: use <see cref="OutputOptionsExtension.Frames{T}(T, StreamType, long)"/> instead.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <param name="aframes"></param>
        /// <returns></returns>
        [Obsolete("-aframes is an obsolete alias for -frames:a, use Frames(StreamType.Audio, count) instead.")]
        public static T Aframes<T>(this T t, int aframes) where T : BaseOutput, IAudio // (output)
            => t.SetOptionRange("-aframes", aframes, 0, int.MaxValue);


        /// <summary>
        /// Set the audio quality (codec-specific, VBR). This is an alias for -q:a.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <param name="aq"></param>
        /// <returns></returns>
        public static T Aq<T>(this T t, string aq) where T : BaseOutput, IAudio // (output)
            => t.SetOption("-aq", aq);


        /// <summary>
        /// As an input option, blocks all audio streams of a file from being filtered or being automatically selected or mapped for any output. See -discard option to disable streams individually.<br>
        /// </br>As an output option, disables audio recording i.e.automatic selection or mapping of any audio stream.For full manual control see the -map option.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <returns></returns>
        public static T An<T>(this T t) where T : BaseInputOutput, IAudio // (input/output)
            => t.SetFlag("-an");

        /// <summary>
        /// Set the audio codec. This is an alias for -codec:a.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <param name="codec"></param>
        /// <returns></returns>
        public static T Acodec<T>(this T t, string codec) where T : BaseInputOutput, IAudio // (input/output)
            => t.SetOption("-acodec", codec);

        /// <summary>
        /// Set the audio sample format. Use -sample_fmts to get a list of supported sample formats.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <param name="sample_fmt"></param>
        /// <returns></returns>
        public static T SampleFmt<T>(this T t, AVSampleFormat sample_fmt) where T : AudioOutputAVStream // (output,per-stream)
            => t.SetOption("-sample_fmt", sample_fmt.GetEnumAttribute<NameAttribute>().Name);

        // -af filtergraph (output)
        #endregion


        #region Advance Audio Options
        /// <summary>
        /// -atag<br></br>
        /// Force the tag (fourcc) of all audio streams of the output, same as -tag:a. Use <see cref="OutputStreamOptionsExtension.Tag{T}(T, string)"/> for one stream.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <param name="atag"></param>
        /// <returns></returns>
        public static T Atag<T>(this T t, string atag) where T : BaseOutput, IAudio // (output)
            => t.SetOption("-atag", atag);

        // -absf bitstream_filter

        /// <summary>
        /// If some input channel layout is not known, try to guess only if it corresponds to at most the specified number of channels.For example, 2 tells to ffmpeg to recognize 1 channel as mono and 2 channels as stereo but not 6 channels as 5.1. The default is to always try to guess. Use 0 to disable all guessing.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <param name="channels"></param>
        /// <returns></returns>
        public static T GuessLayoutMax<T>(this T t, int channels) where T : AudioInputAVStream // (input,per-stream)
            => t.SetOption("-guess_layout_max", channels);

        /// <summary>
        /// -q<br></br>
        /// Encode the stream with a fixed quality (VBR), ex: <c>-q:a:0 2</c>. Same as <c>-qscale</c>. 0 (best) to 9 for libmp3lame, but 10 is the best for libvorbis.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <param name="quality">The quality, 0 or more. The best value depends on the encoder.</param>
        /// <returns></returns>
        /// <exception cref="InvalidRangeException"></exception>
        public static T Qscale<T>(this T t, double quality) where T : AudioOutputAVStream // (output,per-stream)
            => t.SetOptionRange("-q", quality, 0, OutputStreamOptionsExtension.MaxQscale);
        #endregion
    }
}
