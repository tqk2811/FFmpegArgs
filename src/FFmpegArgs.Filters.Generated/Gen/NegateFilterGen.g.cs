namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// TS negate            V-&gt;V       Negate input video.
    /// </summary>
    public class NegateFilterGen : ImageToImageFilter, ITimelineSupport, ISliceThreading
    {
        internal NegateFilterGen(ImageMap input) : base("negate", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set components to negate (default y+u+v+r+g+b)
        /// </summary>
        public NegateFilterGen components(NegateFilterGenComponents components) => this.SetOption("components", components.ToFlagNames());
        /// <summary>
        ///  (default false)
        /// </summary>
        public NegateFilterGen negate_alpha(bool negate_alpha) => this.SetOption("negate_alpha", negate_alpha.ToFFmpegFlag());
    }

    /// <summary>
    ///  set components to negate (default y+u+v+r+g+b)
    /// </summary>
    [Flags]
    public enum NegateFilterGenComponents
    {
        /// <summary>
        /// y                            ..FV.....T. set luma component
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("y")]
        y = 1,
        /// <summary>
        /// u                            ..FV.....T. set u component
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("u")]
        u = 2,
        /// <summary>
        /// v                            ..FV.....T. set v component
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("v")]
        v = 4,
        /// <summary>
        /// r                            ..FV.....T. set red component
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("r")]
        r = 8,
        /// <summary>
        /// g                            ..FV.....T. set green component
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("g")]
        g = 16,
        /// <summary>
        /// b                            ..FV.....T. set blue component
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("b")]
        b = 32,
        /// <summary>
        /// a                            ..FV.....T. set alpha component
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("a")]
        a = 64
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Negate input video.
        /// </summary>
        public static NegateFilterGen NegateFilterGen(this ImageMap input0) => new NegateFilterGen(input0);
    }
}