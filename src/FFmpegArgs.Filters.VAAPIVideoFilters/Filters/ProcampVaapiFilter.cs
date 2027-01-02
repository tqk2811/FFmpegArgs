/*
procamp_vaapi AVOptions:
   b                 <float>      ..FV....... Output video brightness (from -100 to 100) (default 0)
   brightness        <float>      ..FV....... Output video brightness (from -100 to 100) (default 0)
   s                 <float>      ..FV....... Output video saturation (from 0 to 10) (default 1)
   saturatio         <float>      ..FV....... Output video saturation (from 0 to 10) (default 1)
   c                 <float>      ..FV....... Output video contrast (from 0 to 10) (default 1)
   contrast          <float>      ..FV....... Output video contrast (from 0 to 10) (default 1)
   h                 <float>      ..FV....... Output video hue (from -180 to 180) (default 0)
   hue               <float>      ..FV....... Output video hue (from -180 to 180) (default 0)
*/
namespace FFmpegArgs.Filters.VAAPIVideoFilters
{
    /// <summary>
    /// ... procamp_vaapi     V->V       ProcAmp (color balance) adjustments for hue, saturation, brightness, contrast<br></br>
    /// https://ffmpeg.org/ffmpeg-filters.html#procamp_005fvaapi
    /// </summary>
    public class ProcampVaapiFilter : ImageToImageFilter
    {
        internal ProcampVaapiFilter(ImageMap imageMap) : base("procamp_vaapi", imageMap)
        {
            AddMapOut();
        }
        /// <summary>
        /// Output video brightness. (from -100 to 100) (default 0)
        /// </summary>
        public ProcampVaapiFilter Brightness(float brightness)
            => this.SetOptionRange("b", brightness, -100, 100);
        /// <summary>
        /// Output video saturation. (from 0 to 10) (default 1)
        /// </summary>
        public ProcampVaapiFilter Saturation(float saturation)
            => this.SetOptionRange("s", saturation, 0, 10);
        /// <summary>
        /// Output video contrast. (from 0 to 10) (default 1)
        /// </summary>
        public ProcampVaapiFilter Contrast(float contrast)
            => this.SetOptionRange("c", contrast, 0, 10);
        /// <summary>
        /// Output video hue. (from -180 to 180) (default 0)
        /// </summary>
        public ProcampVaapiFilter Hue(float hue)
            => this.SetOptionRange("h", hue, -180, 180);
    }
    /// <summary>
    /// 
    /// </summary>
    public static class ProcampVaapiFilterExtensions
    {
        /// <summary>
        /// Adjust brightness, saturation, contrast and hue with VAAPI.
        /// </summary>
        public static ProcampVaapiFilter ProcampVaapiFilter(this ImageMap imageMap)
            => new ProcampVaapiFilter(imageMap);
    }
}
