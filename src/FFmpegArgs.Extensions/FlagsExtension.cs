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
#if NET5_0_OR_GREATER
            T[] members = Enum.GetValues<T>();// GetValues(Type) cannot create T[] in NativeAOT
#else
            T[] members = (T[])Enum.GetValues(typeof(T));
#endif
            foreach (T flag in members)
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
