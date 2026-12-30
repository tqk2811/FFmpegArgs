namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. vfrdet            V-&gt;V       Variable frame rate detect filter.
    /// </summary>
    public class VfrdetFilterGen : ImageToImageFilter
    {
        internal VfrdetFilterGen(ImageMap input) : base("vfrdet", input)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Variable frame rate detect filter.
        /// </summary>
        public static VfrdetFilterGen VfrdetFilterGen(this ImageMap input0) => new VfrdetFilterGen(input0);
    }
}