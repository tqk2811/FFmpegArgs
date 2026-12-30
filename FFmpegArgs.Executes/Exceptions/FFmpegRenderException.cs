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
        /// 
        /// </summary>
        public IEnumerable<string> OutputDatas { get; }
        /// <summary>
        /// The message contains the exit code and the last lines of <paramref name="outputData"/>
        /// </summary>
        /// <param name="exitCode"></param>
        /// <param name="outputData">Lines of stderr</param>
        /// <exception cref="ArgumentNullException"></exception>
        public FFmpegRenderException(int exitCode, IEnumerable<string> outputData) : base(BuildMessage(exitCode, outputData))
        {
            this.ExitCode = exitCode;
            this.OutputDatas = outputData;
        }

        private static string BuildMessage(int exitCode, IEnumerable<string> outputData)
        {
            if (outputData is null) throw new ArgumentNullException(nameof(outputData));
            string[] lines = outputData.Where(x => !string.IsNullOrWhiteSpace(x)).ToArray();
            return string.Join(
                Environment.NewLine,
                lines.Skip(lines.Length - MessageLineCount).Prepend(FormattableString.Invariant($"ffmpeg exited with code {exitCode}")));
        }
    }
}
