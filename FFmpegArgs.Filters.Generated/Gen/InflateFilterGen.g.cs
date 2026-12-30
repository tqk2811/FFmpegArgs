namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// TS inflate           V-&gt;V       Apply inflate effect.
    /// </summary>
    public class InflateFilterGen : ImageToImageFilter, ITimelineSupport, ISliceThreading
    {
        internal InflateFilterGen(ImageMap input) : base("inflate", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set threshold for 1st plane (from 0 to 65535) (default 65535)
        /// </summary>
        public InflateFilterGen threshold0(int threshold0) => this.SetOptionRange("threshold0", threshold0, 0, 65535);
        /// <summary>
        ///  set threshold for 2nd plane (from 0 to 65535) (default 65535)
        /// </summary>
        public InflateFilterGen threshold1(int threshold1) => this.SetOptionRange("threshold1", threshold1, 0, 65535);
        /// <summary>
        ///  set threshold for 3rd plane (from 0 to 65535) (default 65535)
        /// </summary>
        public InflateFilterGen threshold2(int threshold2) => this.SetOptionRange("threshold2", threshold2, 0, 65535);
        /// <summary>
        ///  set threshold for 4th plane (from 0 to 65535) (default 65535)
        /// </summary>
        public InflateFilterGen threshold3(int threshold3) => this.SetOptionRange("threshold3", threshold3, 0, 65535);
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Apply inflate effect.
        /// </summary>
        public static InflateFilterGen InflateFilterGen(this ImageMap input0) => new InflateFilterGen(input0);
    }
}