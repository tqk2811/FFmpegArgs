namespace FFmpegArgs.Inputs
{
    /// <summary>
    /// A subtitle file (srt, ass, vtt...), or only the subtitle streams of another file such as an mkv
    /// </summary>
    public class SubtitleFileInput : SubtitleInput
    {
        readonly string _filePath;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="streamCount">Number of subtitle streams of the file to map</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidRangeException"></exception>
        public SubtitleFileInput(string filePath, int streamCount = 1) : base(streamCount)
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
