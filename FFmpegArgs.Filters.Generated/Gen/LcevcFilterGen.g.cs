namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. lcevc             V-&gt;V       LCEVC
    /// </summary>
    public class LcevcFilterGen : ImageToImageFilter
    {
        internal LcevcFilterGen(ImageMap input) : base("lcevc", input)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// LCEVC
        /// </summary>
        public static LcevcFilterGen LcevcFilterGen(this ImageMap input0) => new LcevcFilterGen(input0);
    }
}