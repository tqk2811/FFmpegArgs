namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. azmq              A-&gt;A       Receive commands through ZMQ and broker them to filters.
    /// </summary>
    public class AzmqFilterGen : AudioToAudioFilter
    {
        internal AzmqFilterGen(AudioMap input) : base("azmq", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set bind address (default &quot;tcp://*:5555&quot;)
        /// </summary>
        public AzmqFilterGen bind_address(String bind_address) => this.SetOption("bind_address", bind_address.ToString());
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Receive commands through ZMQ and broker them to filters.
        /// </summary>
        public static AzmqFilterGen AzmqFilterGen(this AudioMap input0) => new AzmqFilterGen(input0);
    }
}