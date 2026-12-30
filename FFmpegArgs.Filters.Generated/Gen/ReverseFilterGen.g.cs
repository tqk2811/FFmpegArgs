namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. reverse           V-&gt;V       Reverse a clip.
    /// </summary>
    public class ReverseFilterGen : ImageToImageFilter
    {
        internal ReverseFilterGen(ImageMap input) : base("reverse", input)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Reverse a clip.
        /// </summary>
        public static ReverseFilterGen ReverseFilterGen(this ImageMap input0) => new ReverseFilterGen(input0);
    }
}