namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. allrgb            |-&gt;V       Generate all RGB colors.
    /// </summary>
    public class AllrgbFilterGen : SourceToImageFilter
    {
        internal AllrgbFilterGen(IImageFilterGraph input) : base("allrgb", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set video rate (default &quot;25&quot;)
        /// </summary>
        public AllrgbFilterGen rate(Rational rate) => this.SetOption("rate", rate.ToString());
        /// <summary>
        ///  set video duration (default -0.000001)
        /// </summary>
        public AllrgbFilterGen duration(TimeSpan duration) => this.SetOptionRange("duration", duration, TimeSpan.FromTicks(-10), TimeSpan.MaxValue);
        /// <summary>
        ///  set video sample aspect ratio (from 0 to INT_MAX) (default 1/1)
        /// </summary>
        public AllrgbFilterGen sar(Rational sar) => this.SetOption("sar", sar.Check(0, INT_MAX));
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Generate all RGB colors.
        /// </summary>
        public static AllrgbFilterGen AllrgbFilterGen(this IImageFilterGraph input) => new AllrgbFilterGen(input);
    }
}