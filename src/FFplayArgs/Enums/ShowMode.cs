namespace FFplayArgs.Enums
{
    /// <summary>
    /// Show mode of ffplay (-showmode)
    /// </summary>
    public enum ShowMode
    {
        /// <summary>
        /// Show video
        /// </summary>
        [Name("video")]
        Video,
        /// <summary>
        /// Show audio waves
        /// </summary>
        [Name("waves")]
        Waves,
        /// <summary>
        /// Show audio frequency band using RDFT ((Inverse) Real Discrete Fourier Transform)
        /// </summary>
        [Name("rdft")]
        Rdft,
    }
}
