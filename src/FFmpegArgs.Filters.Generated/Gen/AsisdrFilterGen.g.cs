namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// TS asisdr            AA-&gt;A      Measure Audio Scale-Invariant Signal-to-Distortion Ratio.
    /// </summary>
    public class AsisdrFilterGen : AudioToAudioFilter, ITimelineSupport, ISliceThreading
    {
        internal AsisdrFilterGen(params AudioMap[] inputs) : base("asisdr", inputs)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Measure Audio Scale-Invariant Signal-to-Distortion Ratio.
        /// </summary>
        public static AsisdrFilterGen AsisdrFilterGen(this AudioMap input0, AudioMap input1) => new AsisdrFilterGen(input0, input1);
    }
}