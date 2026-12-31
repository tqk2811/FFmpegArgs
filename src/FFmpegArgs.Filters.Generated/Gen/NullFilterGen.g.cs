namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. null              V-&gt;V       Pass the source unchanged to the output.
    /// </summary>
    public class NullFilterGen : ImageToImageFilter
    {
        internal NullFilterGen(ImageMap input) : base("null", input)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Pass the source unchanged to the output.
        /// </summary>
        public static NullFilterGen NullFilterGen(this ImageMap input0) => new NullFilterGen(input0);
    }
}