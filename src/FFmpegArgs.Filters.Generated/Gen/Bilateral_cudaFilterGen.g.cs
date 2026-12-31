namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. bilateral_cuda    V-&gt;V       GPU accelerated bilateral filter
    /// </summary>
    public class Bilateral_cudaFilterGen : ImageToImageFilter
    {
        internal Bilateral_cudaFilterGen(ImageMap input) : base("bilateral_cuda", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set spatial sigma (from 0.1 to 512) (default 0.1)
        /// </summary>
        public Bilateral_cudaFilterGen sigmaS(float sigmaS) => this.SetOptionRange("sigmaS", sigmaS, 0.1f, 512);
        /// <summary>
        ///  set range sigma (from 0.1 to 512) (default 0.1)
        /// </summary>
        public Bilateral_cudaFilterGen sigmaR(float sigmaR) => this.SetOptionRange("sigmaR", sigmaR, 0.1f, 512);
        /// <summary>
        ///  set neighbours window_size (from 1 to 255) (default 1)
        /// </summary>
        public Bilateral_cudaFilterGen window_size(int window_size) => this.SetOptionRange("window_size", window_size, 1, 255);
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// GPU accelerated bilateral filter
        /// </summary>
        public static Bilateral_cudaFilterGen Bilateral_cudaFilterGen(this ImageMap input0) => new Bilateral_cudaFilterGen(input0);
    }
}