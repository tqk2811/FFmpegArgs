namespace FFmpegArgs.Cores.Enums
{
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    [Flags]
    public enum LogLevel : int
    {
        /// <summary>
        /// Show nothing at all; be silent.
        /// </summary>
        quiet = -8,//
        /// <summary>
        /// Only show fatal errors which could lead the process to crash, such as an assertion failure. This is not currently used for anything.
        /// </summary>
        panic = 0,
        /// <summary>
        /// Indicates that repeated log output should not be compressed to the first line and the "Last message repeated n times" line will be omitted.
        /// </summary>
        repeat = 2,
        /// <summary>
        /// Indicates that log output should add a [level] prefix to each message line. This can be used as an alternative to log coloring, e.g. when dumping the log to file.
        /// </summary>
        level = 4,
        /// <summary>
        /// Only show fatal errors. These are errors after which the process absolutely cannot continue.
        /// </summary>
        fatal = 8,//8                       0b00001000
        /// <summary>
        /// Show all errors, including ones which can be recovered from.
        /// </summary>
        error = 16,//16                     0b00010000
        /// <summary>
        /// Show all warnings and errors. Any message related to possibly incorrect or unexpected events will be shown.
        /// </summary>
        warning = fatal | error,//24        0b00011000
        /// <summary>
        /// Show informative messages during processing. This is in addition to warnings and errors. This is the default value.
        /// </summary>
        info = 32,//32                      0b00100000
        /// <summary>
        /// Same as info, except more verbose.
        /// </summary>
        verbose = info | fatal,//40         0b00101000
        /// <summary>
        /// Show everything, including debugging information.
        /// </summary>
        debug = info | error,//48           0b00110000
        /// <summary>
        /// fatal | info | error
        /// </summary>
        trace = fatal | info | error,//56   0b00111000
    }
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
}
