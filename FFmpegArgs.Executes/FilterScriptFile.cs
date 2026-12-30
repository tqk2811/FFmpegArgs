namespace FFmpegArgs.Executes
{
    /// <summary>
    /// Filter script file of one <see cref="FFmpegRender"/>: written right before ffmpeg starts.<br></br>
    /// Without a name chosen by the user it has a unique name in the temp directory and is deleted after ffmpeg exits.
    /// </summary>
    internal sealed class FilterScriptFile
    {
        readonly object _lock = new object();
        readonly string _content;
        readonly bool _isTemporary;
        int _users = 0;
        string? _writtenPath;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="content"></param>
        /// <param name="name">Name relative to the working directory of ffmpeg (or a full path) of a file to keep, null for a temporary file</param>
        internal FilterScriptFile(string content, string? name)
        {
            _content = content;
            _isTemporary = name is null;
            Name = name ?? Path.Combine(Path.GetTempPath(), $"ffmpeg_{Guid.NewGuid():N}.txt");
        }

        /// <summary>
        /// Value of -/filter_complex
        /// </summary>
        internal string Name { get; }

        /// <summary>
        /// Writes the file. Each call must be paired with <see cref="Release"/>, even if it throws.
        /// </summary>
        internal void Acquire(string workingDirectory)
        {
            lock (_lock)
            {
                // The same render can be executed several times at once.
                if (_users++ > 0 && _writtenPath != null) return;
                string path = Path.Combine(workingDirectory, Name);
                File.WriteAllText(path, _content);
                _writtenPath = path;
            }
        }

        /// <summary>
        /// Deletes the temporary file when nobody uses it any more.
        /// </summary>
        internal void Release()
        {
            lock (_lock)
            {
                if (--_users > 0) return;
                _writtenPath = null;
                if (!_isTemporary) return;
                try
                {
                    File.Delete(Name);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    // A leftover temp file must not hide the result of ffmpeg.
                    Debug.WriteLine($"{ex.GetType().FullName}: {ex.Message}");
                }
            }
        }
    }
}
