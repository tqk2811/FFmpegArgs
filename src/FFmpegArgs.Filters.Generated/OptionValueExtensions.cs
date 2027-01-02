using System.Globalization;

namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// Writes the values of the generated filters.
    /// </summary>
    internal static class OptionValueExtensions
    {
        /// <summary>
        /// Names of the bits which are set, joined with '+'.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">A bit is not a member of the enum</exception>
        internal static string ToFlagNames<T>(this T flags) where T : struct, Enum
        {
            int value = Convert.ToInt32(flags, CultureInfo.InvariantCulture);
            int unknown = value;
            List<string> names = new List<string>();
#if NET5_0_OR_GREATER
            T[] members = Enum.GetValues<T>();// GetValues(Type) cannot create T[] in NativeAOT
#else
            T[] members = (T[])Enum.GetValues(typeof(T));
#endif
            foreach (T flag in members)
            {
                int bit = Convert.ToInt32(flag, CultureInfo.InvariantCulture);
                if (bit == 0 ? value != 0 : (value & bit) == 0) continue;
                names.Add(flag.GetEnumAttribute<NameAttribute>().Name);
                unknown &= ~bit;
            }
            if (unknown != 0)
                throw new ArgumentOutOfRangeException(nameof(flags), flags, $"Not a combination of {typeof(T).Name}");
            return names.Count == 0 ? "0" : string.Join("+", names);
        }

        /// <summary>
        /// Items of an array option, joined with '|'.
        /// </summary>
        /// <exception cref="ArgumentNullException"></exception>
        internal static string ToArrayValue<T>(this T[] items, Func<T, string> getValue)
        {
            if (items == null || items.Length == 0) throw new ArgumentNullException(nameof(items));
            return string.Join("|", items.Select(getValue));
        }
    }
}
