namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// TS scharr            V-&gt;V       Apply scharr operator.
    /// </summary>
    public class ScharrFilterGen : ImageToImageFilter, ITimelineSupport, ISliceThreading
    {
        internal ScharrFilterGen(ImageMap input) : base("scharr", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set planes to filter (from 0 to 15) (default 15)
        /// </summary>
        public ScharrFilterGen planes(int planes) => this.SetOptionRange("planes", planes, 0, 15);
        /// <summary>
        ///  set scale (from 0 to 65535) (default 1)
        /// </summary>
        public ScharrFilterGen scale(float scale) => this.SetOptionRange("scale", scale, 0, 65535);
        /// <summary>
        ///  set delta (from -65535 to 65535) (default 0)
        /// </summary>
        public ScharrFilterGen delta(float delta) => this.SetOptionRange("delta", delta, -65535, 65535);
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Apply scharr operator.
        /// </summary>
        public static ScharrFilterGen ScharrFilterGen(this ImageMap input0) => new ScharrFilterGen(input0);
    }
}