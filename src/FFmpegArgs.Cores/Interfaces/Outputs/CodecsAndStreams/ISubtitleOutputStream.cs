namespace FFmpegArgs.Cores.Interfaces
{
    /// <summary>
    /// Subtitle stream of an output
    /// </summary>
    public interface ISubtitleOutputStream : ICodec, ISubtitle, ISubtitleCodec, ICodecEncoder, ISubtitleCodecEncoder, ISubtitleStream, IStream, IOutputStream
    {
    }
}
