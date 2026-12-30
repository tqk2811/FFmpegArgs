namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. yuvtestsrc        |-&gt;V       Generate YUV test pattern.
    /// </summary>
    public class YuvtestsrcFilterGen : SourceToImageFilter
    {
        internal YuvtestsrcFilterGen(IImageFilterGraph input) : base("yuvtestsrc", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set video size (default &quot;320x240&quot;)
        /// </summary>
        public YuvtestsrcFilterGen size(Size size) => this.SetOption("size", $"{size.Width}x{size.Height}");
        /// <summary>
        ///  set video rate (default &quot;25&quot;)
        /// </summary>
        public YuvtestsrcFilterGen rate(Rational rate) => this.SetOption("rate", rate.ToString());
        /// <summary>
        ///  set video duration (default -0.000001)
        /// </summary>
        public YuvtestsrcFilterGen duration(TimeSpan duration) => this.SetOptionRange("duration", duration, TimeSpan.FromTicks(-10), TimeSpan.MaxValue);
        /// <summary>
        ///  set video sample aspect ratio (from 0 to INT_MAX) (default 1/1)
        /// </summary>
        public YuvtestsrcFilterGen sar(Rational sar) => this.SetOption("sar", sar.Check(0, INT_MAX));
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Generate YUV test pattern.
        /// </summary>
        public static YuvtestsrcFilterGen YuvtestsrcFilterGen(this IImageFilterGraph input) => new YuvtestsrcFilterGen(input);
    }
}