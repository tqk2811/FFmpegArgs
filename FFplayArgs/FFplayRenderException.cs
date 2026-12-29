namespace FFplayArgs
{
    /// <summary>
    /// Thrown by <see cref="FFplayRenderResult.EnsureSuccess"/> when the exit code of ffplay is not 0.
    /// </summary>
    public class FFplayRenderException : Exception
    {
        /// <summary>
        ///
        /// </summary>
        public int ExitCode { get; }
        /// <summary>
        /// Captured stderr lines from ffplay
        /// </summary>
        public IReadOnlyList<string> LogDatas { get; }
        /// <summary>
        ///
        /// </summary>
        /// <param name="exitCode"></param>
        /// <param name="logDatas"></param>
        public FFplayRenderException(int exitCode, IReadOnlyList<string> logDatas)
            : base(FormattableString.Invariant($"ffplay exited with code {exitCode}: {logDatas?.LastOrDefault(x => !string.IsNullOrWhiteSpace(x))}"))
        {
            this.ExitCode = exitCode;
            this.LogDatas = logDatas ?? throw new ArgumentNullException(nameof(logDatas));
        }
    }
}
