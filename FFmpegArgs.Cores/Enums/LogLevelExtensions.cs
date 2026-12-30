namespace FFmpegArgs.Cores.Enums
{
    /// <summary>
    /// 
    /// </summary>
    public static class LogLevelExtensions
    {
        /// <summary>
        /// The value ffmpeg expects for <c>-loglevel</c>: the number of the level, after the names of the
        /// <see cref="LogLevel.repeat"/> and <see cref="LogLevel.level"/> flags which are set, for example "level+32".<br></br>
        /// Flags without a level keep the default level of ffmpeg. So <see cref="LogLevel.panic"/>, whose value is 0,
        /// cannot be combined with them.
        /// </summary>
        /// <param name="logLevel"></param>
        /// <returns></returns>
        public static string ToFFmpegLogLevel(this LogLevel logLevel)
        {
            const LogLevel flags = LogLevel.repeat | LogLevel.level;
            List<string> parts = new List<string>();
            if ((logLevel & LogLevel.repeat) != 0) parts.Add(nameof(LogLevel.repeat));
            if ((logLevel & LogLevel.level) != 0) parts.Add(nameof(LogLevel.level));
            int level = (int)(logLevel & ~flags);
            if (level != 0 || parts.Count == 0) parts.Add(level.ToString(CultureInfo.InvariantCulture));
            return string.Join("+", parts);
        }
    }
}
