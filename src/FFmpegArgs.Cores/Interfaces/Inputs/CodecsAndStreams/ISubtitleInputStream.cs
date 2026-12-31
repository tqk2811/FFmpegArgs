namespace FFmpegArgs.Cores.Interfaces
{
    /// <summary>
    /// Subtitle stream of an input
    /// </summary>
    public interface ISubtitleInputStream : ICodec, ISubtitle, ISubtitleCodec, ICodecDecoder, ISubtitleCodecDecoder, ISubtitleStream, IStream, IInputStream
    {
    }
}
