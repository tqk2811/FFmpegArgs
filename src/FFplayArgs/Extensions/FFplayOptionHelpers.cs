namespace FFplayArgs
{
    /// <summary>
    /// Shared by the ffplay option extensions
    /// </summary>
    internal static class FFplayOptionHelpers
    {
        /// <summary>
        /// Time as plain seconds. <see cref="TimeSpan.ToString()"/> writes one day or more as "d.hh:mm:ss",
        /// which ffplay can not parse.
        /// </summary>
        /// <exception cref="InvalidRangeException"></exception>
        internal static string ToSecondsArg(this TimeSpan time, string paramName)
        {
            if (time < TimeSpan.Zero) throw new InvalidRangeException($"Range Required: 0 <= {paramName}");
            return ((decimal)time.Ticks / TimeSpan.TicksPerSecond).ToString("0.######", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// ffplay switch which can be turned on (-name) and off (-noname)
        /// </summary>
        /// <exception cref="InvalidOperationException">The opposite flag was set before</exception>
        internal static T SetToggle<T>(this T ffplayArg, string name, bool enable) where T : FFplayArg
        {
            string flag = enable ? $"-{name}" : $"-no{name}";
            string opposite = enable ? $"-no{name}" : $"-{name}";
            if (ffplayArg.Flags.Contains(opposite))
                throw new InvalidOperationException($"Flag '{opposite}' already exists, can not set '{flag}'");
            return ffplayArg.SetFlag(flag);
        }
    }
}
