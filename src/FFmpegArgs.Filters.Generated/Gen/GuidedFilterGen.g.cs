namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// TS guided            N-&gt;V       Apply Guided filter.
    /// </summary>
    public class GuidedFilterGen : ImageToImageFilter, ITimelineSupport, ISliceThreading
    {
        internal GuidedFilterGen(params ImageMap[] inputs) : base("guided", inputs)
        {
            if (inputs.Length < 1 || inputs.Length > 2)
                throw new InvalidRangeException("Range Required: 1 <= inputs <= 2");
            if (inputs.Length > 1)
                this.SetOption("guidance", "on");
            AddMapOut();
        }

        /// <summary>
        ///  set the box radius (from 1 to 20) (default 3)
        /// </summary>
        public GuidedFilterGen radius(int radius) => this.SetOptionRange("radius", radius, 1, 20);
        /// <summary>
        ///  set the regularization parameter (with square) (from 0 to 1) (default 0.01)
        /// </summary>
        public GuidedFilterGen eps(float eps) => this.SetOptionRange("eps", eps, 0, 1);
        /// <summary>
        ///  set filtering mode (0: basic mode; 1: fast mode) (from 0 to 1) (default basic)
        /// </summary>
        public GuidedFilterGen mode(GuidedFilterGenMode mode) => this.SetOption("mode", mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set filtering mode (0: basic mode; 1: fast mode) (from 0 to 1) (default basic)
        /// </summary>
        public GuidedFilterGen mode(int mode) => this.SetOptionRange("mode", mode, 0, 1);
        /// <summary>
        ///  subsampling ratio for fast mode (from 2 to 64) (default 4)
        /// </summary>
        public GuidedFilterGen sub(int sub) => this.SetOptionRange("sub", sub, 2, 64);
        /// <summary>
        ///  set guidance mode (0: off mode; 1: on mode) (from 0 to 1) (default off)
        /// </summary>
        public GuidedFilterGen guidance(GuidedFilterGenGuidance guidance) => this.SetOption("guidance", guidance.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set guidance mode (0: off mode; 1: on mode) (from 0 to 1) (default off)
        /// </summary>
        public GuidedFilterGen guidance(int guidance) => this.SetOptionRange("guidance", guidance, 0, 1);
        /// <summary>
        ///  set planes to filter (from 0 to 15) (default 1)
        /// </summary>
        public GuidedFilterGen planes(int planes) => this.SetOptionRange("planes", planes, 0, 15);
    }

    /// <summary>
    ///  set filtering mode (0: basic mode; 1: fast mode) (from 0 to 1) (default basic)
    /// </summary>
    public enum GuidedFilterGenMode
    {
        /// <summary>
        /// basic           0            ..FV.....T. basic guided filter
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("basic")]
        basic = 0,
        /// <summary>
        /// fast            1            ..FV.....T. fast guided filter
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("fast")]
        fast = 1
    }

    /// <summary>
    ///  set guidance mode (0: off mode; 1: on mode) (from 0 to 1) (default off)
    /// </summary>
    public enum GuidedFilterGenGuidance
    {
        /// <summary>
        /// off             0            ..FV....... only one input is enabled
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("off")]
        off = 0,
        /// <summary>
        /// on              1            ..FV....... two inputs are required
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("on")]
        on = 1
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Apply Guided filter.
        /// </summary>
        public static GuidedFilterGen GuidedFilterGen(this ImageMap input, params ImageMap[] inputs) => new GuidedFilterGen([input, ..inputs]);
    }
}