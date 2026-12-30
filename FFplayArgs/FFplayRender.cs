namespace FFplayArgs
{
    /// <summary>
    /// Runs ffplay built from an <see cref="FFplayArg"/> or raw arguments.
    /// </summary>
    public class FFplayRender
    {
        readonly bool _isFromFFplayArg = false;
        readonly FilterScriptFiles? _filterScripts;
        Stream? _stdIn;

        /// <summary>
        ///
        /// </summary>
        public FFplayRenderConfig Config { get; }

        /// <summary>
        /// Command line (escaped)
        /// </summary>
        public string Arguments { get; }
        /// <summary>
        /// Empty if built from a raw command line
        /// </summary>
        public IReadOnlyList<string> ArgumentsList { get; }

        private FFplayRender(FFplayRenderConfig config, IReadOnlyList<string> argumentList)
        {
            this.Config = config;
            this.ArgumentsList = argumentList;
            this.Arguments = ProcessArgumentEscaper.Join(argumentList);
            ThrowIfTooLong(config, this.Arguments);
        }
        private FFplayRender(FFplayRenderConfig config, IReadOnlyList<string> argumentList, Stream? stdIn, FilterScriptFiles? filterScripts)
            : this(config, argumentList)
        {
            this._isFromFFplayArg = true;
            this._stdIn = stdIn;
            this._filterScripts = filterScripts;
        }
        private FFplayRender(FFplayRenderConfig config, string arguments)
        {
            this.Config = config;
            this.ArgumentsList = new string[0];
            this.Arguments = arguments;
            ThrowIfTooLong(config, arguments);
        }

        /// <summary>
        /// Length of the command line that .NET builds: "binary" arguments
        /// </summary>
        static int GetCommandLineLength(FFplayRenderConfig config, string arguments)
            => config.FFplayBinaryPath.Length + 3 + arguments.Length;

        static bool IsTooLong(FFplayRenderConfig config, string arguments)
            => config.ArgumentsMaxLength > 0 && GetCommandLineLength(config, arguments) > config.ArgumentsMaxLength;

        static void ThrowIfTooLong(FFplayRenderConfig config, string arguments)
        {
            if (IsTooLong(config, arguments))
                throw new ProcessArgumentOutOfRangeException(
                    FormattableString.Invariant($"ffplay command line too long: {GetCommandLineLength(config, arguments)} > {config.ArgumentsMaxLength}"));
        }

        private ProcessStartInfo BuildStartInfo()
        {
            ProcessStartInfo info = new ProcessStartInfo(this.Config.FFplayBinaryPath)
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardInput = this._stdIn != null,
                RedirectStandardError = true,
                StandardErrorEncoding = Encoding.UTF8,
                WorkingDirectory = this.Config.WorkingDirectory
            };
#if NET5_0_OR_GREATER
            if (this.ArgumentsList.Count > 0)
            {
                foreach (string item in this.ArgumentsList) info.ArgumentList.Add(item);
            }
            else info.Arguments = this.Arguments;
#else
            info.Arguments = this.Arguments;
#endif
            foreach (KeyValuePair<string, string?> item in this.Config.EnvironmentVariables)
            {
                if (item.Value == null) info.Environment.Remove(item.Key);
                else info.Environment[item.Key] = item.Value;
            }
            return info;
        }



        #region SetPipe
        /// <summary>
        /// Set pipe input. The stream is not disposed.
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="ArgumentNullException"></exception>
        public FFplayRender WithStdInStream(Stream stream)
        {
            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            if (this._isFromFFplayArg)
                throw new InvalidOperationException($"Not allow set pipe to {nameof(FFplayRender)} build from {nameof(FFplayArg)}");

            if (this._stdIn != null)
                throw new InvalidOperationException("StdIn Stream was setted");

            if (!stream.CanRead)
                throw new InvalidOperationException("input stream.CanRead is required");

            this._stdIn = stream;

            return this;
        }
        #endregion



        #region Execute

        /// <summary>
        /// Run ffplay until it exits (window closed, or end of input with -autoexit).
        /// </summary>
        /// <param name="token">Trigger kill process</param>
        /// <returns></returns>
        /// <exception cref="OperationCanceledException"><paramref name="token"/> was canceled, ffplay was killed</exception>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="Win32Exception">ffplay is not found or can not be executed</exception>
        public FFplayRenderResult Execute(CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            FFplayRenderResult renderResult = NewResult();
            try
            {
                this._filterScripts?.Acquire();
                using FFplayProcess process = new FFplayProcess(BuildStartInfo(), this._stdIn, renderResult.AddLog);
                process.Start();
                using (token.Register(process.Kill))
                {
                    try
                    {
                        process.WaitForExit();
                    }
                    finally
                    {
                        token.ThrowIfCancellationRequested();
                    }
                }
                renderResult.ExitCode = process.ExitCode;
                return renderResult;
            }
            finally
            {
                this._filterScripts?.Release();
            }
        }

        /// <inheritdoc cref="Execute(CancellationToken)"/>
        public async Task<FFplayRenderResult> ExecuteAsync(CancellationToken token = default)
        {
            token.ThrowIfCancellationRequested();
            FFplayRenderResult renderResult = NewResult();
            try
            {
                this._filterScripts?.Acquire();
                using FFplayProcess process = new FFplayProcess(BuildStartInfo(), this._stdIn, renderResult.AddLog);
                process.Start();
                using (token.Register(process.Kill))
                {
                    try
                    {
                        await process.WaitForExitAsync().ConfigureAwait(false);
                    }
                    finally
                    {
                        token.ThrowIfCancellationRequested();
                    }
                }
                renderResult.ExitCode = process.ExitCode;
                return renderResult;
            }
            finally
            {
                this._filterScripts?.Release();
            }
        }

        FFplayRenderResult NewResult() => new FFplayRenderResult()
        {
            ArgumentList = this.ArgumentsList,
            Arguments = this.Arguments,
        };

        #endregion



        #region Build

        static FFplayRenderConfig BuildConfig(Action<FFplayRenderConfig> config)
        {
            if (config == null) throw new ArgumentNullException(nameof(config));
            FFplayRenderConfig buildConfig = new FFplayRenderConfig();
            config.Invoke(buildConfig);
            return buildConfig;
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="ffplayArg"></param>
        /// <param name="config"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException">ffplay can not run <paramref name="ffplayArg"/></exception>
        /// <exception cref="ProcessArgumentOutOfRangeException"></exception>
        public static FFplayRender FromArguments(FFplayArg ffplayArg, Action<FFplayRenderConfig> config)
        {
            if (ffplayArg == null) throw new ArgumentNullException(nameof(ffplayArg));
            return FromArguments(ffplayArg, BuildConfig(config));
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="ffplayArg"></param>
        /// <param name="config"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException">ffplay can not run <paramref name="ffplayArg"/></exception>
        /// <exception cref="ProcessArgumentOutOfRangeException"></exception>
        public static FFplayRender FromArguments(FFplayArg ffplayArg, FFplayRenderConfig config)
        {
            if (ffplayArg == null) throw new ArgumentNullException(nameof(ffplayArg));
            if (config == null) throw new ArgumentNullException(nameof(config));

            string[] args = ffplayArg.GetFullCommandline(config.IsUseFilterChain).ToArray();
            FilterScriptFiles? filterScripts = null;
            if (config.IsForceUseScript || IsTooLong(config, ProcessArgumentEscaper.Join(args)))
            {
                string? videoFilter = ffplayArg.GetVideoFilterArgs(true, config.IsUseFilterChain);
                string? audioFilter = ffplayArg.GetAudioFilterArgs(true, config.IsUseFilterChain);
                if (videoFilter != null || audioFilter != null)
                {
                    filterScripts = new FilterScriptFiles(videoFilter, audioFilter);
                    args = ffplayArg.GetFullCommandlineWithFilterScript(filterScripts.VideoPath, filterScripts.AudioPath).ToArray();
                }
            }
            return new FFplayRender(config, args, ffplayArg.Inputs.FirstOrDefault()?.PipeStream, filterScripts);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="commands"></param>
        /// <param name="config"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ProcessArgumentOutOfRangeException"></exception>
        public static FFplayRender FromArguments(string commands, FFplayRenderConfig config)
        {
            if (string.IsNullOrWhiteSpace(commands)) throw new ArgumentNullException(nameof(commands));
            if (config == null) throw new ArgumentNullException(nameof(config));
            return new FFplayRender(config, commands);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="commands"></param>
        /// <param name="config"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ProcessArgumentOutOfRangeException"></exception>
        public static FFplayRender FromArguments(string commands, Action<FFplayRenderConfig> config)
            => FromArguments(commands, BuildConfig(config));

        /// <summary>
        ///
        /// </summary>
        /// <param name="config"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ProcessArgumentOutOfRangeException"></exception>
        public static FFplayRender FromArgumentsList(FFplayRenderConfig config, params string[] args)
        {
            if (config is null) throw new ArgumentNullException(nameof(config));
            if (args is null || args.Length == 0 || args.Any(x => x is null)) throw new ArgumentNullException(nameof(args));
            return new FFplayRender(config, args.ToArray());
        }
        /// <summary>
        ///
        /// </summary>
        /// <param name="config"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ProcessArgumentOutOfRangeException"></exception>
        public static FFplayRender FromArgumentsList(FFplayRenderConfig config, IEnumerable<string> args)
            => FromArgumentsList(config, args?.ToArray()!);

        /// <summary>
        ///
        /// </summary>
        /// <param name="config"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ProcessArgumentOutOfRangeException"></exception>
        public static FFplayRender FromArgumentsList(Action<FFplayRenderConfig> config, params string[] args)
            => FromArgumentsList(BuildConfig(config), args);
        /// <summary>
        ///
        /// </summary>
        /// <param name="config"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ProcessArgumentOutOfRangeException"></exception>
        public static FFplayRender FromArgumentsList(Action<FFplayRenderConfig> config, IEnumerable<string> args)
            => FromArgumentsList(BuildConfig(config), args);
        #endregion
    }
}
