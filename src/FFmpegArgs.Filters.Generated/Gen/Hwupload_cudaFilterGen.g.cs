namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. hwupload_cuda     V-&gt;V       Upload a system memory frame to a CUDA device.
    /// </summary>
    public class Hwupload_cudaFilterGen : ImageToImageFilter
    {
        internal Hwupload_cudaFilterGen(ImageMap input) : base("hwupload_cuda", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  Number of the device to use (from 0 to INT_MAX) (default 0)
        /// </summary>
        public Hwupload_cudaFilterGen device(int device) => this.SetOptionRange("device", device, 0, INT_MAX);
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Upload a system memory frame to a CUDA device.
        /// </summary>
        public static Hwupload_cudaFilterGen Hwupload_cudaFilterGen(this ImageMap input0) => new Hwupload_cudaFilterGen(input0);
    }
}