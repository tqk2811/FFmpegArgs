namespace FFplayArgs
{
    /// <summary>
    /// Filter script files of one <see cref="FFplayRender"/>. The names are unique, the files only exist while ffplay is running.
    /// </summary>
    internal sealed class FilterScriptFiles
    {
        readonly object _lock = new object();
        readonly string? _videoFilter;
        readonly string? _audioFilter;
        int _users = 0;

        internal FilterScriptFiles(string? videoFilter, string? audioFilter)
        {
            _videoFilter = videoFilter;
            _audioFilter = audioFilter;
            string prefix = Path.Combine(Path.GetTempPath(), $"ffplay_{Guid.NewGuid():N}");
            if (videoFilter != null) VideoPath = $"{prefix}_vf.txt";
            if (audioFilter != null) AudioPath = $"{prefix}_af.txt";
        }

        internal string? VideoPath { get; }

        internal string? AudioPath { get; }

        /// <summary>
        /// Write the files, each call must be paired with <see cref="Release"/> (even if it throws)
        /// </summary>
        internal void Acquire()
        {
            lock (_lock)
            {
                // the same render can be executed several times at once
                if (_users++ > 0) return;
                if (VideoPath != null) File.WriteAllText(VideoPath, _videoFilter);
                if (AudioPath != null) File.WriteAllText(AudioPath, _audioFilter);
            }
        }

        /// <summary>
        /// Delete the files when nobody uses them anymore
        /// </summary>
        internal void Release()
        {
            lock (_lock)
            {
                if (--_users > 0) return;
                TryDelete(VideoPath);
                TryDelete(AudioPath);
            }
        }

        static void TryDelete(string? path)
        {
            if (path == null) return;
            try
            {
                File.Delete(path);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // a leftover temp file must not hide the result of ffplay
                Debug.WriteLine($"{ex.GetType().FullName}: {ex.Message}");
            }
        }
    }
}
