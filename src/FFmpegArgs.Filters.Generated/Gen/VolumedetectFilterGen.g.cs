namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. volumedetect      A-&gt;A       Detect audio volume.
    /// </summary>
    public class VolumedetectFilterGen : AudioToAudioFilter
    {
        internal VolumedetectFilterGen(AudioMap input) : base("volumedetect", input)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Detect audio volume.
        /// </summary>
        public static VolumedetectFilterGen VolumedetectFilterGen(this AudioMap input0) => new VolumedetectFilterGen(input0);
    }
}