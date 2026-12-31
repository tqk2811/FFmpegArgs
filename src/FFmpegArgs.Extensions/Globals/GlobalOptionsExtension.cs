/*
Global options (affect whole program instead of just one file):
-loglevel loglevel  set logging level
-v loglevel         set logging level
-report             generate a report
-max_alloc bytes    set maximum size of a single allocated block
-y                  overwrite output files
-n                  never overwrite output files
-ignore_unknown     Ignore unknown stream types
-filter_threads     number of non-complex filter threads
-filter_complex_threads  number of threads for -filter_complex
-stats              print progress report during encoding
-max_error_rate maximum error rate  ratio of decoding errors (0.0: no errors, 1.0: 100% errors) above which ffmpeg returns an error instead of success.
-vol volume         change audio volume (256=normal)
 */
namespace FFmpegArgs
{
    /// <summary>
    /// https://ffmpeg.org/ffmpeg.html
    /// </summary>
    public static class GlobalOptionsExtension
    {
        /// <summary>
        /// -v<br></br>
        /// Set the logging level. <see cref="Cores.Enums.LogLevel.repeat"/> and <see cref="Cores.Enums.LogLevel.level"/> can be combined with a level, for example <c>LogLevel.level | LogLevel.info</c>.
        /// </summary>
        /// <param name="ffmpegArg"></param>
        /// <param name="logLevel"></param>
        /// <returns></returns>
        public static T LogLevel<T>(this T ffmpegArg, LogLevel logLevel) where T : BaseOption, IFFmpegArg
            => ffmpegArg.SetOption("-v", logLevel.ToFFmpegLogLevel());

        /// <summary>
        /// Generate a report
        /// </summary>
        /// <param name="ffmpegArg"></param>
        /// <returns></returns>
        public static T Report<T>(this T ffmpegArg) where T : BaseArgsOptionFlag, IFFmpegArg
            => ffmpegArg.SetFlag("-report");

        /// <summary>
        /// Set the maximum size limit for allocating a block on the heap by ffmpeg’s family of malloc functions. Exercise extreme caution when using this option. Don’t use if you do not understand the full consequence of doing so. Default is INT_MAX.
        /// </summary>
        /// <param name="ffmpegArg"></param>
        /// <param name="maxAlloc">In bytes, at least 1, or -1 for no limit. The limit is for each block, not for the total memory.<br></br>
        /// ffmpeg on 64-bit Windows lowers values above 2147483647 to that number: only -1 allows larger blocks there</param>
        /// <returns></returns>
        public static T MaxAlloc<T>(this T ffmpegArg, long maxAlloc) where T : BaseOption, IFFmpegArg
            => maxAlloc == -1 ? ffmpegArg.SetOption("-max_alloc", "-1") : ffmpegArg.SetOptionRange("-max_alloc", maxAlloc, 1, long.MaxValue);

        /// <summary>
        /// Alias of <see cref="Y{T}(T)"/> (<c>-y</c>).<br></br>
        /// Overwrite output files without asking.
        /// </summary>
        /// <param name="ffmpegArg"></param>
        /// <returns></returns>
        public static T OverWriteOutput<T>(this T ffmpegArg) where T : BaseArgsOptionFlag, IFFmpegArg
          => ffmpegArg.SetFlag("-y");

        /// <summary>
        /// -y<br></br>
        /// Overwrite output files without asking.
        /// </summary>
        /// <param name="ffmpegArg"></param>
        /// <returns></returns>
        public static T Y<T>(this T ffmpegArg) where T : BaseArgsOptionFlag, IFFmpegArg
          => ffmpegArg.SetFlag("-y");

        /// <summary>
        /// Ignore input streams with unknown type instead of failing if copying such streams is attempted.
        /// </summary>
        /// <param name="ffmpegArg"></param>
        /// <returns></returns>
        public static T IgnoreUnknown<T>(this T ffmpegArg) where T : BaseArgsOptionFlag, IFFmpegArg
            => ffmpegArg.SetFlag("-ignore_unknown");

        /// <summary>
        /// Defines how many threads are used to process a filter pipeline. Each pipeline will produce a thread pool with this many threads available for parallel processing. The default is the number of available CPUs.
        /// </summary>
        /// <param name="ffmpegArg"></param>
        /// <param name="filter_threads"></param>
        /// <returns></returns>
        public static T FilterThreads<T>(this T ffmpegArg, int filter_threads) where T : BaseOption, IFFmpegArg
            => ffmpegArg.SetOptionRange("-filter_threads", filter_threads, 0, int.MaxValue);

        /// <summary>
        /// Defines how many threads are used to process a filter_complex graph. Similar to filter_threads but used for -filter_complex graphs only. The default is the number of available CPUs.
        /// </summary>
        /// <param name="ffmpegArg"></param>
        /// <param name="filter_complex_threads"></param>
        /// <returns></returns>
        public static T FilterComplexThreads<T>(this T ffmpegArg, int filter_complex_threads) where T : BaseOption, IFFmpegArg
           => ffmpegArg.SetOptionRange("-filter_complex_threads", filter_complex_threads, 0, int.MaxValue);

        /// <summary>
        /// Print encoding progress/statistics. It is on by default, to explicitly disable it you need to specify -nostats.
        /// </summary>
        /// <param name="ffmpegArg"></param>
        /// <returns></returns>
        public static T Stats<T>(this T ffmpegArg) where T : BaseArgsOptionFlag, IFFmpegArg
            => ffmpegArg.SetFlag("-stats");

        /// <summary>
        /// -nostats<br></br>
        /// Wins over a <see cref="Stats{T}(T)"/> which was called before it, also when Stats is called again.<br></br>
        /// Do not print the progress during encoding, only once at the end. OnEncodingProgress of FFmpegRender reads these lines, so it is raised only once then.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ffmpegArg">The command</param>
        /// <returns></returns>
        public static T NoStats<T>(this T ffmpegArg) where T : BaseArgsOptionFlag, IFFmpegArg
            => ffmpegArg.SetFlag("-nostats");

        /// <summary>
        /// Set fraction of decoding frame failures across all inputs which when crossed ffmpeg will return exit code 69. Crossing this threshold does not terminate processing. Range is a floating-point number between 0 to 1. Default is 2/3.
        /// </summary>
        /// <param name="ffmpegArg"></param>
        /// <param name="max_error_rate"></param>
        /// <returns></returns>
        public static T MaxErrorRate<T>(this T ffmpegArg, float max_error_rate) where T : BaseOption, IFFmpegArg
            => ffmpegArg.SetOptionRange("-max_error_rate", max_error_rate, 0.0, 1.0);


        ///// <summary>
        ///// change audio volume (256=normal)
        ///// </summary>
        ///// <param name="ffmpegArg"></param>
        ///// <param name="vol"></param>
        ///// <returns></returns>
        //public static FFmpegArg Vol(this FFmpegArg ffmpegArg, double vol)
        //    => ffmpegArg.SetOptionRange("-vol", vol, 0.0, 1.0);
    }
}
