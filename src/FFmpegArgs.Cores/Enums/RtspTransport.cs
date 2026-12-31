namespace FFmpegArgs.Cores.Enums
{
    /// <summary>
    /// Transport protocols of a rtsp input (<c>-rtsp_transport</c>), combine values with |: ffmpeg tries them one after another<br></br>
    /// https://ffmpeg.org/ffmpeg-protocols.html#rtsp
    /// </summary>
    [Flags]
    public enum RtspTransport
    {
        /// <summary>
        /// UDP
        /// </summary>
        udp = 1 << 0,
        /// <summary>
        /// TCP, inside the rtsp connection
        /// </summary>
        tcp = 1 << 1,
        /// <summary>
        /// UDP multicast
        /// </summary>
        udp_multicast = 1 << 2,
        /// <summary>
        /// HTTP tunneling
        /// </summary>
        http = 1 << 3,
        /// <summary>
        /// HTTPS tunneling
        /// </summary>
        https = 1 << 4,
    }
}
