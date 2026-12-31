using System.Runtime.ExceptionServices;

namespace FFmpegArgs.Executes
{
    /// <summary>
    /// Runs one started ffmpeg process to its end while pumping stdin and stdout concurrently.<br></br>
    /// The process has always exited when <see cref="Run"/>/<see cref="RunAsync"/> returns or throws.<br></br>
    /// Owns neither the process nor the user's streams. Use an instance only once.
    /// </summary>
    internal sealed class ProcessPipeRunner
    {
        const int BufferSize = 81920;

        /// <summary>
        /// How long to wait, after ffmpeg has exited, for a pending read of the user's source stream.
        /// </summary>
        static readonly TimeSpan _sourceReadGracePeriod = TimeSpan.FromMilliseconds(500);

        readonly Process _process;
        readonly Stream? _source;
        readonly Stream? _destination;
        readonly CancellationToken _token;

        ExceptionDispatchInfo? _failure;
        volatile bool _isProcessExited;
        /// <summary>
        /// Cancellation cut off a copy: the result is incomplete, even if ffmpeg managed to exit with code 0.
        /// </summary>
        volatile bool _isCopyCanceled;

        internal ProcessPipeRunner(Process process, Stream? source, Stream? destination, CancellationToken token)
        {
            _process = process;
            _source = source;
            _destination = destination;
            _token = token;
        }

        /// <exception cref="OperationCanceledException">The token was canceled before ffmpeg finished</exception>
        internal void Run()
        {
            using CancellationTokenRegistration registration = _token.Register(KillProcess);
            try
            {
                _process.BeginErrorReadLine();
                Thread? stdInThread = null;
                if (_source != null)
                {
                    Stream stdIn = _process.StandardInput.BaseStream;
                    // Not a pool thread: it stays blocked for as long as the source blocks.
                    stdInThread = new Thread(() => PumpStdIn(_source, stdIn))
                    {
                        IsBackground = true,
                        Name = "ffmpeg stdin"
                    };
                    stdInThread.Start();
                }
                if (_destination != null)
                    PumpStdOut(_process.StandardOutput.BaseStream, _destination);

                _process.WaitForExit();
                _isProcessExited = true;
                if (stdInThread != null && !stdInThread.Join(_sourceReadGracePeriod))
                    CloseStdIn(_process.StandardInput.BaseStream);
            }
            catch
            {
                KillProcess();
                _process.WaitForExit();
                throw;
            }
            ThrowIfUnfinished();
        }

        /// <inheritdoc cref="Run"/>
        internal async Task RunAsync()
        {
#if !NET5_0_OR_GREATER
            // The Exited event does not wait for the end of stderr: the last line is followed by null.
            TaskCompletionSource<object?> exited = new TaskCompletionSource<object?>(TaskCreationOptions.RunContinuationsAsynchronously);
            TaskCompletionSource<object?> stdErrClosed = new TaskCompletionSource<object?>(TaskCreationOptions.RunContinuationsAsynchronously);
            _process.ErrorDataReceived += (s, e) => { if (e.Data is null) stdErrClosed.TrySetResult(null); };
            _process.Exited += (s, e) => exited.TrySetResult(null);
            _process.EnableRaisingEvents = true;// also raises Exited when the process has exited already
#endif
            using CancellationTokenRegistration registration = _token.Register(KillProcess);
            using CancellationTokenSource sourceCancellation = CancellationTokenSource.CreateLinkedTokenSource(_token);
            try
            {
                _process.BeginErrorReadLine();
                // Task.Run: a user stream may complete (or block) synchronously and must not hold up the other pump.
                Task? stdInTask = null;
                if (_source != null)
                {
                    Stream stdIn = _process.StandardInput.BaseStream;
                    CancellationToken sourceToken = sourceCancellation.Token;
                    stdInTask = Task.Run(() => PumpStdInAsync(_source, stdIn, sourceToken));
                }
                if (_destination != null)
                {
                    Stream stdOut = _process.StandardOutput.BaseStream;
                    await Task.Run(() => PumpStdOutAsync(stdOut, _destination)).ConfigureAwait(false);
                }

#if NET5_0_OR_GREATER
                await _process.WaitForExitAsync().ConfigureAwait(false);
#else
                await exited.Task.ConfigureAwait(false);
                await stdErrClosed.Task.ConfigureAwait(false);
#endif
                // On Windows a killed process already has an exit code, which is all that WaitForExitAsync looks at, while the system
                // still closes its files. This waits for the process itself: a few ms at most.
                _process.WaitForExit();
                _isProcessExited = true;
                if (stdInTask != null)
                {
                    sourceCancellation.Cancel();
                    if (await Task.WhenAny(stdInTask, Task.Delay(_sourceReadGracePeriod)).ConfigureAwait(false) != stdInTask)
                        CloseStdIn(_process.StandardInput.BaseStream);
                }
            }
            catch
            {
                KillProcess();
                _process.WaitForExit();
                throw;
            }
            ThrowIfUnfinished();
        }

        private void ThrowIfUnfinished()
        {
            _failure?.Throw();
            // A render that finished in spite of a late cancellation keeps its result.
            if (_token.IsCancellationRequested && (_isCopyCanceled || _process.ExitCode != 0))
                throw new OperationCanceledException(_token);
        }

        #region StdIn
        private void PumpStdIn(Stream source, Stream stdIn)
        {
            try
            {
                byte[] buffer = new byte[BufferSize];
                while (!_isProcessExited)
                {
                    int count;
                    try
                    {
                        count = source.Read(buffer, 0, buffer.Length);
                    }
                    catch (Exception ex)
                    {
                        OnSourceFailed(ex);
                        return;
                    }
                    if (count <= 0) return;

                    try
                    {
                        stdIn.Write(buffer, 0, count);
                    }
                    catch (Exception ex) when (IsClosedPipe(ex))
                    {
                        // ffmpeg needs no more input (-frames:v, -t...) or failed: its exit code and stderr tell which.
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                Fail(ex);
            }
            finally
            {
                CloseStdIn(stdIn);
            }
        }

        private async Task PumpStdInAsync(Stream source, Stream stdIn, CancellationToken token)
        {
            try
            {
                byte[] buffer = new byte[BufferSize];
                while (!_isProcessExited)
                {
                    int count;
                    try
                    {
                        count = await source.ReadAsync(buffer, 0, buffer.Length, token).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException) when (token.IsCancellationRequested)
                    {
                        OnStdInCopyCanceled();
                        return;
                    }
                    catch (Exception ex)
                    {
                        OnSourceFailed(ex);
                        return;
                    }
                    if (count <= 0) return;

                    try
                    {
                        await stdIn.WriteAsync(buffer, 0, count, token).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException) when (token.IsCancellationRequested)
                    {
                        OnStdInCopyCanceled();
                        return;
                    }
                    catch (Exception ex) when (IsClosedPipe(ex))
                    {
                        // ffmpeg needs no more input (-frames:v, -t...) or failed: its exit code and stderr tell which.
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                Fail(ex);
            }
            finally
            {
                CloseStdIn(stdIn);
            }
        }

        private void OnSourceFailed(Exception exception)
        {
            // The result of a process that exited by itself matters more than a source nobody reads any more.
            if (_isProcessExited && !_token.IsCancellationRequested) return;
            Fail(exception);
        }

        /// <summary>
        /// The copy is also stopped when ffmpeg has exited and needs no more input: that is not a cancellation.
        /// </summary>
        private void OnStdInCopyCanceled()
        {
            if (!_isProcessExited) _isCopyCanceled = true;
        }

        private static bool IsClosedPipe(Exception exception)
            => exception is IOException || exception is ObjectDisposedException;

        private static void CloseStdIn(Stream stdIn)
        {
            try
            {
                stdIn.Dispose();
            }
            catch (Exception ex) when (IsClosedPipe(ex))
            {
                // Dispose may flush into a pipe that ffmpeg has closed already.
            }
        }
        #endregion

        #region StdOut
        private void PumpStdOut(Stream stdOut, Stream destination)
        {
            try
            {
                stdOut.CopyTo(destination, BufferSize);
            }
            catch (Exception ex)
            {
                Fail(ex);
            }
        }

        private async Task PumpStdOutAsync(Stream stdOut, Stream destination)
        {
            try
            {
                await stdOut.CopyToAsync(destination, BufferSize, _token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (_token.IsCancellationRequested)
            {
                _isCopyCanceled = true;
            }
            catch (Exception ex)
            {
                Fail(ex);
            }
        }
        #endregion

        /// <summary>
        /// Keeps the first failure and stops the process: that also ends the other pump.
        /// </summary>
        private void Fail(Exception exception)
        {
            // A stream of the user that fails because of the cancellation is not a failure of its own.
            if (_token.IsCancellationRequested) _isCopyCanceled = true;
            else Interlocked.CompareExchange(ref _failure, ExceptionDispatchInfo.Capture(exception), null);
            KillProcess();
        }

        private void KillProcess()
        {
            try
            {
#if NET5_0_OR_GREATER
                // ffmpeg may be started by a wrapper (.cmd, shim): it would go on, and keep stderr open.
                _process.Kill(true);
#else
                _process.Kill();
#endif
            }
            catch (Exception ex)
            {
                // It has exited already.
                Debug.WriteLine($"{ex.GetType().FullName}: {ex.Message}");
            }
        }
    }
}
