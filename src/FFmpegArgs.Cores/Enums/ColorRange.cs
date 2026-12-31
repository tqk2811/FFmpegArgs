namespace FFmpegArgs.Cores.Enums
{
    /// <summary>
    /// Color range of a video stream (<c>-color_range</c>)<br></br>
    /// https://ffmpeg.org/ffmpeg-codecs.html#Codec-Options
    /// </summary>
    public enum ColorRange
    {
        /// <summary>
        /// Unspecified
        /// </summary>
        [Name("unknown")] unknown,
        /// <summary>
        /// Limited range (16-235 at 8 bit)
        /// </summary>
        [Name("tv")] tv,
        /// <summary>
        /// Full range (0-255 at 8 bit)
        /// </summary>
        [Name("pc")] pc,
    }
}
