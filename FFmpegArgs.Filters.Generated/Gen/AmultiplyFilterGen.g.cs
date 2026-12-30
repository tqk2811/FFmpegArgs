namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. amultiply         AA-&gt;A      Multiply two audio streams.
    /// </summary>
    public class AmultiplyFilterGen : AudioToAudioFilter
    {
        internal AmultiplyFilterGen(params AudioMap[] inputs) : base("amultiply", inputs)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Multiply two audio streams.
        /// </summary>
        public static AmultiplyFilterGen AmultiplyFilterGen(this AudioMap input0, AudioMap input1) => new AmultiplyFilterGen(input0, input1);
    }
}