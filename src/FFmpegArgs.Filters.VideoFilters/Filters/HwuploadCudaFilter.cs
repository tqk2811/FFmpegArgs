/*
cudaupload AVOptions:
   device            <int>        ..FV....... Number of the device to use (from 0 to INT_MAX) (default 0)
*/
namespace FFmpegArgs.Filters.VideoFilters
{
    /// <summary>
    /// ... hwupload_cuda     V->V       Upload a system memory frame to a CUDA device.<br></br>
    /// https://ffmpeg.org/ffmpeg-filters.html#hwupload_005fcuda
    /// </summary>
    public class HwuploadCudaFilter : ImageToImageFilter
    {
        internal HwuploadCudaFilter(ImageMap imageMap) : base("hwupload_cuda", imageMap)
        {
            AddMapOut();
        }
        /// <summary>
        /// Number of the CUDA device to use. (from 0 to INT_MAX) (default 0)
        /// </summary>
        public HwuploadCudaFilter Device(int device)
            => this.SetOptionRange("device", device, 0, INT_MAX);
    }
    /// <summary>
    /// 
    /// </summary>
    public static class HwuploadCudaFilterExtension
    {
        /// <summary>
        /// Upload a system memory frame to a CUDA device. It creates the device itself.
        /// </summary>
        public static HwuploadCudaFilter HwuploadCudaFilter(this ImageMap imageMap)
            => new HwuploadCudaFilter(imageMap);
    }
}
