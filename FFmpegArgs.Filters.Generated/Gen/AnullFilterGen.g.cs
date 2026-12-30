namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. anull             A-&gt;A       Pass the source unchanged to the output.
    /// </summary>
    public class AnullFilterGen : AudioToAudioFilter
    {
        internal AnullFilterGen(AudioMap input) : base("anull", input)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Pass the source unchanged to the output.
        /// </summary>
        public static AnullFilterGen AnullFilterGen(this AudioMap input0) => new AnullFilterGen(input0);
    }
}