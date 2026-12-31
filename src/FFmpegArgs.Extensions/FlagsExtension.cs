namespace FFmpegArgs
{
    internal static class FlagsExtension
    {
        /// <summary>
        /// The names of the flags as ffmpeg reads them, ex: <c>genpts+igndts</c>
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">No flag is set, or one that the enum does not have</exception>
        internal static string ToFlagNames<T>(this T flags) where T : struct, Enum
        {
            long value = Convert.ToInt64(flags, CultureInfo.InvariantCulture);
            long unknown = value;
            List<string> names = new List<string>();
            foreach (T flag in Enum.GetValues(typeof(T)))
            {
                long bit = Convert.ToInt64(flag, CultureInfo.InvariantCulture);
                if ((value & bit) != 0) names.Add(flag.ToString());
                unknown &= ~bit;
            }
            if (names.Count == 0 || unknown != 0)
                throw new ArgumentOutOfRangeException(nameof(flags), flags, $"Set one or more {typeof(T).Name} values");
            return string.Join("+", names);
        }
    }
}
