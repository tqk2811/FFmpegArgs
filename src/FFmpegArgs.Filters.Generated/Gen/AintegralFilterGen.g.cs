namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// T. aintegral         A-&gt;A       Compute integral of input audio.
    /// </summary>
    public class AintegralFilterGen : AudioToAudioFilter, ITimelineSupport
    {
        internal AintegralFilterGen(AudioMap input) : base("aintegral", input)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Compute integral of input audio.
        /// </summary>
        public static AintegralFilterGen AintegralFilterGen(this AudioMap input0) => new AintegralFilterGen(input0);
    }
}