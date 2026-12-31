namespace FFmpegArgs.Cores.Maps
{
    /// <summary>
    /// Image map
    /// </summary>
    public class ImageMap : BaseMap, IImage
    {
        /// <summary>
        /// Create image map
        /// </summary>
        /// <param name="filterGraph"></param>
        /// <param name="name"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public ImageMap(IFilterGraph filterGraph, string name) : base(filterGraph, name)
        {

        }

        /// <summary>
        /// 
        /// </summary>
        public ImageMap(IBaseFFArg baseFFArg, IFilterGraph filterGraph, ImageInputAVStream imageInputAVStream) 
            : base(baseFFArg, filterGraph, imageInputAVStream)
        {

        }

        private ImageMap(ImageMap source) : base(source)
        {

        }

        /// <summary>
        /// Unique name of map
        /// </summary>
        public override string MapName
        {
            get { return IsInput ? FormattableString.Invariant($"{IndexOfInput}:v:{InputAVStream.StreamIndex}") : _name; }
        }

        /// <summary>
        /// A map of the same stream which is written as <c>-map 0:v:0?</c>: ffmpeg skips it when the input does not have the stream,
        /// instead of failing. This map is not changed.<br></br>
        /// The options of a stream are written for its index in the output. When a stream is skipped, the following video streams move up
        /// and get the options of the stream before them: put optional maps last, or give all of them the same options.<br></br>
        /// An output can not have only optional maps: when ffmpeg skips all of them, it selects other streams by itself.<br></br>
        /// A filter does not take an optional map: ffmpeg fails when the input stream of a filter does not exist.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException">The map comes from a filter</exception>
        public ImageMap Optional() => new ImageMap(this);
    }
}
