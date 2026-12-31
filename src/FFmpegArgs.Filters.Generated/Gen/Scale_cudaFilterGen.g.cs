namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. scale_cuda        V-&gt;V       GPU accelerated video resizer
    /// </summary>
    public class Scale_cudaFilterGen : ImageToImageFilter
    {
        internal Scale_cudaFilterGen(ImageMap input) : base("scale_cuda", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  Output video width (default &quot;iw&quot;)
        /// </summary>
        public Scale_cudaFilterGen w(String w) => this.SetOption("w", w.ToString());
        /// <summary>
        ///  Output video height (default &quot;ih&quot;)
        /// </summary>
        public Scale_cudaFilterGen h(String h) => this.SetOption("h", h.ToString());
        /// <summary>
        ///  Interpolation algorithm used for resizing (from 0 to 4) (default 0)
        /// </summary>
        public Scale_cudaFilterGen interp_algo(Scale_cudaFilterGenInterp_algo interp_algo) => this.SetOption("interp_algo", interp_algo.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  Interpolation algorithm used for resizing (from 0 to 4) (default 0)
        /// </summary>
        public Scale_cudaFilterGen interp_algo(int interp_algo) => this.SetOptionRange("interp_algo", interp_algo, 0, 4);
        /// <summary>
        ///  Output video pixel format (default none)
        /// </summary>
        public Scale_cudaFilterGen format(PixFmt format) => this.SetOption("format", format.ToFFmpegName());
        /// <summary>
        ///  Do not process frames at all if parameters match (default true)
        /// </summary>
        public Scale_cudaFilterGen passthrough(bool passthrough) => this.SetOption("passthrough", passthrough.ToFFmpegFlag());
        /// <summary>
        ///  Use generic filters instead of fixed function kernels (from -1 to 1) (default auto)
        /// </summary>
        public Scale_cudaFilterGen use_filters(Scale_cudaFilterGenUse_filters use_filters) => this.SetOption("use_filters", use_filters.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  Use generic filters instead of fixed function kernels (from -1 to 1) (default auto)
        /// </summary>
        public Scale_cudaFilterGen use_filters(int use_filters) => this.SetOptionRange("use_filters", use_filters, -1, 1);
        /// <summary>
        ///  Algorithm-Specific parameter (from -FLT_MAX to FLT_MAX) (default 999999)
        /// </summary>
        public Scale_cudaFilterGen param(float param) => this.SetOptionRange("param", param, -FLT_MAX, FLT_MAX);
        /// <summary>
        ///  decrease or increase w/h if necessary to keep the original AR (from 0 to 2) (default disable)
        /// </summary>
        public Scale_cudaFilterGen force_original_aspect_ratio(Scale_cudaFilterGenForce_original_aspect_ratio force_original_aspect_ratio) => this.SetOption("force_original_aspect_ratio", force_original_aspect_ratio.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  decrease or increase w/h if necessary to keep the original AR (from 0 to 2) (default disable)
        /// </summary>
        public Scale_cudaFilterGen force_original_aspect_ratio(int force_original_aspect_ratio) => this.SetOptionRange("force_original_aspect_ratio", force_original_aspect_ratio, 0, 2);
        /// <summary>
        ///  enforce that the output resolution is divisible by a defined integer when force_original_aspect_ratio is used (from 1 to 256) (default 1)
        /// </summary>
        public Scale_cudaFilterGen force_divisible_by(int force_divisible_by) => this.SetOptionRange("force_divisible_by", force_divisible_by, 1, 256);
        /// <summary>
        ///  reset SAR to 1 and scale to square pixels if scaling proportionally (default false)
        /// </summary>
        public Scale_cudaFilterGen reset_sar(bool reset_sar) => this.SetOption("reset_sar", reset_sar.ToFFmpegFlag());
    }

    /// <summary>
    ///  Interpolation algorithm used for resizing (from 0 to 4) (default 0)
    /// </summary>
    public enum Scale_cudaFilterGenInterp_algo
    {
        /// <summary>
        /// nearest         1            ..FV....... nearest neighbour
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("nearest")]
        nearest = 1,
        /// <summary>
        /// bilinear        2            ..FV....... bilinear
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bilinear")]
        bilinear = 2,
        /// <summary>
        /// bicubic         3            ..FV....... bicubic
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bicubic")]
        bicubic = 3,
        /// <summary>
        /// lanczos         4            ..FV....... lanczos
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("lanczos")]
        lanczos = 4
    }

    /// <summary>
    ///  Use generic filters instead of fixed function kernels (from -1 to 1) (default auto)
    /// </summary>
    public enum Scale_cudaFilterGenUse_filters
    {
        /// <summary>
        /// auto            -1           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("auto")]
        auto = -1
    }

    /// <summary>
    ///  decrease or increase w/h if necessary to keep the original AR (from 0 to 2) (default disable)
    /// </summary>
    public enum Scale_cudaFilterGenForce_original_aspect_ratio
    {
        /// <summary>
        /// disable         0            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("disable")]
        disable = 0,
        /// <summary>
        /// decrease        1            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("decrease")]
        decrease = 1,
        /// <summary>
        /// increase        2            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("increase")]
        increase = 2
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// GPU accelerated video resizer
        /// </summary>
        public static Scale_cudaFilterGen Scale_cudaFilterGen(this ImageMap input0) => new Scale_cudaFilterGen(input0);
    }
}