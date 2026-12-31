using System.Text.RegularExpressions;

namespace FFmpegArgs.Test.CodecTest
{
    /// <summary>
    /// Reads the fixtures in <c>CodecTest/Fixtures</c>. Each one is the unmodified output of ffmpeg n9.0-2-g03d9533176
    /// (package TqkLibrary.FFmpeg.Gpl3.Tools.Win.x64 9.0.2) for
    /// <c>ffmpeg -hide_banner -h encoder=NAME</c> or <c>ffmpeg -hide_banner -h decoder=NAME</c>.
    /// Run the same command again to refresh a fixture for a newer ffmpeg.
    /// </summary>
    internal static class FFmpegCodecHelp
    {
        private static readonly Regex _option = new Regex(@"^  (-\S+)\s+\[?<(\w+)>\s*\]?\s*[A-Z.]{11}(.*)$");
        private static readonly Regex _constant = new Regex(@"^     (\S+)\s+(?:(-?\d+)\s+)?[A-Z.]{11}(?:\s.*)?$");
        private static readonly Regex _range = new Regex(@"\(from (\S+) to (\S+)\)");

        /// <param name="name">Fixture name, e.g. <c>encoder.libx264</c>.</param>
        public static IReadOnlyDictionary<string, FFmpegHelpOption> Load(string name)
        {
            string resource = $"CodecHelp/{name}";
            using Stream stream = typeof(FFmpegCodecHelp).Assembly.GetManifestResourceStream(resource)
                ?? throw new FileNotFoundException($"Missing fixture '{resource}'");
            using StreamReader reader = new StreamReader(stream);
            return Parse(reader);
        }

        private static Dictionary<string, FFmpegHelpOption> Parse(TextReader reader)
        {
            Dictionary<string, FFmpegHelpOption> options = new Dictionary<string, FFmpegHelpOption>(StringComparer.Ordinal);
            FFmpegHelpOption? current = null;
            bool isInOptions = false;
            string? line;
            while ((line = reader.ReadLine()) is not null)
            {
                if (line.EndsWith("AVOptions:", StringComparison.Ordinal))
                {
                    isInOptions = true;
                    continue;
                }
                if (!isInOptions || line.Length == 0 || line.StartsWith("Exiting", StringComparison.Ordinal))
                    continue;

                Match match = _option.Match(line);
                if (match.Success)
                {
                    // Descriptions may contain a "(from .. to ..)" of their own, ffmpeg appends the real one last.
                    Match? range = _range.Matches(match.Groups[3].Value).LastOrDefault();
                    current = new FFmpegHelpOption
                    {
                        Name = match.Groups[1].Value,
                        Type = match.Groups[2].Value,
                        Min = range is null ? null : ParseNumber(range.Groups[1].Value),
                        Max = range is null ? null : ParseNumber(range.Groups[2].Value),
                        IsMaxRounded = range is not null && range.Groups[2].Value.Contains("e+", StringComparison.Ordinal),
                    };
                    options.Add(current.Name, current);
                    continue;
                }

                match = _constant.Match(line);
                if (!match.Success || current is null)
                    throw new FormatException($"Unexpected line in ffmpeg help: '{line}'");
                current.Constants[match.Groups[1].Value] = match.Groups[2].Success
                    ? long.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture)
                    : null;
            }
            return options;
        }

        private static double ParseNumber(string text) => text switch
        {
            "INT_MIN" => int.MinValue,
            "INT_MAX" => int.MaxValue,
            "UINT32_MAX" => uint.MaxValue,
            "I64_MIN" => long.MinValue,
            "I64_MAX" => long.MaxValue,
            "FLT_MIN" => 1.17549435E-38f,
            "FLT_MAX" => float.MaxValue,
            "-FLT_MAX" => -float.MaxValue,
            "DBL_MIN" => 2.2250738585072014E-308,
            "DBL_MAX" => double.MaxValue,
            "-DBL_MAX" => -double.MaxValue,
            _ => double.Parse(text, CultureInfo.InvariantCulture),
        };
    }
}
