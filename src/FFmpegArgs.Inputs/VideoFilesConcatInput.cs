namespace FFmpegArgs.Inputs
{
    //https://stackoverflow.com/a/11175851/5034139
    /// <summary>
    /// 
    /// </summary>
    public class VideoFilesConcatInput : VideoInput
    {
        /// <summary>
        /// Use this method with formats that support file-level concatenation (MPEG-1, MPEG-2 PS, DV).<br></br>
        /// Do not use with MP4.
        /// </summary>
        /// <param name="files"></param>
        /// <param name="imageStreamCount"></param>
        /// <param name="audioStreamCount">Number of audio streams of the input to map, 0 when it has no audio</param>
        /// <param name="subtitleCount">Number of subtitle streams of the input to map, see <see cref="FFmpegArgs.Cores.Maps.VideoMap.SubtitleMaps"/></param>
        /// <returns></returns>
        public static VideoFilesConcatInput ConcatProtocol(IEnumerable<string> files, int imageStreamCount = 1, int audioStreamCount = 1, int subtitleCount = 0)
        {
            return new VideoFilesConcatInput($"concat:{string.Join("|", files)}", imageStreamCount, audioStreamCount, subtitleCount);//filter
        }
        /// <summary>
        /// Use this method when you want to avoid a re-encode and your format does not support file-level concatenation <br></br>
        /// (most files used by general users do not support file-level concatenation).
        /// </summary>
        /// <param name="textFile"></param>
        /// <param name="safe"><see langword="true"/>: <c>-safe 1</c>, ffmpeg rejects the "unsafe" file names of the list, such as absolute paths.<br></br>
        /// <see langword="false"/> (default): <c>-safe 0</c>, any file name is accepted.</param>
        /// <param name="imageStreamCount"></param>
        /// <param name="audioStreamCount">Number of audio streams of the input to map, 0 when it has no audio</param>
        /// <param name="subtitleCount">Number of subtitle streams of the input to map, see <see cref="FFmpegArgs.Cores.Maps.VideoMap.SubtitleMaps"/></param>
        /// <returns></returns>
        public static VideoFilesConcatInput ConcatDemuxer(string textFile, bool safe = false, int imageStreamCount = 1, int audioStreamCount = 1, int subtitleCount = 0)
        {
            var result = new VideoFilesConcatInput(textFile, imageStreamCount, audioStreamCount, subtitleCount);
            result.SetOption("-safe", safe ? "1" : "0");
            result.Format(DemuxingFileFormat.concat);
            return result;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="search">A numbered sequence, for example <c>imagename%04d.png</c>.<br></br>
        /// A glob such as <c>*.png</c> is not enabled by this method: ffmpeg looks for a file with that name and fails.
        /// Where the ffmpeg build supports globbing (not on Windows), also set <c>-f image2 -pattern_type glob</c>.</param>
        /// <param name="audioStreamCount">Number of audio streams of the input to map, 0 when it has no audio</param>
        /// <param name="imageStreamCount"></param>
        /// <returns></returns>
        public static VideoFilesConcatInput FromFilesSearch(string search, int imageStreamCount = 1, int audioStreamCount = 1)
        {
            var result = new VideoFilesConcatInput(search, imageStreamCount, audioStreamCount);
            return result;
        }



        readonly string _filesPath;
        /// <summary>
        /// 
        /// </summary>
        private VideoFilesConcatInput(string input, int imageCount = 1, int audioCount = 1, int subtitleCount = 0) : base(imageCount, audioCount, subtitleCount)
        {
            if (string.IsNullOrEmpty(input)) throw new ArgumentNullException(nameof(input));
            this._filesPath = input;
        }

        public override IEnumerable<string> GetAllArgs()
        {
            List<string> args =
            [
                .. GetFlagArgs(),
                .. GetOptionArgs(),
                .. GetAVStreamArgs(),
                "-i",
                _filesPath
            ];
            return args;
        }
    }
}
