namespace FFmpegArgs.Cores.Enums
{
    /// <summary>
    /// Type of the streams that an option of an output is for (the stream specifier <c>v</c>, <c>a</c>, <c>s</c> or <c>d</c>)
    /// </summary>
    public enum StreamType
    {
        /// <summary>
        /// Video streams, with images and cover arts
        /// </summary>
        [Name("v")] Video,
        /// <summary>
        /// Audio streams
        /// </summary>
        [Name("a")] Audio,
        /// <summary>
        /// Subtitle streams
        /// </summary>
        [Name("s")] Subtitle,
        /// <summary>
        /// Data streams
        /// </summary>
        [Name("d")] Data,
    }
}
