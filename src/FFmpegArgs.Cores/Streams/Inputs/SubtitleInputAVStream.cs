namespace FFmpegArgs.Cores.Streams
{
    /// <summary>
    /// Subtitle stream of an input
    /// </summary>
    public class SubtitleInputAVStream : InputAVStream,
        ISubtitle, ISubtitleStream, ISubtitleCodec,
        ICodec, ICodecDecoder, ISubtitleCodecDecoder,
        IStream, IInputStream, ISubtitleInputStream
    {
        internal SubtitleInputAVStream(BaseInput baseInput, int streamIndex) : base(baseInput, streamIndex)
        {
        }

        protected override string StreamSymbol => "s";
    }
}
