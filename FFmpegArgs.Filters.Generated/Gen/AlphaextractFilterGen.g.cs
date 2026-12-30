namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. alphaextract      V-&gt;V       Extract an alpha channel as a grayscale image component.
    /// </summary>
    public class AlphaextractFilterGen : ImageToImageFilter
    {
        internal AlphaextractFilterGen(ImageMap input) : base("alphaextract", input)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Extract an alpha channel as a grayscale image component.
        /// </summary>
        public static AlphaextractFilterGen AlphaextractFilterGen(this ImageMap input0) => new AlphaextractFilterGen(input0);
    }
}