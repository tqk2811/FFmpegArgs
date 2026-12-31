namespace FFmpegArgs.Cores.Enums
{
    /// <summary>
    /// Color primaries of a video stream (<c>-color_primaries</c>)<br></br>
    /// https://ffmpeg.org/ffmpeg-codecs.html#Codec-Options
    /// </summary>
    public enum ColorPrimaries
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
        /// BT.470 M
        /// </summary>
        [Name("bt470m")] bt470m,
        /// <summary>
        /// BT.470 BG
        /// </summary>
        [Name("bt470bg")] bt470bg,
        /// <summary>
        /// SMPTE 170 M
        /// </summary>
        [Name("smpte170m")] smpte170m,
        /// <summary>
        /// SMPTE 240 M
        /// </summary>
        [Name("smpte240m")] smpte240m,
        /// <summary>
        /// Film
        /// </summary>
        [Name("film")] film,
        /// <summary>
        /// BT.2020
        /// </summary>
        [Name("bt2020")] bt2020,
        /// <summary>
        /// SMPTE 428-1
        /// </summary>
        [Name("smpte428")] smpte428,
        /// <summary>
        /// SMPTE 431-2 (DCI P3)
        /// </summary>
        [Name("smpte431")] smpte431,
        /// <summary>
        /// SMPTE 432-1 (Display P3)
        /// </summary>
        [Name("smpte432")] smpte432,
        /// <summary>
        /// EBU 3213-E (JEDEC P22)
        /// </summary>
        [Name("ebu3213")] ebu3213,
    }
}
