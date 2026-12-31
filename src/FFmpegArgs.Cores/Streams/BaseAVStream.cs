namespace FFmpegArgs.Cores.Streams
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class BaseAVStream : BaseArgsOptionFlag, 
        IStream, ICodec
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="streamIndex"></param>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        internal BaseAVStream(int streamIndex)
        {
            if (streamIndex < 0) throw new ArgumentOutOfRangeException(nameof(streamIndex));
            this.StreamIndex = streamIndex;
        }

        /// <summary>
        /// Index among the streams of the same type (image, audio, subtitle) of input/output
        /// </summary>
        public int StreamIndex { get; }
        protected abstract string StreamSymbol { get; }
    }
}
