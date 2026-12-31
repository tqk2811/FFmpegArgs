using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace Autogens.Filter
{
    /// <summary>
    /// "ffmpeg -h" does not print the range of a &lt;duration&gt; option, but the error for a value out of it does.
    /// </summary>
    internal class DurationRangeProbe
    {
        const string Lowest = "-9223372036854";// seconds, about INT64_MIN microseconds
        const string Highest = "9223372036854";
        static readonly Regex _regexOutOfRange = new Regex("out of range \\[([^ ]+) - ([^ ]+)\\]");
        readonly FFmpegProcess _ffmpeg;

        internal DurationRangeProbe(FFmpegProcess ffmpeg)
        {
            _ffmpeg = ffmpeg;
        }

        /// <summary>
        /// Range in seconds, null when the option takes any duration.
        /// </summary>
        internal (double Min, double Max)? GetRange(string filterName, string optionName)
            => Probe(filterName, optionName, Lowest) ?? Probe(filterName, optionName, Highest);

        (double Min, double Max)? Probe(string filterName, string optionName, string value)
        {
            // The bogus option makes ffmpeg stop there when it accepts the value, before it opens or runs anything.
            const string bogus = "bogus_option";
            List<string> lines = _ffmpeg.ReadErrorLines(
                "-loglevel", "error", "-filter_complex", $"{filterName}={optionName}={value},null={bogus}=1", "-f", "null", "-");
            Match? match = lines.Select(x => _regexOutOfRange.Match(x)).FirstOrDefault(x => x.Success);
            if (match is not null)
                return (Parse(match.Groups[1].Value), Parse(match.Groups[2].Value));
            if (!lines.Any(x => x.Contains($"'{bogus}'", StringComparison.Ordinal)))
                throw new InvalidOperationException($"Can't read the range of {filterName}.{optionName}: {string.Join(Environment.NewLine, lines)}");
            return null;
        }

        static double Parse(string text) => double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
    }
}
