namespace FFmpegArgs
{
    /// <summary>
    /// https://ffmpeg.org/ffmpeg-all.html#Codec-Options
    /// </summary>
    public static class CodecOptionsExtension
    {
        /// <summary>
        /// Select an encoder (when used before an output file) or a decoder (when used before an input file) for one or more streams. codec is the name of a decoder/encoder or a special value copy (output only) to indicate that the stream is not to be re-encoded.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <param name="codec"></param>
        /// <returns></returns>
        public static T Codec<T>(this T t, string codec) where T : BaseOption, ICodec // (input/output,per-stream)
           => t.SetOption("-c", codec);
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <param name="codec"></param>
        /// <returns></returns>
        /// <exception cref="InvalidException"></exception>
        public static T Codec<T>(this T t, Codecs codec) where T : BaseOption, ICodec // (input/output,per-stream)
        {
            CodecFlagAttribute codecFlag = codec.GetEnumAttribute<CodecFlagAttribute>();
            Type type = t.GetType();

            if (typeof(ICodecEncoder).IsAssignableFrom(type) && !codecFlag.CheckFlag('E'))
                throw new InvalidException($"Codec '{codec.GetEnumAttribute<NameAttribute>().Name}' is not support encoding{GetHint(codec)}");
            if (typeof(ICodecDecoder).IsAssignableFrom(type) && !codecFlag.CheckFlag('D'))
                throw new InvalidException($"Codec '{codec.GetEnumAttribute<NameAttribute>().Name}' is not support decoding{GetHint(codec)}");
            if (typeof(IAudio).IsAssignableFrom(type) && !codecFlag.CheckFlag('A'))
                throw new InvalidException($"Codec '{codec.GetEnumAttribute<NameAttribute>().Name}' is not support audio stream");
            if (typeof(IImage).IsAssignableFrom(type) && !codecFlag.CheckFlag('V'))
                throw new InvalidException($"Codec '{codec.GetEnumAttribute<NameAttribute>().Name}' is not support image stream");
            // not CheckFlag: the last letter of the flags is also an S, for lossless
            if (typeof(ISubtitle).IsAssignableFrom(type) && (codecFlag.Flag.Length < 3 || codecFlag.Flag[2] != 'S'))
                throw new InvalidException($"Codec '{codec.GetEnumAttribute<NameAttribute>().Name}' is not support subtitle stream");

            return t.SetOption("-c", codec.GetEnumAttribute<NameAttribute>().Name);
        }


        /// <summary>
        /// srt and ssa are listed by ffmpeg as codecs without encoder and decoder: those belong to another codec.
        /// </summary>
        static string GetHint(Codecs codec) => codec switch
        {
            Codecs.srt => $", use {nameof(Codecs)}.{nameof(Codecs.subrip)}",
            Codecs.ssa => $", use {nameof(Codecs)}.{nameof(Codecs.ass)}",
            _ => string.Empty,
        };

        #region audio,video

        internal static T B<T>(this T t, long bitrate) where T : OutputAVStream, ICodec, ICodecEncoder//encoding,audio,video
            => t.SetOptionRange("-b", bitrate, 0, long.MaxValue);
        internal static T Maxrate<T>(this T t, long maxrate) where T : OutputAVStream, ICodec, ICodecEncoder//encoding,audio,video
            => t.SetOptionRange("-maxrate", maxrate, 0, int.MaxValue);
        internal static T Minrate<T>(this T t, long minrate) where T : OutputAVStream, ICodec, ICodecEncoder//encoding,audio,video
            => t.SetOptionRange("-minrate", minrate, int.MinValue, int.MaxValue);
        internal static T Bufsize<T>(this T t, long bufsize) where T : OutputAVStream, ICodec, ICodecEncoder//encoding,audio,video
            => t.SetOptionRange("-bufsize", bufsize, int.MinValue, int.MaxValue);


        //flags flags (decoding/encoding,audio,video,subtitles)
        #endregion



        #region All Codec


        /// <summary>
        /// -delay<br></br>
        /// Encoder option of video, ffmpeg ignores it on other streams.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <param name="delay"></param>
        /// <returns></returns>
        public static T Delay<T>(this T t, int delay) where T : OutputAVStream, ICodec // (output,per-stream)
            => t.SetOptionRange("-delay", delay, int.MinValue, int.MaxValue);

        /// <summary>
        /// -threads<br></br>
        /// Set the number of threads of the encoder (output stream) or the decoder (input stream). 0 lets the codec choose. Codecs without multithreading, such as the subtitle ones, ignore it.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <param name="threads"></param>
        /// <returns></returns>
        /// <exception cref="InvalidRangeException"></exception>
        public static T Threads<T>(this T t, int threads) where T : BaseAVStream, ICodec // (input/output,per-stream)
            => t.SetOptionRange("-threads", threads, 0, int.MaxValue);

        //log_level_offset 

        //pkt_timebase 

        #endregion

    }
}
