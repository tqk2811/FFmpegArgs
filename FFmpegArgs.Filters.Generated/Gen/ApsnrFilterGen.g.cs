namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// TS apsnr             AA-&gt;A      Measure Audio Peak Signal-to-Noise Ratio.
    /// </summary>
    public class ApsnrFilterGen : AudioToAudioFilter, ITimelineSupport, ISliceThreading
    {
        internal ApsnrFilterGen(params AudioMap[] inputs) : base("apsnr", inputs)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Measure Audio Peak Signal-to-Noise Ratio.
        /// </summary>
        public static ApsnrFilterGen ApsnrFilterGen(this AudioMap input0, AudioMap input1) => new ApsnrFilterGen(input0, input1);
    }
}