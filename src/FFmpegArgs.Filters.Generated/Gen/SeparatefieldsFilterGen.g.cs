namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. separatefields    V-&gt;V       Split input video frames into fields.
    /// </summary>
    public class SeparatefieldsFilterGen : ImageToImageFilter
    {
        internal SeparatefieldsFilterGen(ImageMap input) : base("separatefields", input)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Split input video frames into fields.
        /// </summary>
        public static SeparatefieldsFilterGen SeparatefieldsFilterGen(this ImageMap input0) => new SeparatefieldsFilterGen(input0);
    }
}