namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// T. latency           V-&gt;V       Report video filtering latency.
    /// </summary>
    public class LatencyFilterGen : ImageToImageFilter, ITimelineSupport
    {
        internal LatencyFilterGen(ImageMap input) : base("latency", input)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Report video filtering latency.
        /// </summary>
        public static LatencyFilterGen LatencyFilterGen(this ImageMap input0) => new LatencyFilterGen(input0);
    }
}