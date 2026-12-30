namespace FFmpegArgs.Inputs
{
    //https://stackoverflow.com/a/11175851/5034139
    /// <summary>
    /// 
    /// </summary>
    public class ImageFilesConcatInput : ImageInput
    {
        /// <summary>
        /// Use this method with formats that support file-level concatenation (MPEG-1, MPEG-2 PS, DV).<br></br>
        /// Do not use with MP4.
        /// </summary>
        /// <param name="files"></param>
        /// <param name="imageStreamCount"></param>
        /// <returns></returns>
        public static ImageFilesConcatInput ConcatProtocol(IEnumerable<string> files, int imageStreamCount = 1)
        {
            return new ImageFilesConcatInput($"concat:{string.Join("|", files)}", imageStreamCount);//filter
        }
        /// <summary>
        /// Use this method when you want to avoid a re-encode and your format does not support file-level concatenation <br></br>
        /// (most files used by general users do not support file-level concatenation).
        /// </summary>
        /// <param name="textFile"></param>
        /// <param name="safe"><see langword="true"/>: <c>-safe 1</c>, ffmpeg rejects the "unsafe" file names of the list, such as absolute paths.<br></br>
        /// <see langword="false"/> (default): <c>-safe 0</c>, any file name is accepted.</param>
        /// <param name="imageStreamCount"></param>
        /// <returns></returns>
        public static ImageFilesConcatInput ConcatDemuxer(string textFile, bool safe = false, int imageStreamCount = 1)
        {
            var result = new ImageFilesConcatInput(textFile, imageStreamCount);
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
        /// <param name="imageStreamCount"></param>
        /// <returns></returns>
        public static ImageFilesConcatInput FromFilesSearch(string search, int imageStreamCount = 1)
        {
            var result = new ImageFilesConcatInput(search, imageStreamCount);
            return result;
        }



        readonly string _filePath;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        /// <param name="imageStreamCount"></param>
        private ImageFilesConcatInput(string input, int imageStreamCount = 1) : base(imageStreamCount)
        {
            if (string.IsNullOrEmpty(input)) throw new ArgumentNullException(nameof(input));
            this._filePath = input;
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
