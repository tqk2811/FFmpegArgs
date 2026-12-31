namespace FFmpegArgs.Cores.Enums
{
    /// <summary>
    /// Extensions for <see cref="SwsFlags"/>
    /// </summary>
    public static class SwsFlagsExtensions
    {
        /// <summary>
        /// The value ffmpeg expects: names of the set flags joined by '+', for example "bicubic+accurate_rnd".
        /// </summary>
        /// <param name="flags"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">No flag is set, or an unknown bit is set.</exception>
        public static string ToFFmpegFlags(this SwsFlags flags)
        {
            List<string> names = new List<string>();
            SwsFlags unknown = flags;
            foreach (SwsFlags flag in Enum.GetValues(typeof(SwsFlags)))
            {
                if ((flags & flag) != 0) names.Add(flag.ToString());
                unknown &= ~flag;
            }
            if (names.Count == 0 || unknown != 0)
                throw new ArgumentOutOfRangeException(nameof(flags), flags, "Set one or more SwsFlags values");
            return string.Join("+", names);
        }
    }
}
