namespace FFmpegArgs.Test.FilterOptions
{
    /// <summary>
    /// Reads FilterOptions.txt (see Update-FilterOptions.ps1).
    /// </summary>
    internal sealed class FilterHelpTable
    {
        private const string MissingPrefix = "# not in this build: ";

        private readonly Dictionary<string, FilterHelp> _filters = new Dictionary<string, FilterHelp>();
        private readonly HashSet<string> _missing = new HashSet<string>();

        public FilterHelpTable()
        {
            using Stream stream = typeof(FilterHelpTable).Assembly.GetManifestResourceStream("FilterOptions.txt")
                ?? throw new InvalidOperationException("FilterOptions.txt is not embedded");
            using StreamReader reader = new StreamReader(stream);
            FilterHelp? current = null;
            while (reader.ReadLine() is string line)
            {
                if (line.StartsWith(MissingPrefix, StringComparison.Ordinal)) _missing.Add(line.Substring(MissingPrefix.Length));
                if (line.Length == 0 || line[0] == '#') continue;

                string[] cells = line.Split('\t');
                if (cells[0] == "F")
                {
                    current = new FilterHelp(cells[1], ParsePads(cells[2]), ParsePads(cells[3]),
                        cells[4].Contains("timeline"), cells[4].Contains("slice"));
                    _filters.Add(current.Name, current);
                }
                else current!.Add(ParseOption(cells));
            }
        }

        public FilterHelp? Find(string filterName) => _filters.TryGetValue(filterName, out FilterHelp? help) ? help : null;

        /// <summary>
        /// True when the ffmpeg build that made the table does not have the filter, so it cannot be checked.
        /// </summary>
        public bool IsMissingInBuild(string filterName) => _missing.Contains(filterName);

        private static string[]? ParsePads(string cell) => cell switch
        {
            "*" => null,
            "-" => Array.Empty<string>(),
            _ => cell.Split(','),
        };

        private static FilterHelpOption ParseOption(string[] cells)
        {
            string Cell(int index) => index < cells.Length ? cells[index] : string.Empty;

            Dictionary<string, string> constants = Cell(5).Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Split('='))
                .GroupBy(x => x[0])
                .ToDictionary(x => x.Key, x => x.First()[1]);
            return new FilterHelpOption(cells[1].Split('|'), cells[2], ParseLimit(Cell(3)), ParseLimit(Cell(4)), constants);
        }

        private static double? ParseLimit(string text)
        {
            bool isNegative = text.StartsWith('-');
            double? value = text.TrimStart('-') switch
            {
                "" => null,
                "INT_MIN" => int.MinValue,
                "INT_MAX" => int.MaxValue,
                "UINT32_MAX" => uint.MaxValue,
                "I64_MIN" => long.MinValue,
                "I64_MAX" => long.MaxValue,
                "FLT_MIN" => 1.17549435e-38,
                "FLT_MAX" => float.MaxValue,
                "DBL_MIN" => 2.2250738585072014e-308,
                "DBL_MAX" => double.MaxValue,
                string number => double.Parse(number, NumberStyles.Float, CultureInfo.InvariantCulture),
            };
            return isNegative ? -value : value;
        }
    }
}
