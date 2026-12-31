namespace FFmpegArgs.Cores.Enums
{
    /// <summary>
    /// Values of -fps_mode
    /// </summary>
    public enum FpsMode
    {
        /// <summary>
        /// Chooses between cfr and vfr depending on muxer capabilities. This is the default.
        /// </summary>
        auto,
        /// <summary>
        /// Each frame is passed with its timestamp from the demuxer to the muxer.
        /// </summary>
        passthrough,
        /// <summary>
        /// Frames will be duplicated and dropped to achieve exactly the requested constant frame rate.
        /// </summary>
        cfr,
        /// <summary>
        /// Frames are passed through with their timestamp or dropped so as to prevent 2 frames from having the same timestamp.
        /// </summary>
        vfr
    }
}
