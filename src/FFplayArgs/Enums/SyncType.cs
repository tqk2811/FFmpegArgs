namespace FFplayArgs.Enums
{
    /// <summary>
    /// Master clock used for the audio-video synchronization (-sync)
    /// </summary>
    public enum SyncType
    {
        /// <summary>
        /// Audio is the master clock (default of ffplay)
        /// </summary>
        [Name("audio")]
        Audio,
        /// <summary>
        /// Video is the master clock
        /// </summary>
        [Name("video")]
        Video,
        /// <summary>
        /// Synchronize to an external clock
        /// </summary>
        [Name("ext")]
        External,
    }
}
