/*
hstack_vaapi AVOptions:
   inputs            <int>        ..FV....... Set number of inputs (from 2 to 65535) (default 2)
   shortest          <boolean>    ..FV....... Force termination when the shortest input terminates (default false)
   height            <int>        ..FV....... Set output height (0 to use the height of input 0) (from 0 to 65535) (default 0)
*/
namespace FFmpegArgs.Filters.VAAPIVideoFilters
{
    /// <summary>
    /// ... hstack_vaapi      N->V       "VA-API" hstack<br></br>
    /// https://ffmpeg.org/ffmpeg-filters.html#hstack_005fvaapi
    /// </summary>
    public class HstackVaapiFilter : ImageToImageFilter
    {
        internal HstackVaapiFilter(ImageMap[] imageMaps) : base("hstack_vaapi", imageMaps)
        {
            if (imageMaps.Length < 2)
                throw new ArgumentException("hstack_vaapi: The number of input images must be at least 2");
            AddMapOut();
            this.SetOption("inputs", imageMaps.Length);
        }
        /// <summary>
        /// Terminate when the shortest input terminates. (default false)
        /// </summary>
        public HstackVaapiFilter Shortest(bool shortest)
            => this.SetOption("shortest", shortest.ToFFmpegFlag());
        /// <summary>
        /// Output height, 0 to use the height of the first input. (from 0 to 65535) (default 0)
        /// </summary>
        public HstackVaapiFilter Height(int height)
            => this.SetOptionRange("height", height, 0, 65535);
    }
    /// <summary>
    /// 
    /// </summary>
    public static class HstackVaapiFilterExtensions
    {
        /// <summary>
        /// Stack input videos horizontally with VAAPI.
        /// </summary>
        public static HstackVaapiFilter HstackVaapiFilter(this ImageMap imageMap, params ImageMap[] imageMaps)
            => new HstackVaapiFilter(new ImageMap[] { imageMap }.Concat(imageMaps).ToArray());
        /// <summary>
        /// Stack input videos horizontally with VAAPI.
        /// </summary>
        public static HstackVaapiFilter HstackVaapiFilter(this ImageMap[] imageMaps)
            => new HstackVaapiFilter(imageMaps);
        /// <summary>
        /// Stack input videos horizontally with VAAPI.
        /// </summary>
        public static HstackVaapiFilter HstackVaapiFilter(this IEnumerable<ImageMap> imageMaps)
            => new HstackVaapiFilter(imageMaps.ToArray());
    }
}
