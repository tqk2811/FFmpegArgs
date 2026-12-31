namespace FFmpegArgs.Cores.Interfaces
{
    /// <summary>
    /// Input with subtitle streams
    /// </summary>
    public interface ISubtitleInput : ISubtitle, IInput
    {
        /// <summary>
        /// Subtitle streams of the input
        /// </summary>
        IEnumerable<SubtitleInputAVStream> SubtitleStreams { get; }

        /// <summary>
        /// The first subtitle stream
        /// </summary>
        /// <exception cref="InvalidOperationException">The input has no subtitle stream</exception>
        SubtitleInputAVStream SubtitleStream { get; }
    }
}
