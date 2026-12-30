namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// TS asdr              AA-&gt;A      Measure Audio Signal-to-Distortion Ratio.
    /// </summary>
    public class AsdrFilterGen : AudioToAudioFilter, ITimelineSupport, ISliceThreading
    {
        internal AsdrFilterGen(params AudioMap[] inputs) : base("asdr", inputs)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Measure Audio Signal-to-Distortion Ratio.
        /// </summary>
        public static AsdrFilterGen AsdrFilterGen(this AudioMap input0, AudioMap input1) => new AsdrFilterGen(input0, input1);
    }
}