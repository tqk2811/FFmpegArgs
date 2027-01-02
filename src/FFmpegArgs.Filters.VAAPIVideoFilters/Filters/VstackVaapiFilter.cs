/*
vstack_vaapi AVOptions:
   inputs            <int>        ..FV....... Set number of inputs (from 2 to 65535) (default 2)
   shortest          <boolean>    ..FV....... Force termination when the shortest input terminates (default false)
   width            <int>        ..FV....... Set output width (0 to use the width of input 0) (from 0 to 65535) (default 0)
*/
namespace FFmpegArgs.Filters.VAAPIVideoFilters
{
    /// <summary>
    /// ... vstack_vaapi      N->V       "VA-API" vstack<br></br>
    /// https://ffmpeg.org/ffmpeg-filters.html#vstack_005fvaapi
    /// </summary>
    public class VstackVaapiFilter : ImageToImageFilter
    {
        internal VstackVaapiFilter(ImageMap[] imageMaps) : base("vstack_vaapi", imageMaps)
        {
            if (imageMaps.Length < 2)
                throw new ArgumentException("vstack_vaapi: The number of input images must be at least 2");
            AddMapOut();
            this.SetOption("inputs", imageMaps.Length);
        }
        /// <summary>
        /// Terminate when the shortest input terminates. (default false)
        /// </summary>
        public VstackVaapiFilter Shortest(bool shortest)
            => this.SetOption("shortest", shortest.ToFFmpegFlag());
        /// <summary>
        /// Output width, 0 to use the width of the first input. (from 0 to 65535) (default 0)
        /// </summary>
        public VstackVaapiFilter Width(int width)
            => this.SetOptionRange("width", width, 0, 65535);
    }
    /// <summary>
    /// 
    /// </summary>
    public static class VstackVaapiFilterExtensions
    {
        /// <summary>
        /// Stack input videos vertically with VAAPI.
        /// </summary>
        public static VstackVaapiFilter VstackVaapiFilter(this ImageMap imageMap, params ImageMap[] imageMaps)
            => new VstackVaapiFilter(new ImageMap[] { imageMap }.Concat(imageMaps).ToArray());
        /// <summary>
        /// Stack input videos vertically with VAAPI.
        /// </summary>
        public static VstackVaapiFilter VstackVaapiFilter(this ImageMap[] imageMaps)
            => new VstackVaapiFilter(imageMaps);
        /// <summary>
        /// Stack input videos vertically with VAAPI.
        /// </summary>
        public static VstackVaapiFilter VstackVaapiFilter(this IEnumerable<ImageMap> imageMaps)
            => new VstackVaapiFilter(imageMaps.ToArray());
    }
}
