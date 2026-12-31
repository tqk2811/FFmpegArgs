namespace FFmpegArgs.Cores.Interfaces
{
    /// <summary>
    /// Output with subtitle streams
    /// </summary>
    public interface ISubtitleOutput : ISubtitle, IOutput
    {
        /// <summary>
        /// Subtitle streams of the output
        /// </summary>
        IEnumerable<SubtitleOutputAVStream> SubtitleStreams { get; }

        /// <summary>
        /// The first subtitle stream
        /// </summary>
        /// <exception cref="InvalidOperationException">The output has no subtitle stream</exception>
        SubtitleOutputAVStream SubtitleStream { get; }

        /// <summary>
        /// Maps of <see cref="SubtitleStreams"/>
        /// </summary>
        IEnumerable<SubtitleMap> SubtitleMaps { get; }

        /// <summary>
        /// The first subtitle map
        /// </summary>
        /// <exception cref="InvalidOperationException">The output has no subtitle stream</exception>
        SubtitleMap SubtitleMap { get; }
    }
}
