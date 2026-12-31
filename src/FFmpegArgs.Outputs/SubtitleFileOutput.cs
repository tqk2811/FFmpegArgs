namespace FFmpegArgs.Outputs
{
    /// <summary>
    /// Writes subtitles only, for example to extract them from a video. srt, ass and vtt files hold exactly one subtitle stream.
    /// </summary>
    public class SubtitleFileOutput : SubtitleOutput
    {
        readonly string _filePath;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="subtitleMap"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public SubtitleFileOutput(string filePath, SubtitleMap subtitleMap) : base(subtitleMap)
        {
            if (string.IsNullOrEmpty(filePath)) throw new ArgumentNullException(nameof(filePath));
            this._filePath = filePath;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="subtitleMaps"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public SubtitleFileOutput(string filePath, params SubtitleMap[] subtitleMaps) : base(subtitleMaps)
        {
            if (string.IsNullOrEmpty(filePath)) throw new ArgumentNullException(nameof(filePath));
            this._filePath = filePath;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="subtitleMaps"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public SubtitleFileOutput(string filePath, IEnumerable<SubtitleMap> subtitleMaps) : base(subtitleMaps.ToArray())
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
                _filePath
            ];
            return args;
        }
    }
}
