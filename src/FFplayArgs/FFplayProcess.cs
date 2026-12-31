namespace FFplayArgs
{
    /// <summary>
    /// One running ffplay: collects stderr, copies the user stream to stdin, can be killed.
    /// Does not own the user stream.
    /// </summary>
    internal sealed class FFplayProcess : IDisposable
    {
        /// <summary>
        /// How long to wait, after ffplay exited, for a user stream which does not react to cancellation
        /// </summary>
        static readonly TimeSpan StdInStopTimeout = TimeSpan.FromSeconds(1);

        readonly Process _process;
        readonly Stream? _source;
        readonly TaskCompletionSource<object?> _exited = new TaskCompletionSource<object?>(TaskCreationOptions.RunContinuationsAsynchronously);
        readonly TaskCompletionSource<object?> _stdErrClosed = new TaskCompletionSource<object?>(TaskCreationOptions.RunContinuationsAsynchronously);
        // Never disposed: an abandoned copy task may still use it, and it holds no resource
        readonly CancellationTokenSource _stdInStop = new CancellationTokenSource();
        StreamWriter? _stdIn;
        Task _copyStdIn = Task.CompletedTask;
        volatile Exception? _sourceError;

        /// <summary>
        ///
        /// </summary>
        /// <param name="info"></param>
        /// <param name="source">Copied to stdin, null if stdin is not used</param>
        /// <param name="onLog">Called for each line of stderr</param>
        internal FFplayProcess(ProcessStartInfo info, Stream? source, Action<string> onLog)
        {
            _source = source;
            _process = new Process() { StartInfo = info, EnableRaisingEvents = true };
            _process.Exited += (s, e) => _exited.TrySetResult(null);
            _process.ErrorDataReceived += (s, e) =>
            {
                if (e.Data == null) _stdErrClosed.TrySetResult(null);
                else onLog(e.Data);
            };
        }

        internal int ExitCode => _process.ExitCode;

        /// <summary>
        ///
        /// </summary>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="Win32Exception">ffplay is not found or can not be executed</exception>
        internal void Start()
        {
            if (!_process.Start())
            {
                throw new InvalidOperationException("Failed to obtain the handle when starting a process. " +
                    "This could mean that the target executable doesn't exist or that execute permission is missing.");
            }
            _process.BeginErrorReadLine();
            if (_source != null)
            {
                _stdIn = _process.StandardInput;
                _copyStdIn = Task.Run(() => CopyStdInAsync(_source, _stdIn));
            }
        }

        /// <summary>
        /// Returns after ffplay exited and stderr was read to the end
        /// </summary>
        internal void WaitForExit()
        {
            _process.WaitForExit();
            _stdInStop.Cancel();
            _copyStdIn.Wait(StdInStopTimeout);
            ThrowIfSourceFailed();
        }

        /// <inheritdoc cref="WaitForExit"/>
        internal async Task WaitForExitAsync()
        {
            await _exited.Task.ConfigureAwait(false);
            await _stdErrClosed.Task.ConfigureAwait(false);
            _stdInStop.Cancel();
            await Task.WhenAny(_copyStdIn, Task.Delay(StdInStopTimeout)).ConfigureAwait(false);
            ThrowIfSourceFailed();
        }

        internal void Kill()
        {
            try
            {
#if NET5_0_OR_GREATER
                // ffplay in PATH may be a shim (scoop, chocolatey) which starts the real one
                _process.Kill(true);
#else
                _process.Kill();
#endif
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is Win32Exception || ex is AggregateException)
            {
                // already exited
                Debug.WriteLine($"{ex.GetType().FullName}: {ex.Message}");
            }
        }

        /// <summary>
        /// Runs beside the wait for exit: ffplay can be closed by the user at any time, even while the source has no data.
        /// </summary>
        async Task CopyStdInAsync(Stream source, StreamWriter stdIn)
        {
            byte[] buffer = new byte[81920];
            try
            {
                while (true)
                {
                    int count;
                    try
                    {
                        count = await source.ReadAsync(buffer, 0, buffer.Length, _stdInStop.Token).ConfigureAwait(false);
                    }
                    catch (Exception ex)
                    {
                        if (!_stdInStop.IsCancellationRequested)
                        {
                            _sourceError = ex;
                            Kill();
                        }
                        return;
                    }
                    if (count == 0) return;

                    try
                    {
                        await stdIn.BaseStream.WriteAsync(buffer, 0, count, _stdInStop.Token).ConfigureAwait(false);
                        await stdIn.BaseStream.FlushAsync(_stdInStop.Token).ConfigureAwait(false);
                    }
                    catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException || ex is OperationCanceledException)
                    {
                        return;// broken pipe: ffplay does not read anymore
                    }
                }
            }
            finally
            {
                CloseStdIn(stdIn);
            }
        }

        static void CloseStdIn(StreamWriter stdIn)
        {
            try
            {
                stdIn.Dispose();
            }
            catch (Exception ex) when (ex is IOException || ex is ObjectDisposedException)
            {
                // broken pipe
                Debug.WriteLine($"{ex.GetType().FullName}: {ex.Message}");
            }
        }

        void ThrowIfSourceFailed()
        {
            Exception? error = _sourceError;
            if (error != null) ExceptionDispatchInfo.Capture(error).Throw();
        }

        public void Dispose()
        {
            if (_stdIn != null) CloseStdIn(_stdIn);
            _process.Dispose();
        }
    }
}
