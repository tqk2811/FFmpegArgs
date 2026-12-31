namespace FFmpegArgs.Inputs
{
    /// <summary>
    /// 
    /// </summary>
    public class VideoUrlInput : VideoInput
    {
        readonly Uri _url;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="url"></param>
        /// <param name="format"></param>
        /// <param name="imageStreamCount"></param>
        /// <param name="audioStreamCount">Number of audio streams of the input to map, 0 when it has no audio</param>
        /// <param name="subtitleCount">Number of subtitle streams of the input to map, see <see cref="FFmpegArgs.Cores.Maps.VideoMap.SubtitleMaps"/></param>
        /// <exception cref="ArgumentNullException"></exception>
        public VideoUrlInput(
            Uri url,
            DemuxingFileFormat format,
            int imageStreamCount = 1,
            int audioStreamCount = 1,
            int subtitleCount = 0) : this(url, format.GetEnumAttribute<NameAttribute>().Name, imageStreamCount, audioStreamCount, subtitleCount)
        {

        }

        /// <summary>
        /// Read a url. ffmpeg detects the format, unless the name of the format is given
        /// </summary>
        /// <param name="url">Where ffmpeg reads from</param>
        /// <param name="format">Name of the demuxer as in <c>ffmpeg -demuxers</c>, such as <c>hls</c>. <see langword="null"/> (default): ffmpeg detects the format</param>
        /// <param name="imageStreamCount">Number of video streams of the input to map</param>
        /// <param name="audioStreamCount">Number of audio streams of the input to map, 0 when it has no audio</param>
        /// <param name="subtitleCount">Number of subtitle streams of the input to map, see <see cref="FFmpegArgs.Cores.Maps.VideoMap.SubtitleMaps"/></param>
        /// <exception cref="ArgumentNullException"></exception>
        public VideoUrlInput(
            Uri url,
            string? format = null,
            int imageStreamCount = 1,
            int audioStreamCount = 1,
            int subtitleCount = 0) : base(imageStreamCount, audioStreamCount, subtitleCount)
        {
            this._url = url ?? throw new ArgumentNullException(nameof(url));
            if (format != null) this.Format(format);
        }

        public override IEnumerable<string> GetAllArgs()
        {
            List<string> args =
            [
                .. GetFlagArgs(),
                .. GetOptionArgs(),
                .. GetAVStreamArgs(),
                "-i",
                GetUrlArg(_url)
            ];
            return args;
        }
    }
}
