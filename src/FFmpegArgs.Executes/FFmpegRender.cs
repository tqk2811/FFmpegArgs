namespace FFmpegArgs.Executes
{
    /// <summary>
    /// 
    /// </summary>
    public class FFmpegRender
    {
        const string NoStdInFlag = "-nostdin";
        const string StdInFlag = "-stdin";

        /// <summary>
        /// 
        /// </summary>
        public event Action<RenderProgress>? OnEncodingProgress;

        /// <summary>
        /// 
        /// </summary>
        public FFmpegRenderConfig Config { get; }

        public string Arguments { get; }
        /// <summary>
        /// 
        /// </summary>
        public IReadOnlyList<string> ArgumentsList { get; }


        private Stream? StdIn { get; set; }
        private Stream? StdOut { get; set; }
        private bool _isFromFFmpegArgs = false;
        private FilterScriptFile? _filterScript;

        private FFmpegRender(FFmpegRenderConfig config, IReadOnlyList<string> argumentList)
        {
            this.Config = config;
            this.ArgumentsList = argumentList;
            this.Arguments = string.Empty;
        }
        private FFmpegRender(FFmpegRenderConfig config, string arguments)
        {
            this.Config = config;
            this.ArgumentsList = new string[0];
            this.Arguments = arguments;
        }


        private Process BuildProcess(FFmpegRenderResult renderResult, Action<RenderProgress>? onEncodingProgress)
        {
            ProcessStartInfo info = new ProcessStartInfo(this.Config.FFmpegBinaryPath)
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardOutput = this.StdOut != null,
                RedirectStandardInput = this.StdIn != null,
                RedirectStandardError = true,
                StandardErrorEncoding = Encoding.UTF8,
                WorkingDirectory = this.Config.WorkingDirectory
            };
            if (ArgumentsList.Any())
            {
                IEnumerable<string> argumentsList = this.StdIn is null ? WithNoStdIn(this.ArgumentsList) : this.ArgumentsList;
#if NET5_0_OR_GREATER
                foreach (var item in argumentsList)
                {
                    info.ArgumentList.Add(item);
                }
                renderResult.ArgumentList = info.ArgumentList;
#else
                string arguments = CommandLineEscaper.Join(argumentsList);
                info.Arguments = arguments;
                renderResult.Arguments = arguments;
#endif
            }
            else
            {
                string arguments = this.StdIn is null ? WithNoStdIn(this.Arguments) : this.Arguments;
                info.Arguments = arguments;
                renderResult.Arguments = arguments;
            }
            Process process = new Process();
            process.ErrorDataReceived += (s, e) =>
            {
                RenderProgress? progress = RenderProgress.FromProgressString(e?.Data);
                if (progress is not null)
                {
                    OnEncodingProgress?.Invoke(progress);
                    onEncodingProgress?.Invoke(progress);
                }
                else
                {
                    renderResult._ErrorDatas.Add(e?.Data ?? string.Empty);
                }
            };
            process.StartInfo = info;
            return process;
        }

        /// <summary>
        /// Without a stream for stdin ffmpeg inherits the stdin of this process, and would wait there for an answer
        /// when the output file exists and -y is missing. First, so that a -stdin of the user still wins.
        /// </summary>
        private static IEnumerable<string> WithNoStdIn(IEnumerable<string> arguments)
            => arguments.Any(IsStdInFlag) ? arguments : arguments.Prepend(NoStdInFlag);

        /// <inheritdoc cref="WithNoStdIn(IEnumerable{string})"/>
        private static string WithNoStdIn(string arguments)
            => arguments.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Any(IsStdInFlag) ? arguments : $"{NoStdInFlag} {arguments}";

        private static bool IsStdInFlag(string argument)
            => string.Equals(argument, NoStdInFlag, StringComparison.Ordinal) || string.Equals(argument, StdInFlag, StringComparison.Ordinal);



        #region SetPipe
        /// <summary>
        /// Set pipe input
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="ArgumentNullException"></exception>
        public FFmpegRender WithStdInStream(Stream stream)
        {
            if (this.StdIn != null)
                throw new InvalidOperationException("StdIn Stream was setted");

            if (this._isFromFFmpegArgs)
                throw new InvalidOperationException($"Not allow set pipe to {nameof(FFmpegRender)} build from {nameof(IFFmpegArg)}");

            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            if (!stream.CanRead)
                throw new InvalidOperationException("input stream.CanRead is required");

            this.StdIn = stream;

            return this;
        }


        /// <summary>
        /// Set pipe output
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="ArgumentNullException"></exception>
        public FFmpegRender WithStdOutStream(Stream stream)
        {
            if (this.StdOut != null)
                throw new InvalidOperationException("StdOut Stream was setted");

            if (this._isFromFFmpegArgs)
                throw new InvalidOperationException($"Not allow set pipe to {nameof(FFmpegRender)} build from {nameof(IFFmpegArg)}");

            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            if (!stream.CanWrite)
                throw new InvalidOperationException("input stream.CanWrite is required");

            this.StdOut = stream;

            return this;
        }
        #endregion



        #region Execute

        /// <summary>
        /// 
        /// </summary>
        /// <param name="onEncodingProgress">Called for the progress of this run only</param>
        /// <param name="token">Trigger kill process</param>
        /// <returns></returns>
        /// <exception cref="OperationCanceledException"><paramref name="token"/> was canceled, ffmpeg was killed</exception>
        /// <exception cref="ArgumentNullException"></exception>
        public FFmpegRenderResult Execute(Action<RenderProgress> onEncodingProgress, CancellationToken token = default)
        {
            if (onEncodingProgress is null) throw new ArgumentNullException(nameof(onEncodingProgress));
            return this.ExecuteCore(onEncodingProgress, token);
        }

        /// <summary>
        /// Run ffmpeg until it exits.<br></br>
        /// -nostdin is added when no stream is set for stdin: ffmpeg does not overwrite an existing output file without -y,
        /// and exits with code 0 in that case. <see cref="FFmpegRenderResult.EnsureSuccess"/> detects it.
        /// </summary>
        /// <param name="token">Trigger kill process</param>
        /// <returns></returns>
        /// <exception cref="OperationCanceledException"><paramref name="token"/> was canceled, ffmpeg was killed</exception>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public FFmpegRenderResult Execute(CancellationToken token = default) => this.ExecuteCore(null, token);

        private FFmpegRenderResult ExecuteCore(Action<RenderProgress>? onEncodingProgress, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            FFmpegRenderResult renderResult = new FFmpegRenderResult();
            try
            {
                this._filterScript?.Acquire(this.Config.WorkingDirectory);
                using Process process = this.BuildProcess(renderResult, onEncodingProgress);
                if (!process.Start())
                {
                    throw new InvalidOperationException("Failed to obtain the handle when starting a process. " +
                        "This could mean that the target executable doesn't exist or that execute permission is missing.");
                }
                new ProcessPipeRunner(process, this.StdIn, this.StdOut, token).Run();
                renderResult.ExitCode = process.ExitCode;
                return renderResult;
            }
            finally
            {
                this._filterScript?.Release();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="onEncodingProgress">Called for the progress of this run only</param>
        /// <param name="token">Trigger kill process</param>
        /// <returns></returns>
        /// <exception cref="OperationCanceledException"><paramref name="token"/> was canceled, ffmpeg was killed</exception>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public Task<FFmpegRenderResult> ExecuteAsync(Action<RenderProgress> onEncodingProgress, CancellationToken token = default)
        {
            if (onEncodingProgress is null) throw new ArgumentNullException(nameof(onEncodingProgress));
            return this.ExecuteCoreAsync(onEncodingProgress, token);
        }

        /// <summary>
        /// Run ffmpeg until it exits.<br></br>
        /// -nostdin is added when no stream is set for stdin: ffmpeg does not overwrite an existing output file without -y,
        /// and exits with code 0 in that case. <see cref="FFmpegRenderResult.EnsureSuccess"/> detects it.
        /// </summary>
        /// <param name="token">Trigger kill process</param>
        /// <returns></returns>
        /// <exception cref="OperationCanceledException"><paramref name="token"/> was canceled, ffmpeg was killed</exception>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public Task<FFmpegRenderResult> ExecuteAsync(CancellationToken token = default) => this.ExecuteCoreAsync(null, token);

        private async Task<FFmpegRenderResult> ExecuteCoreAsync(Action<RenderProgress>? onEncodingProgress, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            FFmpegRenderResult renderResult = new FFmpegRenderResult();
            try
            {
                this._filterScript?.Acquire(this.Config.WorkingDirectory);
                using Process process = this.BuildProcess(renderResult, onEncodingProgress);
                if (!process.Start())
                {
                    throw new InvalidOperationException("Failed to obtain the handle when starting a process. " +
                        "This could mean that the target executable doesn't exist or that execute permission is missing.");
                }
                await new ProcessPipeRunner(process, this.StdIn, this.StdOut, token).RunAsync().ConfigureAwait(false);
                renderResult.ExitCode = process.ExitCode;
                return renderResult;
            }
            finally
            {
                this._filterScript?.Release();
            }
        }

        #endregion



        #region Build

        /// <summary>
        /// Length of the command line that .NET builds: "binary" arguments
        /// </summary>
        private static int GetCommandLineLength(FFmpegRenderConfig config, string arguments)
            => config.FFmpegBinaryPath.Length + 3 + arguments.Length;

        private static bool IsTooLong(FFmpegRenderConfig config, string arguments)
            => config.ArgumentsMaxLength > 0 && GetCommandLineLength(config, arguments) > config.ArgumentsMaxLength;

        private static void ThrowIfTooLong(FFmpegRenderConfig config, string arguments)
        {
            if (IsTooLong(config, arguments))
                throw new ProcessArgumentOutOfRangeException(
                    FormattableString.Invariant($"ffmpeg command line too long: {GetCommandLineLength(config, arguments)} > {config.ArgumentsMaxLength}"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ffmpegArg"></param>
        /// <param name="config"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ProcessArgumentOutOfRangeException"></exception>
        public static FFmpegRender FromArguments(IFFmpegArg ffmpegArg, Action<FFmpegRenderConfig> config)
        {
            if (ffmpegArg == null) throw new ArgumentNullException(nameof(ffmpegArg));
            if (config == null) throw new ArgumentNullException(nameof(config));
            FFmpegRenderConfig buildConfig = new FFmpegRenderConfig();
            config.Invoke(buildConfig);
            return FromArguments(ffmpegArg, buildConfig);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ffmpegArg"></param>
        /// <param name="config"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ProcessArgumentOutOfRangeException"></exception>
        public static FFmpegRender FromArguments(IFFmpegArg ffmpegArg, FFmpegRenderConfig config)
        {
            if (ffmpegArg == null) throw new ArgumentNullException(nameof(ffmpegArg));
            if (config == null) throw new ArgumentNullException(nameof(config));
            Stream? stdIn = ffmpegArg.Inputs.FirstOrDefault(x => x.PipeStream != null)?.PipeStream;
            string JoinArguments(IEnumerable<string> x) => CommandLineEscaper.Join(stdIn is null ? WithNoStdIn(x) : x);

            string[] args = ffmpegArg.GetFullCommandline(config.IsUseFilterChain).ToArray();
            FilterScriptFile? filterScript = null;
            if (config.IsForceUseScript || IsTooLong(config, JoinArguments(args)))
            {
                string scripts = ffmpegArg.FilterGraph.GetFiltersArgs(true, config.IsUseFilterChain);
                if (!string.IsNullOrWhiteSpace(scripts))
                {
                    filterScript = new FilterScriptFile(scripts, config.FilterScriptName);
                    args = ffmpegArg.GetFullCommandlineWithFilterScript(filterScript.Name).ToArray();
                }
                ThrowIfTooLong(config, JoinArguments(args));
            }
            FFmpegRender ffmpegBuild = new FFmpegRender(config, args);
            ffmpegBuild._isFromFFmpegArgs = true;
            ffmpegBuild._filterScript = filterScript;
            ffmpegBuild.StdIn = stdIn;
            ffmpegBuild.StdOut = ffmpegArg.Outputs.FirstOrDefault(x => x.PipeStream != null)?.PipeStream;
            return ffmpegBuild;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="commands"></param>
        /// <param name="config"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ProcessArgumentOutOfRangeException"></exception>
        public static FFmpegRender FromArguments(string commands, FFmpegRenderConfig config)
        {
            if (string.IsNullOrWhiteSpace(commands)) throw new ArgumentNullException(nameof(commands));
            if (config == null) throw new ArgumentNullException(nameof(config));
            ThrowIfTooLong(config, WithNoStdIn(commands));
            return new FFmpegRender(config, commands);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="commands"></param>
        /// <param name="config"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ProcessArgumentOutOfRangeException"></exception>
        public static FFmpegRender FromArguments(string commands, Action<FFmpegRenderConfig> config)
        {
            if (string.IsNullOrWhiteSpace(commands)) throw new ArgumentNullException(nameof(commands));
            if (config == null) throw new ArgumentNullException(nameof(config));
            FFmpegRenderConfig buildConfig = new FFmpegRenderConfig();
            config.Invoke(buildConfig);
            return FromArguments(commands, buildConfig);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="config"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ProcessArgumentOutOfRangeException"></exception>
        public static FFmpegRender FromArgumentsList(FFmpegRenderConfig config, params string[] args)
        {
            if (args is null || args.Length == 0 || args.Any(x => x is null)) throw new ArgumentNullException(nameof(args));
            if (config is null) throw new ArgumentNullException(nameof(config));
            ThrowIfTooLong(config, CommandLineEscaper.Join(WithNoStdIn(args)));
            return new FFmpegRender(config, args);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="config"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public static FFmpegRender FromArgumentsList(FFmpegRenderConfig config, IEnumerable<string> args)
            => FromArgumentsList(config, args.ToArray());

        /// <summary>
        /// 
        /// </summary>
        /// <param name="config"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ProcessArgumentOutOfRangeException"></exception>
        public static FFmpegRender FromArgumentsList(Action<FFmpegRenderConfig> config, params string[] args)
        {
            if (config is null) throw new ArgumentNullException(nameof(config));
            FFmpegRenderConfig buildConfig = new FFmpegRenderConfig();
            config.Invoke(buildConfig);
            return FromArgumentsList(buildConfig, args);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="config"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public static FFmpegRender FromArgumentsList(Action<FFmpegRenderConfig> config, IEnumerable<string> args)
            => FromArgumentsList(config, args.ToArray());
        #endregion
    }
}
