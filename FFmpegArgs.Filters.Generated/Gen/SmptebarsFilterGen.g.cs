namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. smptebars         |-&gt;V       Generate SMPTE color bars.
    /// </summary>
    public class SmptebarsFilterGen : SourceToImageFilter
    {
        internal SmptebarsFilterGen(IImageFilterGraph input) : base("smptebars", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set video size (default &quot;320x240&quot;)
        /// </summary>
        public SmptebarsFilterGen size(Size size) => this.SetOption("size", $"{size.Width}x{size.Height}");
        /// <summary>
        ///  set video rate (default &quot;25&quot;)
        /// </summary>
        public SmptebarsFilterGen rate(Rational rate) => this.SetOption("rate", rate.ToString());
        /// <summary>
        ///  set video duration (default -0.000001)
        /// </summary>
        public SmptebarsFilterGen duration(TimeSpan duration) => this.SetOptionRange("duration", duration, TimeSpan.FromTicks(-10), TimeSpan.MaxValue);
        /// <summary>
        ///  set video sample aspect ratio (from 0 to INT_MAX) (default 1/1)
        /// </summary>
        public SmptebarsFilterGen sar(Rational sar) => this.SetOption("sar", sar.Check(0, INT_MAX));
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Generate SMPTE color bars.
        /// </summary>
        public static SmptebarsFilterGen SmptebarsFilterGen(this IImageFilterGraph input) => new SmptebarsFilterGen(input);
    }
}