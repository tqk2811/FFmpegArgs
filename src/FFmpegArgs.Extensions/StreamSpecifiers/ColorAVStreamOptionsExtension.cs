namespace FFmpegArgs
{
    /// <summary>
    /// Color options of a video stream<br></br>
    /// https://ffmpeg.org/ffmpeg-codecs.html#Codec-Options
    /// </summary>
    public static class ColorAVStreamOptionsExtension
    {
        /// <summary>
        /// -color_primaries<br></br>
        /// On an input stream: the color primaries of a source that has none, the encoder of the output writes it.<br></br>
        /// On an output stream: only used with stream copy of a source that has none. An encoder ignores it and writes the color primaries of the frames: set it on the input stream or with the <c>setparams</c> filter instead.<br></br>
        /// The colors are not converted.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="stream">The input or output stream</param>
        /// <param name="primaries">The color primaries</param>
        /// <returns></returns>
        public static T ColorPrimaries<T>(this T stream, ColorPrimaries primaries) where T : BaseAVStream, IImage // (input/output,per-stream)
            => stream.SetOption("-color_primaries", primaries.GetEnumAttribute<NameAttribute>().Name);

        /// <summary>
        /// -color_trc<br></br>
        /// On an input stream: the transfer characteristics of a source that has none, the encoder of the output writes it.<br></br>
        /// On an output stream: only used with stream copy of a source that has none. An encoder ignores it and writes the transfer characteristics of the frames: set it on the input stream or with the <c>setparams</c> filter instead.<br></br>
        /// The colors are not converted.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="stream">The input or output stream</param>
        /// <param name="trc">The transfer characteristics</param>
        /// <returns></returns>
        public static T ColorTrc<T>(this T stream, ColorTrc trc) where T : BaseAVStream, IImage // (input/output,per-stream)
            => stream.SetOption("-color_trc", trc.GetEnumAttribute<NameAttribute>().Name);

        /// <summary>
        /// -colorspace<br></br>
        /// On an input stream: the color space of a source that has none. The colors are not converted.<br></br>
        /// On an output stream with an encoder: ffmpeg converts the picture to it, and fails if it cannot (smpte2085, ipt_c2, ycgco_re...). With stream copy: only used if the source has none.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="stream">The input or output stream</param>
        /// <param name="colorspace">The color space</param>
        /// <returns></returns>
        public static T Colorspace<T>(this T stream, Colorspace colorspace) where T : BaseAVStream, IImage // (input/output,per-stream)
            => stream.SetOption("-colorspace", colorspace.GetEnumAttribute<NameAttribute>().Name);

        /// <summary>
        /// -color_range<br></br>
        /// On an input stream: the color range of a source that has none. The colors are not converted.<br></br>
        /// On an output stream with an encoder: ffmpeg converts the picture to it. With stream copy: only used if the source has none.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="stream">The input or output stream</param>
        /// <param name="range">The color range</param>
        /// <returns></returns>
        public static T ColorRange<T>(this T stream, ColorRange range) where T : BaseAVStream, IImage // (input/output,per-stream)
            => stream.SetOption("-color_range", range.GetEnumAttribute<NameAttribute>().Name);
    }
}
