namespace FFplayArgs
{
    /// <summary>
    /// Configuration for <see cref="FFplayRender"/>.
    /// </summary>
    public class FFplayRenderConfig
    {
        const int UnlimitedArgumentsLength = -1;

        /// <summary>
        /// CreateProcess allows 32767 characters, including the terminating null
        /// </summary>
        const int WindowsArgumentsLength = 32766;

        /// <summary>
        /// Default: ffplay<br></br>
        /// A name without directory is resolved from PATH, otherwise the file must exist.
        /// </summary>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="FileNotFoundException"></exception>
        public string FFplayBinaryPath
        {
            get { return _FFplayBinaryPath; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentNullException(nameof(value));
                bool isNameOnly = string.Equals(Path.GetFileName(value), value, StringComparison.Ordinal);
                if (!isNameOnly && !File.Exists(value)) throw new FileNotFoundException($"ffplay not found: {value}", value);
                // Full path: does not depend on WorkingDirectory
                _FFplayBinaryPath = isNameOnly ? value : Path.GetFullPath(value);
            }
        }
        string _FFplayBinaryPath = "ffplay";

        /// <summary>
        /// Load the filters from files (requires ffplay 7.0 or newer). The files are created in the temp directory and deleted
        /// after ffplay exits.<br></br>
        /// Default: False (only when <see cref="ArgumentsMaxLength"/> is exceeded)
        /// </summary>
        public bool IsForceUseScript { get; set; } = false;

        /// <summary>
        /// Default: True
        /// </summary>
        public bool IsUseFilterChain { get; set; } = true;

        /// <summary>
        /// Default: Directory.GetCurrentDirectory()
        /// </summary>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="DirectoryNotFoundException"></exception>
        public string WorkingDirectory
        {
            get { return _WorkingDirectory; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentNullException(nameof(value));
                if (!Directory.Exists(value)) throw new DirectoryNotFoundException($"Directory not found: {value}");
                _WorkingDirectory = Path.GetFullPath(value);
            }
        }
        string _WorkingDirectory = Directory.GetCurrentDirectory();

        /// <summary>
        /// Max length of the whole command line: <see cref="FFplayBinaryPath"/> and the escaped arguments.
        /// When it is exceeded the filters are loaded from files, see <see cref="IsForceUseScript"/>.<br></br>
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

        /// <summary>
        /// Environment variables added to (or replaced in) the environment of the current process, a null value removes the variable.<br></br>
        /// ex: SDL_VIDEODRIVER, SDL_AUDIODRIVER
        /// </summary>
        public IDictionary<string, string?> EnvironmentVariables { get; } = new Dictionary<string, string?>();


        /// <summary>
        /// Default: ffplay<br></br>
        /// A name without directory is resolved from PATH, otherwise the file must exist.
        /// </summary>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="FileNotFoundException"></exception>
        public FFplayRenderConfig WithFFplayBinaryPath(string filePath)
        {
            FFplayBinaryPath = filePath;
            return this;
        }

        /// <summary>
        /// Load the filters from files
        /// </summary>
        /// <param name="isUse"></param>
        /// <returns></returns>
        public FFplayRenderConfig ForceUseScript(bool isUse = true)
        {
            IsForceUseScript = isUse;
            return this;
        }

        /// <summary>
        /// Default: Directory.GetCurrentDirectory()
        /// </summary>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="DirectoryNotFoundException"></exception>
        public FFplayRenderConfig WithWorkingDirectory(string workingDir)
        {
            WorkingDirectory = workingDir;
            return this;
        }

        /// <summary>
        /// Default: True
        /// </summary>
        /// <param name="isUse"></param>
        /// <returns></returns>
        public FFplayRenderConfig UseFilterChain(bool isUse)
        {
            IsUseFilterChain = isUse;
            return this;
        }

        /// <summary>
        /// Set an environment variable of ffplay
        /// </summary>
        /// <param name="name">ex: SDL_VIDEODRIVER</param>
        /// <param name="value">null removes the variable</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public FFplayRenderConfig WithEnvironmentVariable(string name, string? value)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentNullException(nameof(name));
            EnvironmentVariables[name] = value;
            return this;
        }
    }
}
