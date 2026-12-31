namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .S hstack            N-&gt;V       Stack video inputs horizontally.
    /// </summary>
    public class HstackFilterGen : ImageToImageFilter, ISliceThreading
    {
        internal HstackFilterGen(params ImageMap[] inputs) : base("hstack", inputs)
        {
            this.SetOptionRange("inputs", inputs.Length, 2, INT_MAX);
            AddMapOut();
        }

        /// <summary>
        ///  set number of inputs (from 2 to INT_MAX) (default 2)
        /// </summary>
        public HstackFilterGen inputs(int inputs) => this.SetOptionRange("inputs", inputs, 2, INT_MAX);
        /// <summary>
        ///  force termination when the shortest input terminates (default false)
        /// </summary>
        public HstackFilterGen shortest(bool shortest) => this.SetOption("shortest", shortest.ToFFmpegFlag());
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Stack video inputs horizontally.
        /// </summary>
        public static HstackFilterGen HstackFilterGen(this ImageMap input, params ImageMap[] inputs) => new HstackFilterGen([input, ..inputs]);
    }
}