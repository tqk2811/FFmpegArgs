namespace FFmpegArgs.Executes.Exceptions
{
    /// <summary>
    /// Thrown by <see cref="FFmpegRenderResult.EnsureSuccess"/> when ffmpeg did not render because an output file exists and -y is missing.<br></br>
    /// ffmpeg exits with 0 in that case, so <see cref="FFmpegRenderException.ExitCode"/> is 0.<br></br>
    /// With several outputs, ffmpeg may leave empty files for the outputs before the existing one.
    /// </summary>
    public class FFmpegOutputExistsException : FFmpegRenderException
    {
        /// <summary>
        /// The existing output file, as it was given to ffmpeg
        /// </summary>
        public string FilePath { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath">The existing output file</param>
        /// <param name="errorDatas">Lines of stderr</param>
        /// <exception cref="ArgumentNullException"></exception>
        public FFmpegOutputExistsException(string filePath, IEnumerable<string> errorDatas) : base(BuildMessage(filePath), 0, errorDatas)
        {
            this.FilePath = filePath;
        }

        private static string BuildMessage(string filePath)
        {
            if (string.IsNullOrEmpty(filePath)) throw new ArgumentNullException(nameof(filePath));
            return $"ffmpeg did not render, because the output file '{filePath}' already exists. "
                + "To overwrite it, use new FFmpegArg(overWriteOutput: true), OverWriteOutput() or the option -y.";
        }
    }
}
