namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. noformat          V-&gt;V       Force libavfilter not to use any of the specified pixel formats for the input to the next filter.
    /// </summary>
    public class NoformatFilterGen : ImageToImageFilter
    {
        internal NoformatFilterGen(ImageMap input) : base("noformat", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  A &#39;|&#39;-separated list of pixel formats
        /// </summary>
        public NoformatFilterGen pix_fmts(String pix_fmts) => this.SetOption("pix_fmts", pix_fmts.ToString());
        /// <summary>
        ///  A &#39;|&#39;-separated list of color spaces
        /// </summary>
        public NoformatFilterGen color_spaces(String color_spaces) => this.SetOption("color_spaces", color_spaces.ToString());
        /// <summary>
        ///  A &#39;|&#39;-separated list of color ranges
        /// </summary>
        public NoformatFilterGen color_ranges(String color_ranges) => this.SetOption("color_ranges", color_ranges.ToString());
        /// <summary>
        ///  A &#39;|&#39;-separated list of alpha modes
        /// </summary>
        public NoformatFilterGen alpha_modes(String alpha_modes) => this.SetOption("alpha_modes", alpha_modes.ToString());
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Force libavfilter not to use any of the specified pixel formats for the input to the next filter.
        /// </summary>
        public static NoformatFilterGen NoformatFilterGen(this ImageMap input0) => new NoformatFilterGen(input0);
    }
}