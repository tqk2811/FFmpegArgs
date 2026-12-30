namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. split             V-&gt;N       Pass on the input to N video outputs.
    /// </summary>
    public class SplitFilterGen : ImageToImageFilter
    {
        internal SplitFilterGen(ImageMap input, int outputCount) : base("split", input)
        {
            AddMultiMapOut(outputCount);
        }

        /// <summary>
        ///  set number of outputs (from 1 to INT_MAX) (default 2)
        /// </summary>
        public SplitFilterGen outputs(int outputs) => this.SetOptionRange("outputs", outputs, 1, INT_MAX);
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Pass on the input to N video outputs.
        /// </summary>
        public static SplitFilterGen SplitFilterGen(this ImageMap input0, int outputCount) => new SplitFilterGen(input0, outputCount);
    }
}