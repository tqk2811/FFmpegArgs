namespace FFmpegArgs.Cores.Inputs
{
    /// <summary>
    /// Input with subtitle streams only
    /// </summary>
    public abstract class SubtitleInput : BaseInput, ISubtitleInput
    {
        readonly List<SubtitleInputAVStream> _subtitleInputAVStreams = new List<SubtitleInputAVStream>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="streamCount">Number of subtitle streams, at least 1</param>
        /// <exception cref="InvalidRangeException"></exception>
        protected SubtitleInput(int streamCount)
        {
            if (streamCount < 1) throw new InvalidRangeException($"{nameof(streamCount)} should large than 0");
            for (int i = 0; i < streamCount; i++)
            {
                _subtitleInputAVStreams.Add(new SubtitleInputAVStream(this, i));
            }
        }

        /// <summary>
        /// Streams Input
        /// </summary>
        public override IEnumerable<InputAVStream> Streams => _subtitleInputAVStreams;

        /// <inheritdoc/>
        public virtual IEnumerable<SubtitleInputAVStream> SubtitleStreams => _subtitleInputAVStreams;

        /// <inheritdoc/>
        public virtual SubtitleInputAVStream SubtitleStream => SubtitleStreams.First();
    }
}
