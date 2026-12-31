namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. areverse          A-&gt;A       Reverse an audio clip.
    /// </summary>
    public class AreverseFilterGen : AudioToAudioFilter
    {
        internal AreverseFilterGen(AudioMap input) : base("areverse", input)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Reverse an audio clip.
        /// </summary>
        public static AreverseFilterGen AreverseFilterGen(this AudioMap input0) => new AreverseFilterGen(input0);
    }
}