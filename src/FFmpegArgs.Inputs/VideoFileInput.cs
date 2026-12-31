namespace FFmpegArgs.Inputs
{
    /// <summary>
    /// 
    /// </summary>
    public class VideoFileInput : VideoInput
    {
        readonly string _filePath;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="imageStreamCount"></param>
        /// <param name="audioStreamCount">Number of audio streams of the input to map, 0 when it has no audio</param>
        /// <param name="subtitleCount">Number of subtitle streams of the input to map, see <see cref="FFmpegArgs.Cores.Maps.VideoMap.SubtitleMaps"/></param>
        /// <exception cref="ArgumentNullException"></exception>
        public VideoFileInput(
            string filePath,
            int imageStreamCount = 1,
            int audioStreamCount = 1,
            int subtitleCount = 0) : base(imageStreamCount, audioStreamCount, subtitleCount)
        {
            if (string.IsNullOrEmpty(filePath)) throw new ArgumentNullException(nameof(filePath));
            this._filePath = filePath;
        }

        public override IEnumerable<string> GetAllArgs()
        {
            List<string> args =
            [
                .. GetFlagArgs(),
                .. GetOptionArgs(),
                .. GetAVStreamArgs(),
                "-i",
                _filePath
            ];
            return args;
        }
    }
}
