namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// T. alatency          A-&gt;A       Report audio filtering latency.
    /// </summary>
    public class AlatencyFilterGen : AudioToAudioFilter, ITimelineSupport
    {
        internal AlatencyFilterGen(AudioMap input) : base("alatency", input)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Report audio filtering latency.
        /// </summary>
        public static AlatencyFilterGen AlatencyFilterGen(this AudioMap input0) => new AlatencyFilterGen(input0);
    }
}