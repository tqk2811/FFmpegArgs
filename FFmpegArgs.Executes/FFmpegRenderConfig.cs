namespace FFmpegArgs.Executes
{
    /// <summary>
    /// 
    /// </summary>
    public class FFmpegRenderConfig
    {
        const int UnlimitedArgumentsLength = -1;

        /// <summary>
        /// CreateProcess allows 32767 characters, including the terminating null
        /// </summary>
        const int WindowsArgumentsLength = 32766;

        /// <summary>
        /// Default: ffmpeg<br></br>
        /// A name without directory is resolved from PATH, otherwise the file must exist.
        /// </summary>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="FileNotFoundException"></exception>
        public string FFmpegBinaryPath
        {
            get { return _FFmpegBinaryPath; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentNullException(nameof(value));
                bool isNameOnly = string.Equals(Path.GetFileName(value), value, StringComparison.Ordinal);
                if (!isNameOnly && !File.Exists(value)) throw new FileNotFoundException($"ffmpeg not found: {value}", value);
                // Full path: does not depend on WorkingDirectory
                _FFmpegBinaryPath = isNameOnly ? value : Path.GetFullPath(value);
            }
        }
        string _FFmpegBinaryPath = "ffmpeg";

        /// <summary>
        /// Load the filter graph from a file (requires ffmpeg 7.0 or newer), see <see cref="FilterScriptName"/>.
        /// Ignored when there is no filter.<br></br>
        /// Default: False (only when <see cref="ArgumentsMaxLength"/> is exceeded)
        /// </summary>
        public bool IsForceUseScript { get; set; } = false;

        /// <summary>
        /// Default: True
        /// </summary>
        public bool IsUseFilterChain { get; set; } = true;

        /// <summary>
        /// Name of the filter script file in <see cref="WorkingDirectory"/> (or a full path). It is written by each Execute and kept;
        /// renders running at the same time must not share it.<br></br>
        /// Default: null, a unique file in the temp directory which is deleted after ffmpeg exits
        /// </summary>
        /// <exception cref="ArgumentException">The name is empty</exception>
        public string? FilterScriptName
        {
            get { return _FilterScriptName; }
            set
            {
                if (value != null && string.IsNullOrWhiteSpace(value)) throw new ArgumentException("The name must not be empty", nameof(value));
                _FilterScriptName = value;
            }
        }
        string? _FilterScriptName;

        /// <summary>
        /// Default: Directory.GetCurrentDirectory()
        /// </summary>
        public string WorkingDirectory { get; set; } = Directory.GetCurrentDirectory();

        /// <summary>
        /// Max length of the whole command line: <see cref="FFmpegBinaryPath"/> and the escaped arguments.
        /// When it is exceeded the filter graph is loaded from a file, see <see cref="IsForceUseScript"/>.<br></br>
        /// Default on Windows: 32766 (limit of the system)<br></br>
        /// Default on other systems: -1 (unlimited)
        /// </summary>
        /// <exception cref="InvalidDataException"></exception>
        public int ArgumentsMaxLength
        {
            get { return _ArgumentsMaxLength; }
            set
            {
                if (value > 10 || value == UnlimitedArgumentsLength) _ArgumentsMaxLength = value;
                else throw new InvalidDataException($"ArgumentsMaxLength should be > 10, or {UnlimitedArgumentsLength} (unlimited)");
            }
        }
        int _ArgumentsMaxLength = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? WindowsArgumentsLength : UnlimitedArgumentsLength;


        /// <inheritdoc cref="FFmpegBinaryPath"/>
        public FFmpegRenderConfig WithFFmpegBinaryPath(string filePath)
        {
            FFmpegBinaryPath = filePath;
            return this;
        }
        /// <summary>
        /// Use this filter script file instead of a temporary one, see <see cref="FilterScriptName"/>
        /// </summary>
        /// <param name="scriptName"></param>
        /// <param name="forceUseScript">See <see cref="IsForceUseScript"/></param>
        /// <exception cref="ArgumentNullException"></exception>
        public FFmpegRenderConfig WithFilterScriptName(string scriptName, bool forceUseScript = false)
        {
            if (string.IsNullOrWhiteSpace(scriptName)) throw new ArgumentNullException(nameof(scriptName));
            else FilterScriptName = scriptName;
            IsForceUseScript = forceUseScript;
            return this;
        }
        /// <summary>
        /// Default: Directory.GetCurrentDirectory()
        /// </summary>
        public FFmpegRenderConfig WithWorkingDirectory(string workingDir)
        {
            if (string.IsNullOrWhiteSpace(workingDir)) throw new ArgumentNullException(nameof(workingDir));
            else WorkingDirectory = workingDir;
            return this;
        }

        /// <summary>
        /// Default: True
        /// </summary>
        /// <param name="isUse"></param>
        /// <returns></returns>
        public FFmpegRenderConfig UseFilterChain(bool isUse)
        {
            IsUseFilterChain = isUse;
            return this;
        }
    }
}
