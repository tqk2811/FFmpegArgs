/*
sharpness_vaapi AVOptions:
   sharpness         <int>        ..FV....... sharpness level (from 0 to 64) (default 44)
*/
namespace FFmpegArgs.Filters.VAAPIVideoFilters
{
    /// <summary>
    /// ... sharpness_vaapi     V->V       VAAPI VPP for sharpness<br></br>
    /// https://ffmpeg.org/ffmpeg-filters.html#sharpness_005fvaapi
    /// </summary>
    public class SharpnessVaapiFilter : ImageToImageFilter
    {
        internal SharpnessVaapiFilter(ImageMap imageMap) : base("sharpness_vaapi", imageMap)
        {
            AddMapOut();
        }
        /// <summary>
        /// The sharpness level. (from 0 to 64) (default 44)
        /// </summary>
        public SharpnessVaapiFilter Sharpness(int level)
            => this.SetOptionRange("sharpness", level, 0, 64);
    }
    /// <summary>
    /// 
    /// </summary>
    public static class SharpnessVaapiFilterExtensions
    {
        /// <summary>
        /// VAAPI VPP for sharpness
        /// </summary>
        public static SharpnessVaapiFilter SharpnessVaapiFilter(this ImageMap imageMap)
            => new SharpnessVaapiFilter(imageMap);
    }
}
