namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. acopy             A-&gt;A       Copy the input audio unchanged to the output.
    /// </summary>
    public class AcopyFilterGen : AudioToAudioFilter
    {
        internal AcopyFilterGen(AudioMap input) : base("acopy", input)
        {
            AddMapOut();
        }
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Copy the input audio unchanged to the output.
        /// </summary>
        public static AcopyFilterGen AcopyFilterGen(this AudioMap input0) => new AcopyFilterGen(input0);
    }
}