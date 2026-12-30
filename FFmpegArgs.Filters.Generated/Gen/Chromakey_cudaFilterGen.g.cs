namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. chromakey_cuda    V-&gt;V       GPU accelerated chromakey filter
    /// </summary>
    public class Chromakey_cudaFilterGen : ImageToImageFilter
    {
        internal Chromakey_cudaFilterGen(ImageMap input) : base("chromakey_cuda", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set the chromakey key color (default &quot;black&quot;)
        /// </summary>
        public Chromakey_cudaFilterGen color(Color color) => this.SetOption("color", color.ToHexStringRGBA());
        /// <summary>
        ///  set the chromakey similarity value (from 0.01 to 1) (default 0.01)
        /// </summary>
        public Chromakey_cudaFilterGen similarity(float similarity) => this.SetOptionRange("similarity", similarity, 0.01f, 1);
        /// <summary>
        ///  set the chromakey key blend value (from 0 to 1) (default 0)
        /// </summary>
        public Chromakey_cudaFilterGen blend(float blend) => this.SetOptionRange("blend", blend, 0, 1);
        /// <summary>
        ///  color parameter is in yuv instead of rgb (default false)
        /// </summary>
        public Chromakey_cudaFilterGen yuv(bool yuv) => this.SetOption("yuv", yuv.ToFFmpegFlag());
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// GPU accelerated chromakey filter
        /// </summary>
        public static Chromakey_cudaFilterGen Chromakey_cudaFilterGen(this ImageMap input0) => new Chromakey_cudaFilterGen(input0);
    }
}