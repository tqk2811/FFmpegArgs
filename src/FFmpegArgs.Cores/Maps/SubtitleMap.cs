namespace FFmpegArgs.Cores.Maps
{
    /// <summary>
    /// Subtitle stream of an input, to map to an output.<br></br>
    /// ffmpeg can not send subtitles through a filter graph, so no filter takes or creates a subtitle map.
    /// To draw subtitles onto the video, use the <c>subtitles</c> or <c>ass</c> video filter.
    /// </summary>
    public class SubtitleMap : BaseMap, ISubtitle
    {
        /// <summary>
        /// 
        /// </summary>
        /// <exception cref="ArgumentNullException"></exception>
        public SubtitleMap(IBaseFFArg baseFFArg, IFilterGraph filterGraph, SubtitleInputAVStream subtitleInputAVStream)
            : base(baseFFArg, filterGraph, subtitleInputAVStream)
        {

        }

        private SubtitleMap(SubtitleMap source, bool isOptional)
            : this(source.BaseFFArg!, source.FilterGraph, (SubtitleInputAVStream)source.InputAVStream!)
        {
            this.IsOptional = isOptional;
        }

        /// <summary>
        /// ffmpeg skips the map when the input does not have the stream, instead of failing. See <see cref="Optional"/>
        /// </summary>
        public bool IsOptional { get; }

        /// <summary>
        /// Unique name of map
        /// </summary>
        public override string MapName => FormattableString.Invariant($"{IndexOfInput}:s:{InputAVStream!.StreamIndex}");

        internal override string MapArg => IsOptional ? $"{MapName}?" : MapName;

        /// <summary>
        /// A map of the same stream which is written as <c>-map 0:s:0?</c>: ffmpeg skips it when the input does not have the stream,
        /// instead of failing. This map is not changed.<br></br>
        /// The options of a stream are written for its index in the output. When a stream is skipped, the following subtitle streams move up
        /// and get the options of the stream before them: put optional maps last, or give all of them the same options.<br></br>
        /// An output can not have only optional maps: when ffmpeg skips all of them, it selects other streams by itself.
        /// </summary>
        /// <returns></returns>
        public SubtitleMap Optional() => new SubtitleMap(this, true);
    }
}
