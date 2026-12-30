namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. allyuv            |-&gt;V       Generate all yuv colors.
    /// </summary>
    public class AllyuvFilterGen : SourceToImageFilter
    {
        internal AllyuvFilterGen(IImageFilterGraph input) : base("allyuv", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set video rate (default &quot;25&quot;)
        /// </summary>
        public AllyuvFilterGen rate(Rational rate) => this.SetOption("rate", rate.ToString());
        /// <summary>
        ///  set video duration (default -0.000001)
        /// </summary>
        public AllyuvFilterGen duration(TimeSpan duration) => this.SetOptionRange("duration", duration, TimeSpan.FromTicks(-10), TimeSpan.MaxValue);
        /// <summary>
        ///  set video sample aspect ratio (from 0 to INT_MAX) (default 1/1)
        /// </summary>
        public AllyuvFilterGen sar(Rational sar) => this.SetOption("sar", sar.Check(0, INT_MAX));
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Generate all yuv colors.
        /// </summary>
        public static AllyuvFilterGen AllyuvFilterGen(this IImageFilterGraph input) => new AllyuvFilterGen(input);
    }
}