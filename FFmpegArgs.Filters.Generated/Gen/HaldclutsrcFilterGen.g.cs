namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. haldclutsrc       |-&gt;V       Provide an identity Hald CLUT.
    /// </summary>
    public class HaldclutsrcFilterGen : SourceToImageFilter
    {
        internal HaldclutsrcFilterGen(IImageFilterGraph input) : base("haldclutsrc", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set level (from 2 to 16) (default 6)
        /// </summary>
        public HaldclutsrcFilterGen level(int level) => this.SetOptionRange("level", level, 2, 16);
        /// <summary>
        ///  set video rate (default &quot;25&quot;)
        /// </summary>
        public HaldclutsrcFilterGen rate(Rational rate) => this.SetOption("rate", rate.ToString());
        /// <summary>
        ///  set video duration (default -0.000001)
        /// </summary>
        public HaldclutsrcFilterGen duration(TimeSpan duration) => this.SetOptionRange("duration", duration, TimeSpan.FromTicks(-10), TimeSpan.MaxValue);
        /// <summary>
        ///  set video sample aspect ratio (from 0 to INT_MAX) (default 1/1)
        /// </summary>
        public HaldclutsrcFilterGen sar(Rational sar) => this.SetOption("sar", sar.Check(0, INT_MAX));
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Provide an identity Hald CLUT.
        /// </summary>
        public static HaldclutsrcFilterGen HaldclutsrcFilterGen(this IImageFilterGraph input) => new HaldclutsrcFilterGen(input);
    }
}