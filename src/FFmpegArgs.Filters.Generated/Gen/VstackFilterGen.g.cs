namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .S vstack            N-&gt;V       Stack video inputs vertically.
    /// </summary>
    public class VstackFilterGen : ImageToImageFilter, ISliceThreading
    {
        internal VstackFilterGen(params ImageMap[] inputs) : base("vstack", inputs)
        {
            this.SetOptionRange("inputs", inputs.Length, 2, INT_MAX);
            AddMapOut();
        }

        /// <summary>
        ///  set number of inputs (from 2 to INT_MAX) (default 2)
        /// </summary>
        public VstackFilterGen inputs(int inputs) => this.SetOptionRange("inputs", inputs, 2, INT_MAX);
        /// <summary>
        ///  force termination when the shortest input terminates (default false)
        /// </summary>
        public VstackFilterGen shortest(bool shortest) => this.SetOption("shortest", shortest.ToFFmpegFlag());
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Stack video inputs vertically.
        /// </summary>
        public static VstackFilterGen VstackFilterGen(this ImageMap input, params ImageMap[] inputs) => new VstackFilterGen([input, ..inputs]);
    }
}