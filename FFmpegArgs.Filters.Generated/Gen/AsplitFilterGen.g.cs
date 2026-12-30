namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. asplit            A-&gt;N       Pass on the audio input to N audio outputs.
    /// </summary>
    public class AsplitFilterGen : AudioToAudioFilter
    {
        internal AsplitFilterGen(AudioMap input, int outputCount) : base("asplit", input)
        {
            AddMultiMapOut(outputCount);
        }

        /// <summary>
        ///  set number of outputs (from 1 to INT_MAX) (default 2)
        /// </summary>
        public AsplitFilterGen outputs(int outputs) => this.SetOptionRange("outputs", outputs, 1, INT_MAX);
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Pass on the audio input to N audio outputs.
        /// </summary>
        public static AsplitFilterGen AsplitFilterGen(this AudioMap input0, int outputCount) => new AsplitFilterGen(input0, outputCount);
    }
}