namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. nullsrc           |-&gt;V       Null video source, return unprocessed video frames.
    /// </summary>
    public class NullsrcFilterGen : SourceToImageFilter
    {
        internal NullsrcFilterGen(IImageFilterGraph input) : base("nullsrc", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set video size (default &quot;320x240&quot;)
        /// </summary>
        public NullsrcFilterGen size(Size size) => this.SetOption("size", $"{size.Width}x{size.Height}");
        /// <summary>
        ///  set video rate (default &quot;25&quot;)
        /// </summary>
        public NullsrcFilterGen rate(Rational rate) => this.SetOption("rate", rate.ToString());
        /// <summary>
        ///  set video duration (default -0.000001)
        /// </summary>
        public NullsrcFilterGen duration(TimeSpan duration) => this.SetOptionRange("duration", duration, TimeSpan.FromTicks(-10), TimeSpan.MaxValue);
        /// <summary>
        ///  set video sample aspect ratio (from 0 to INT_MAX) (default 1/1)
        /// </summary>
        public NullsrcFilterGen sar(Rational sar) => this.SetOption("sar", sar.Check(0, INT_MAX));
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Null video source, return unprocessed video frames.
        /// </summary>
        public static NullsrcFilterGen NullsrcFilterGen(this IImageFilterGraph input) => new NullsrcFilterGen(input);
    }
}