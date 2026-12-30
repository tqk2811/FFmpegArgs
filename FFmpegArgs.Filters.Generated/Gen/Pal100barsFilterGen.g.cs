namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. pal100bars        |-&gt;V       Generate PAL 100% color bars.
    /// </summary>
    public class Pal100barsFilterGen : SourceToImageFilter
    {
        internal Pal100barsFilterGen(IImageFilterGraph input) : base("pal100bars", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set video size (default &quot;320x240&quot;)
        /// </summary>
        public Pal100barsFilterGen size(Size size) => this.SetOption("size", $"{size.Width}x{size.Height}");
        /// <summary>
        ///  set video rate (default &quot;25&quot;)
        /// </summary>
        public Pal100barsFilterGen rate(Rational rate) => this.SetOption("rate", rate.ToString());
        /// <summary>
        ///  set video duration (default -0.000001)
        /// </summary>
        public Pal100barsFilterGen duration(TimeSpan duration) => this.SetOptionRange("duration", duration, TimeSpan.FromTicks(-10), TimeSpan.MaxValue);
        /// <summary>
        ///  set video sample aspect ratio (from 0 to INT_MAX) (default 1/1)
        /// </summary>
        public Pal100barsFilterGen sar(Rational sar) => this.SetOption("sar", sar.Check(0, INT_MAX));
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Generate PAL 100% color bars.
        /// </summary>
        public static Pal100barsFilterGen Pal100barsFilterGen(this IImageFilterGraph input) => new Pal100barsFilterGen(input);
    }
}