namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. repeatfields      V-&gt;V       Hard repeat fields based on MPEG repeat field flag.
    /// </summary>
    public class RepeatfieldsFilterGen : ImageToImageFilter
    {
        internal RepeatfieldsFilterGen(ImageMap input) : base("repeatfields", input)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Hard repeat fields based on MPEG repeat field flag.
        /// </summary>
        public static RepeatfieldsFilterGen RepeatfieldsFilterGen(this ImageMap input0) => new RepeatfieldsFilterGen(input0);
    }
}