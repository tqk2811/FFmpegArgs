namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. zmq               V-&gt;V       Receive commands through ZMQ and broker them to filters.
    /// </summary>
    public class ZmqFilterGen : ImageToImageFilter
    {
        internal ZmqFilterGen(ImageMap input) : base("zmq", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set bind address (default &quot;tcp://*:5555&quot;)
        /// </summary>
        public ZmqFilterGen bind_address(String bind_address) => this.SetOption("bind_address", bind_address.ToString());
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Receive commands through ZMQ and broker them to filters.
        /// </summary>
        public static ZmqFilterGen ZmqFilterGen(this ImageMap input0) => new ZmqFilterGen(input0);
    }
}