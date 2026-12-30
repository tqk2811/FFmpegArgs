namespace FFmpegArgs.Test.FilterOptions
{
    /// <summary>
    /// One option of a filter as printed by "ffmpeg -h filter=name".
    /// </summary>
    internal sealed class FilterHelpOption
    {
        public FilterHelpOption(IReadOnlyList<string> names, string type, double? min, double? max, IReadOnlyDictionary<string, string> constants)
        {
            Names = names;
            Type = type;
            Min = min;
            Max = max;
            Constants = constants;
        }

        /// <summary>
        /// The option name followed by its aliases.
        /// </summary>
        public IReadOnlyList<string> Names { get; }
        public string Type { get; }
        public double? Min { get; }
        public double? Max { get; }
        /// <summary>
        /// Constant name to its number. The number is empty for flags.
        /// </summary>
        public IReadOnlyDictionary<string, string> Constants { get; }

        public bool IsNumber => Type is "int" or "int64" or "uint64" or "float" or "double";

        /// <summary>
        /// False when ffmpeg is known to reject <paramref name="value"/>. String-like types are not judged.
        /// </summary>
        public bool Accepts(string value)
        {
            switch (Type)
            {
                case "int":
                case "int64":
                case "uint64":
                case "float":
                case "double":
                    return Constants.ContainsKey(value) || (TryParseNumber(value, out double number) && IsInRange(number));

                case "boolean":
                    return value is "0" or "1" or "true" or "false" or "auto" or "-1";

                case "flags":
                    return value.Split('+', '|').All(x => Constants.ContainsKey(x) || TryParseNumber(x, out _));

                case "duration":
                    return TryParseNumber(value, out _) || TimeSpan.TryParse(value, CultureInfo.InvariantCulture, out _);

                default:
                    return true;
            }
        }

        /// <summary>
        /// The help prints limits with 6 significant digits, so compare with that precision.
        /// </summary>
        public bool IsInRange(double number)
            => (Min is null || number >= Min.Value - Tolerance(Min.Value)) && (Max is null || number <= Max.Value + Tolerance(Max.Value));

        private static double Tolerance(double limit) => Math.Abs(limit) * 1e-5;

        private static bool TryParseNumber(string value, out double number)
            => double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out number);
    }
}
