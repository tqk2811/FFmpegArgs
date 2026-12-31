namespace FFmpegArgs.Cores.Interfaces
{
    /// <summary>
    /// Subtitle stream of an input or an output
    /// </summary>
    public interface ISubtitleStream : ICodec, ISubtitle, ISubtitleCodec, IStream
    {
    }
}
