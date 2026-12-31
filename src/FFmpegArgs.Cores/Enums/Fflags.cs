namespace FFmpegArgs.Cores.Enums
{
    /// <summary>
    /// Flags of the demuxer of an input (<c>-fflags</c>), combine values with |<br></br>
    /// https://ffmpeg.org/ffmpeg-formats.html#Format-Options
    /// </summary>
    [Flags]
    public enum Fflags
    {
        /// <summary>
        /// Ignore the index of the file
        /// </summary>
        ignidx = 1 << 0,
        /// <summary>
        /// Generate missing pts when the dts is there
        /// </summary>
        genpts = 1 << 1,
        /// <summary>
        /// Do not fill in missing values that can be calculated exactly
        /// </summary>
        nofillin = 1 << 2,
        /// <summary>
        /// Disable the parsers, needs nofillin too
        /// </summary>
        noparse = 1 << 3,
        /// <summary>
        /// Ignore the dts when the pts is there
        /// </summary>
        igndts = 1 << 4,
        /// <summary>
        /// Discard corrupted packets
        /// </summary>
        discardcorrupt = 1 << 5,
        /// <summary>
        /// Try to interleave the packets by dts
        /// </summary>
        sortdts = 1 << 6,
        /// <summary>
        /// Seek fast but not accurately, for some formats
        /// </summary>
        fastseek = 1 << 7,
        /// <summary>
        /// Reduce the latency of the buffering at the start
        /// </summary>
        nobuffer = 1 << 8,
    }
}
