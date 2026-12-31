namespace FFmpegArgs.Cores.Streams
{
    /// <summary>
    /// Subtitle stream of an output
    /// </summary>
    public class SubtitleOutputAVStream : OutputAVStream,
        ISubtitle, ISubtitleCodec, ISubtitleStream,
        ICodec, ICodecEncoder, ISubtitleCodecEncoder,
        IStream, IOutputStream, ISubtitleOutputStream
    {
        /// <summary>
        /// Source of the stream
        /// </summary>
        public SubtitleMap SubtitleMap { get; }

        internal SubtitleOutputAVStream(SubtitleMap subtitleMap, int streamIndex) : base(subtitleMap, streamIndex)
        {
            this.SubtitleMap = subtitleMap;
        }

        protected override string StreamSymbol => "s";
    }
}
