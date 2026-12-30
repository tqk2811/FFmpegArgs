namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .S super2xsai        V-&gt;V       Scale the input by 2x using the Super2xSaI pixel art algorithm.
    /// </summary>
    public class Super2xsaiFilterGen : ImageToImageFilter, ISliceThreading
    {
        internal Super2xsaiFilterGen(ImageMap input) : base("super2xsai", input)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Scale the input by 2x using the Super2xSaI pixel art algorithm.
        /// </summary>
        public static Super2xsaiFilterGen Super2xsaiFilterGen(this ImageMap input0) => new Super2xsaiFilterGen(input0);
    }
}