namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. copy              V-&gt;V       Copy the input video unchanged to the output.
    /// </summary>
    public class CopyFilterGen : ImageToImageFilter
    {
        internal CopyFilterGen(ImageMap input) : base("copy", input)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Copy the input video unchanged to the output.
        /// </summary>
        public static CopyFilterGen CopyFilterGen(this ImageMap input0) => new CopyFilterGen(input0);
    }
}