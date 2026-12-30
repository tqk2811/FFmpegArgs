namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. earwax            A-&gt;A       Widen the stereo image.
    /// </summary>
    public class EarwaxFilterGen : AudioToAudioFilter
    {
        internal EarwaxFilterGen(AudioMap input) : base("earwax", input)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Widen the stereo image.
        /// </summary>
        public static EarwaxFilterGen EarwaxFilterGen(this AudioMap input0) => new EarwaxFilterGen(input0);
    }
}