namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. ashowinfo         A-&gt;A       Show textual information for each audio frame.
    /// </summary>
    public class AshowinfoFilterGen : AudioToAudioFilter
    {
        internal AshowinfoFilterGen(AudioMap input) : base("ashowinfo", input)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Show textual information for each audio frame.
        /// </summary>
        public static AshowinfoFilterGen AshowinfoFilterGen(this AudioMap input0) => new AshowinfoFilterGen(input0);
    }
}