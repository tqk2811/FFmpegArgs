namespace FFmpegArgs.Cores.Outputs
{
    /// <summary>
    /// Output with subtitle streams only
    /// </summary>
    public abstract class SubtitleOutput : BaseOutput, ISubtitleOutput
    {
        readonly List<SubtitleOutputAVStream> _subtitleOutputAVStreams = new List<SubtitleOutputAVStream>();
        readonly List<SubtitleMap> _subtitleMaps = new List<SubtitleMap>();

        /// <summary>
        /// Streams Output
        /// </summary>
        public override IEnumerable<OutputAVStream> Streams => _subtitleOutputAVStreams;

        /// <inheritdoc/>
        public virtual IEnumerable<SubtitleOutputAVStream> SubtitleStreams => _subtitleOutputAVStreams;

        /// <inheritdoc/>
        public virtual SubtitleOutputAVStream SubtitleStream => SubtitleStreams.First();

        /// <inheritdoc/>
        public virtual IEnumerable<SubtitleMap> SubtitleMaps => _subtitleMaps;

        /// <inheritdoc/>
        public virtual SubtitleMap SubtitleMap => SubtitleMaps.First();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="subtitleMaps"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        protected SubtitleOutput(params SubtitleMap[] subtitleMaps) : base(subtitleMaps)
        {
            _subtitleMaps.AddRange(subtitleMaps);
            for (int i = 0; i < subtitleMaps.Length; i++)
            {
                _subtitleOutputAVStreams.Add(new SubtitleOutputAVStream(subtitleMaps[i], i));
            }
        }
    }
}
