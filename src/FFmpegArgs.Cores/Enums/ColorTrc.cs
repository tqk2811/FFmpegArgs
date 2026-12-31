namespace FFmpegArgs.Cores.Enums
{
    /// <summary>
    /// Color transfer characteristics of a video stream (<c>-color_trc</c>)<br></br>
    /// https://ffmpeg.org/ffmpeg-codecs.html#Codec-Options
    /// </summary>
    public enum ColorTrc
    {
        /// <summary>
        /// BT.709
        /// </summary>
        [Name("bt709")] bt709,
        /// <summary>
        /// Unspecified
        /// </summary>
        [Name("unknown")] unknown,
        /// <summary>
        /// Gamma 2.2 (BT.470 M)
        /// </summary>
        [Name("gamma22")] gamma22,
        /// <summary>
        /// Gamma 2.8 (BT.470 BG)
        /// </summary>
        [Name("gamma28")] gamma28,
        /// <summary>
        /// SMPTE 170 M
        /// </summary>
        [Name("smpte170m")] smpte170m,
        /// <summary>
        /// SMPTE 240 M
        /// </summary>
        [Name("smpte240m")] smpte240m,
        /// <summary>
        /// Linear
        /// </summary>
        [Name("linear")] linear,
        /// <summary>
        /// Logarithmic, range 100:1
        /// </summary>
        [Name("log100")] log100,
        /// <summary>
        /// Logarithmic, range 100 * sqrt(10):1
        /// </summary>
        [Name("log316")] log316,
        /// <summary>
        /// IEC 61966-2-4 (xvYCC)
        /// </summary>
        [Name("iec61966-2-4")] iec61966_2_4,
        /// <summary>
        /// BT.1361 extended
        /// </summary>
        [Name("bt1361e")] bt1361e,
        /// <summary>
        /// IEC 61966-2-1 (sRGB)
        /// </summary>
        [Name("iec61966-2-1")] iec61966_2_1,
        /// <summary>
        /// BT.2020, 10 bit
        /// </summary>
        [Name("bt2020-10")] bt2020_10,
        /// <summary>
        /// BT.2020, 12 bit
        /// </summary>
        [Name("bt2020-12")] bt2020_12,
        /// <summary>
        /// SMPTE 2084 (PQ, HDR10)
        /// </summary>
        [Name("smpte2084")] smpte2084,
        /// <summary>
        /// SMPTE 428-1
        /// </summary>
        [Name("smpte428")] smpte428,
        /// <summary>
        /// ARIB STD-B67 (HLG)
        /// </summary>
        [Name("arib-std-b67")] arib_std_b67,
    }
}
