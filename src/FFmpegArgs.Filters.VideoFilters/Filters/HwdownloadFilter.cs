/*
hwdownload has no options
*/
namespace FFmpegArgs.Filters.VideoFilters
{
    /// <summary>
    /// ... hwdownload        V->V       Download a hardware frame to a normal frame<br></br>
    /// https://ffmpeg.org/ffmpeg-filters.html#hwdownload
    /// </summary>
    public class HwdownloadFilter : ImageToImageFilter
    {
        internal HwdownloadFilter(ImageMap imageMap) : base("hwdownload", imageMap)
        {
            AddMapOut();
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public static class HwdownloadFilterExtension
    {
        /// <summary>
        /// Download a hardware frame to a normal frame. ffmpeg usually needs a format filter after it.
        /// </summary>
        public static HwdownloadFilter HwdownloadFilter(this ImageMap imageMap)
            => new HwdownloadFilter(imageMap);

        /// <summary>
        /// Download a hardware frame to a normal frame of this pixel format (<c>hwdownload</c> then <c>format</c>).
        /// </summary>
        /// <param name="imageMap">Hardware frames</param>
        /// <param name="pixFmt">The software format of the hardware frames, usually <see cref="PixFmt.nv12"/></param>
        /// <returns>The format filter</returns>
        public static FormatFilter HwdownloadFilter(this ImageMap imageMap, PixFmt pixFmt)
            => new HwdownloadFilter(imageMap).MapOut.FormatFilter(pixFmt);
    }
}
