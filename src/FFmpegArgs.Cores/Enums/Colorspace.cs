namespace FFmpegArgs.Cores.Enums
{
    /// <summary>
    /// Color space (YUV matrix) of a video stream (<c>-colorspace</c>)<br></br>
    /// https://ffmpeg.org/ffmpeg-codecs.html#Codec-Options
    /// </summary>
    public enum Colorspace
    {
        /// <summary>
        /// RGB, no matrix
        /// </summary>
        [Name("rgb")] rgb,
        /// <summary>
        /// BT.709
        /// </summary>
        [Name("bt709")] bt709,
        /// <summary>
        /// Unspecified
        /// </summary>
        [Name("unknown")] unknown,
        /// <summary>
        /// FCC
        /// </summary>
        [Name("fcc")] fcc,
        /// <summary>
        /// BT.470 BG (BT.601, 625 lines)
        /// </summary>
        [Name("bt470bg")] bt470bg,
        /// <summary>
        /// SMPTE 170 M (BT.601, 525 lines)
        /// </summary>
        [Name("smpte170m")] smpte170m,
        /// <summary>
        /// SMPTE 240 M
        /// </summary>
        [Name("smpte240m")] smpte240m,
        /// <summary>
        /// YCgCo
        /// </summary>
        [Name("ycgco")] ycgco,
        /// <summary>
        /// BT.2020, non constant luminance
        /// </summary>
        [Name("bt2020nc")] bt2020nc,
        /// <summary>
        /// BT.2020, constant luminance
        /// </summary>
        [Name("bt2020c")] bt2020c,
        /// <summary>
        /// SMPTE 2085
        /// </summary>
        [Name("smpte2085")] smpte2085,
        /// <summary>
        /// Derived from the primaries, non constant luminance
        /// </summary>
        [Name("chroma-derived-nc")] chroma_derived_nc,
        /// <summary>
        /// Derived from the primaries, constant luminance
        /// </summary>
        [Name("chroma-derived-c")] chroma_derived_c,
        /// <summary>
        /// ICtCp
        /// </summary>
        [Name("ictcp")] ictcp,
        /// <summary>
        /// IPT-C2
        /// </summary>
        [Name("ipt-c2")] ipt_c2,
        /// <summary>
        /// YCgCo-R, even addition of bits
        /// </summary>
        [Name("ycgco-re")] ycgco_re,
        /// <summary>
        /// YCgCo-R, odd addition of bits
        /// </summary>
        [Name("ycgco-ro")] ycgco_ro,
    }
}
