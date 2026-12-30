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
                throw new InvalidException($"Codec '{codec.GetEnumAttribute<NameAttribute>().Name}' is not support encoding");
            if (typeof(ICodecDecoder).IsAssignableFrom(type) && !codecFlag.CheckFlag('D'))
                throw new InvalidException($"Codec '{codec.GetEnumAttribute<NameAttribute>().Name}' is not support decoding");
            if (typeof(IAudio).IsAssignableFrom(type) && !codecFlag.CheckFlag('A'))
                throw new InvalidException($"Codec '{codec.GetEnumAttribute<NameAttribute>().Name}' is not support audio stream");
            if (typeof(IImage).IsAssignableFrom(type) && !codecFlag.CheckFlag('V'))
                throw new InvalidException($"Codec '{codec.GetEnumAttribute<NameAttribute>().Name}' is not support image stream");

            return t.SetOption("-c", codec.GetEnumAttribute<NameAttribute>().Name);
        }


        #region audio,video

        internal static T B<T>(this T t, long bitrate) where T : OutputAVStream, ICodec, ICodecEncoder//encoding,audio,video
            => t.SetOptionRange("-b", bitrate, long.MinValue, long.MaxValue);
        internal static T Maxrate<T>(this T t, long maxrate) where T : OutputAVStream, ICodec, ICodecEncoder//encoding,audio,video
            => t.SetOptionRange("-maxrate", maxrate, long.MinValue, long.MaxValue);
        internal static T Minrate<T>(this T t, long minrate) where T : OutputAVStream, ICodec, ICodecEncoder//encoding,audio,video
            => t.SetOptionRange("-minrate", minrate, long.MinValue, long.MaxValue);
        internal static T Bufsize<T>(this T t, long bufsize) where T : OutputAVStream, ICodec, ICodecEncoder//encoding,audio,video
            => t.SetOptionRange("-bufsize", bufsize, long.MinValue, long.MaxValue);


        //flags flags (decoding/encoding,audio,video,subtitles)
        #endregion



        #region All Codec


        /// <summary>
        /// -delay<br></br>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <param name="delay"></param>
        /// <returns></returns>
        public static T Delay<T>(this T t, int delay) where T : OutputAVStream, ICodec // (output,per-stream)
            => t.SetOptionRange("-delay", delay, int.MinValue, int.MaxValue);

        //log_level_offset 

        //pkt_timebase 

        #endregion

    }
}
