namespace FFplayArgs.Enums
{
    /// <summary>
    /// Media specifier of the -codec option
    /// </summary>
    public enum CodecMediaType
    {
        /// <summary>
        /// Audio stream
        /// </summary>
        [Name("a")]
        Audio,
        /// <summary>
        /// Video stream
        /// </summary>
        [Name("v")]
        Video,
        /// <summary>
        /// Subtitle stream
        /// </summary>
        [Name("s")]
        Subtitle,
    }
}
