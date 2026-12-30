namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. pixdesctest       V-&gt;V       Test pixel format definitions.
    /// </summary>
    public class PixdesctestFilterGen : ImageToImageFilter
    {
        internal PixdesctestFilterGen(ImageMap input) : base("pixdesctest", input)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Test pixel format definitions.
        /// </summary>
        public static PixdesctestFilterGen PixdesctestFilterGen(this ImageMap input0) => new PixdesctestFilterGen(input0);
    }
}