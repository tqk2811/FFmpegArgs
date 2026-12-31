namespace FFmpegArgs.Executes.Exceptions
{
    /// <summary>
    /// Thrown by <see cref="FFmpegRenderResult.EnsureSuccess"/> when the exit code of ffmpeg is not 0.
    /// </summary>
    public class FFmpegRenderException : Exception
    {
        const int MessageLineCount = 5;

        /// <summary>
        /// 
        /// </summary>
        public int ExitCode { get; }
        /// <summary>
        /// Lines of stderr, as in <see cref="FFmpegRenderResult.ErrorDatas"/>
        /// </summary>
        public IEnumerable<string> ErrorDatas { get; }
        /// <summary>
        /// The message contains the exit code and the last lines of <paramref name="errorDatas"/>
        /// </summary>
        /// <param name="exitCode"></param>
        /// <param name="errorDatas">Lines of stderr</param>
        /// <exception cref="ArgumentNullException"></exception>
        public FFmpegRenderException(int exitCode, IEnumerable<string> errorDatas) : base(BuildMessage(exitCode, errorDatas))
        {
            this.ExitCode = exitCode;
            this.ErrorDatas = errorDatas;
        }

        private static string BuildMessage(int exitCode, IEnumerable<string> errorDatas)
        {
            if (errorDatas is null) throw new ArgumentNullException(nameof(errorDatas));
            string[] lines = errorDatas.Where(x => !string.IsNullOrWhiteSpace(x)).ToArray();
            return string.Join(
                Environment.NewLine,
                lines.Skip(lines.Length - MessageLineCount).Prepend(FormattableString.Invariant($"ffmpeg exited with code {exitCode}")));
        }
    }
}
