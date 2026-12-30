namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. replaygain        A-&gt;A       ReplayGain scanner.
    /// </summary>
    public class ReplaygainFilterGen : AudioToAudioFilter
    {
        internal ReplaygainFilterGen(AudioMap input) : base("replaygain", input)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// ReplayGain scanner.
        /// </summary>
        public static ReplaygainFilterGen ReplaygainFilterGen(this AudioMap input0) => new ReplaygainFilterGen(input0);
    }
}