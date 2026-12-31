namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. format            V-&gt;V       Convert the input video to one of the specified pixel formats.
    /// </summary>
    public class FormatFilterGen : ImageToImageFilter
    {
        internal FormatFilterGen(ImageMap input) : base("format", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  A &#39;|&#39;-separated list of pixel formats
        /// </summary>
        public FormatFilterGen pix_fmts(String pix_fmts) => this.SetOption("pix_fmts", pix_fmts.ToString());
        /// <summary>
        ///  A &#39;|&#39;-separated list of color spaces
        /// </summary>
        public FormatFilterGen color_spaces(String color_spaces) => this.SetOption("color_spaces", color_spaces.ToString());
        /// <summary>
        ///  A &#39;|&#39;-separated list of color ranges
        /// </summary>
        public FormatFilterGen color_ranges(String color_ranges) => this.SetOption("color_ranges", color_ranges.ToString());
        /// <summary>
        ///  A &#39;|&#39;-separated list of alpha modes
        /// </summary>
        public FormatFilterGen alpha_modes(String alpha_modes) => this.SetOption("alpha_modes", alpha_modes.ToString());
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Convert the input video to one of the specified pixel formats.
        /// </summary>
        public static FormatFilterGen FormatFilterGen(this ImageMap input0) => new FormatFilterGen(input0);
    }
}