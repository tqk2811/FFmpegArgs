namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// T. aderivative       A-&gt;A       Compute derivative of input audio.
    /// </summary>
    public class AderivativeFilterGen : AudioToAudioFilter, ITimelineSupport
    {
        internal AderivativeFilterGen(AudioMap input) : base("aderivative", input)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Compute derivative of input audio.
        /// </summary>
        public static AderivativeFilterGen AderivativeFilterGen(this AudioMap input0) => new AderivativeFilterGen(input0);
    }
}