namespace FFmpegArgs.Executes
{
    /// <summary>
    /// 
    /// </summary>
    public class FFmpegRenderResult
    {
        // [fatal] is only there with -loglevel level+...
        const string LevelPrefix = "[fatal] ";
        const string OutputExistsPrefix = "File '";
        const string OutputExistsSuffix = "' already exists. Exiting.";

        internal List<string> _ErrorDatas { get; } = new List<string>();

        /// <summary>
        /// 
        /// </summary>
        public string Arguments { get; internal set; } = string.Empty;
        /// <summary>
        /// 
        /// </summary>
        public IReadOnlyList<string> ArgumentList { get; internal set; } = new string[0];
        /// <summary>
        /// 
        /// </summary>
        public int ExitCode { get; internal set; } = 0;
        /// <summary>
        /// 
        /// </summary>
        public IEnumerable<string> ErrorDatas { get { return _ErrorDatas; } }
        /// <summary>
        /// Throws when the exit code is not 0, or when ffmpeg did not render because an output file exists and -y is missing.<br></br>
        /// ffmpeg exits with 0 in the second case, only its message on stderr tells it.
        /// With -loglevel quiet or panic there is no such message: the case can not be detected then, and nothing is thrown.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="FFmpegRenderException">The exit code is not 0</exception>
        /// <exception cref="FFmpegOutputExistsException">The exit code is 0, but an output file exists and was not overwritten</exception>
        public FFmpegRenderResult EnsureSuccess()
        {
            if (ExitCode != 0) throw new FFmpegRenderException(ExitCode, ErrorDatas);
            string? existingFile = FindExistingOutputFile();
            if (existingFile != null) throw new FFmpegOutputExistsException(existingFile, ErrorDatas);
            return this;
        }

        private string? FindExistingOutputFile()
        {
            // ffmpeg exits right after this message, so it is near the end
            for (int i = _ErrorDatas.Count - 1; i >= 0; i--)
            {
                string line = _ErrorDatas[i];
                int start = line.StartsWith(LevelPrefix, StringComparison.Ordinal) ? LevelPrefix.Length : 0;
                int length = line.Length - start - OutputExistsPrefix.Length - OutputExistsSuffix.Length;
                if (length > 0
                    && string.CompareOrdinal(line, start, OutputExistsPrefix, 0, OutputExistsPrefix.Length) == 0
                    && line.EndsWith(OutputExistsSuffix, StringComparison.Ordinal))
                {
                    return line.Substring(start + OutputExistsPrefix.Length, length);
                }
            }
            return null;
        }
    }
}
