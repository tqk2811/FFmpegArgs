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
            int subtitleCount = 0) : base(imageStreamCount, audioStreamCount, subtitleCount)
        {
            this._url = url ?? throw new ArgumentNullException(nameof(url));
            this.Format(format);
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
