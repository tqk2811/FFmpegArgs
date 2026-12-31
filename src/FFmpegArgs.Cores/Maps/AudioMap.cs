namespace FFmpegArgs.Cores.Maps
{
    /// <summary>
    /// Audio map
    /// </summary>
    public class AudioMap : BaseMap, IAudio
    {
        /// <summary>
        /// Create audio map
        /// </summary>
        /// <param name="filterGraph"></param>
        /// <param name="name"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public AudioMap(IFilterGraph filterGraph, string name) : base(filterGraph, name)
        {

        }
        /// <summary>
        /// 
        /// </summary>
        public AudioMap(IBaseFFArg baseFFArg, IFilterGraph filterGraph, AudioInputAVStream audioInputAVStream)
            : base(baseFFArg, filterGraph, audioInputAVStream)
        {

        }

        private AudioMap(AudioMap source) : base(source)
        {

        }

        /// <summary>
        /// Unique name of map
        /// </summary>
        public override string MapName
        {
            get { return IsInput ? FormattableString.Invariant($"{IndexOfInput}:a:{InputAVStream.StreamIndex}") : _name; }
        }

        /// <summary>
        /// A map of the same stream which is written as <c>-map 0:a:0?</c>: ffmpeg skips it when the input does not have the stream,
        /// instead of failing. This map is not changed.<br></br>
        /// The options of a stream are written for its index in the output. When a stream is skipped, the following audio streams move up
        /// and get the options of the stream before them: put optional maps last, or give all of them the same options.<br></br>
        /// An output can not have only optional maps: when ffmpeg skips all of them, it selects other streams by itself.<br></br>
        /// A filter does not take an optional map: ffmpeg fails when the input stream of a filter does not exist.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException">The map comes from a filter</exception>
        public AudioMap Optional() => new AudioMap(this);
    }
}
