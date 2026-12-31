namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. arealtime         A-&gt;A       Slow down filtering to match realtime.
    /// </summary>
    public class ArealtimeFilterGen : AudioToAudioFilter
    {
        internal ArealtimeFilterGen(AudioMap input) : base("arealtime", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  sleep time limit (default 2)
        /// </summary>
        public ArealtimeFilterGen limit(TimeSpan limit) => this.SetOptionRange("limit", limit, TimeSpan.Zero, TimeSpan.MaxValue);
        /// <summary>
        ///  speed factor (from DBL_MIN to DBL_MAX) (default 1)
        /// </summary>
        public ArealtimeFilterGen speed(double speed) => this.SetOptionRange("speed", speed, DBL_MIN, DBL_MAX);
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Slow down filtering to match realtime.
        /// </summary>
        public static ArealtimeFilterGen ArealtimeFilterGen(this AudioMap input0) => new ArealtimeFilterGen(input0);
    }
}