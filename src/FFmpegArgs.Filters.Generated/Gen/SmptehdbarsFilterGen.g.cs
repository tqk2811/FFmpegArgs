namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. smptehdbars       |-&gt;V       Generate SMPTE HD color bars.
    /// </summary>
    public class SmptehdbarsFilterGen : SourceToImageFilter
    {
        internal SmptehdbarsFilterGen(IImageFilterGraph input) : base("smptehdbars", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set video size (default &quot;320x240&quot;)
        /// </summary>
        public SmptehdbarsFilterGen size(Size size) => this.SetOption("size", $"{size.Width}x{size.Height}");
        /// <summary>
        ///  set video rate (default &quot;25&quot;)
        /// </summary>
        public SmptehdbarsFilterGen rate(Rational rate) => this.SetOption("rate", rate.ToString());
        /// <summary>
        ///  set video duration (default -0.000001)
        /// </summary>
        public SmptehdbarsFilterGen duration(TimeSpan duration) => this.SetOptionRange("duration", duration, TimeSpan.FromTicks(-10), TimeSpan.MaxValue);
        /// <summary>
        ///  set video sample aspect ratio (from 0 to INT_MAX) (default 1/1)
        /// </summary>
        public SmptehdbarsFilterGen sar(Rational sar) => this.SetOption("sar", sar.Check(0, INT_MAX));
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Generate SMPTE HD color bars.
        /// </summary>
        public static SmptehdbarsFilterGen SmptehdbarsFilterGen(this IImageFilterGraph input) => new SmptehdbarsFilterGen(input);
    }
}