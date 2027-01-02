/*
denoise_vaapi AVOptions:
   denoise         <int>        ..FV....... denoise level (from 0 to 64) (default 0)
*/
namespace FFmpegArgs.Filters.VAAPIVideoFilters
{
    /// <summary>
    /// ... denoise_vaapi     V->V       VAAPI VPP for de-noise<br></br>
    /// https://ffmpeg.org/ffmpeg-filters.html#denoise_005fvaapi
    /// </summary>
    public class DenoiseVaapiFilter : ImageToImageFilter
    {
        internal DenoiseVaapiFilter(ImageMap imageMap) : base("denoise_vaapi", imageMap)
        {
            AddMapOut();
        }
        /// <summary>
        /// The denoise level. (from 0 to 64) (default 0)
        /// </summary>
        public DenoiseVaapiFilter Denoise(int level)
            => this.SetOptionRange("denoise", level, 0, 64);
    }
    /// <summary>
    /// 
    /// </summary>
    public static class DenoiseVaapiFilterExtensions
    {
        /// <summary>
        /// VAAPI VPP for de-noise
        /// </summary>
        public static DenoiseVaapiFilter DenoiseVaapiFilter(this ImageMap imageMap)
            => new DenoiseVaapiFilter(imageMap);
    }
}
