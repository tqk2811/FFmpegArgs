namespace FFplayArgs
{
    /// <summary>
    /// Result of a <see cref="FFplayRender"/> execution.
    /// </summary>
    public class FFplayRenderResult
    {
        readonly object _lock = new object();
        readonly List<string> _logDatas = new List<string>();

        /// <summary>
        /// Command line (escaped)
        /// </summary>
        public string Arguments { get; internal set; } = string.Empty;
        /// <summary>
        /// Empty if <see cref="FFplayRender"/> was built from a raw command line
        /// </summary>
        public IReadOnlyList<string> ArgumentList { get; internal set; } = new string[0];
        /// <summary>
        /// Note: ffplay can exit with 0 even if it could not play (ex: wrong filter), see <see cref="LogDatas"/>.
        /// </summary>
        public int ExitCode { get; internal set; } = 0;
        /// <summary>
        /// Captured stderr lines from ffplay (ffplay logs to stderr).
        /// </summary>
        public IReadOnlyList<string> LogDatas
        {
            get { lock (_lock) return _logDatas.ToArray(); }
        }

        /// <summary>
        /// Only checks <see cref="ExitCode"/>
        /// </summary>
        /// <returns></returns>
        /// <exception cref="FFplayRenderException"></exception>
        public FFplayRenderResult EnsureSuccess()
        {
            if (ExitCode != 0) throw new FFplayRenderException(ExitCode, LogDatas);
            return this;
        }

        internal void AddLog(string line)
        {
            lock (_lock) _logDatas.Add(line);
        }
    }
}
