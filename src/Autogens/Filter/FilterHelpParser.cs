using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace Autogens.Filter
{
    /// <summary>
    /// Reads the options in the output of "ffmpeg -h filter=".
    /// </summary>
    internal static class FilterHelpParser
    {
        const string FlagsPattern = "[.EDFVASXRBTP]{11}";
        // "   name <type> flags description", or "  -name ..." for the options of a sub-context (SWScaler, SWResampler)
        static readonly Regex _regexOption = new Regex($"^  [ -]([^ ]+) +(\\[?)<([a-z0-9_]+)> *\\]? *({FlagsPattern})(.*)$");
        // "     name [value] flags description", the name can contain spaces
        static readonly Regex _regexConst = new Regex($"^     ([^ ].*?) +(?:(-?[0-9]+) +)?({FlagsPattern})(.*)$");
        static readonly Regex _regexRange = new Regex("\\(from ([^ ]+) to ([^ ]+)\\)");

        /// <summary>
        /// Options of the filter, then the ones it takes from framesync/SWScaler/SWResampler/AVDCT.
        /// The first one wins when a name is there twice.
        /// </summary>
        internal static List<FilterData> Parse(string filterName, IEnumerable<string> lines)
        {
            List<FilterData> options = new List<FilterData>();
            bool isInOptions = false;
            foreach (string line in lines.Where(x => !string.IsNullOrWhiteSpace(x)))
            {
                if (line.EndsWith(" AVOptions:", StringComparison.Ordinal))
                {
                    isInOptions = true;
                    continue;
                }
                if (!line.StartsWith("  ", StringComparison.Ordinal)) isInOptions = false;
                if (!isInOptions) continue;

                Match match = _regexOption.Match(line);
                if (match.Success)
                {
                    string description = match.Groups[5].Value;
                    Match range = _regexRange.Match(description);
                    options.Add(new FilterData()
                    {
                        Name = match.Groups[1].Value,
                        IsArray = match.Groups[2].Length > 0,
                        Type = match.Groups[3].Value,
                        Flag = match.Groups[4].Value,
                        Description = description,
                        Line = line.Trim(),
                        Min = range.Success ? range.Groups[1].Value : null,
                        Max = range.Success ? range.Groups[2].Value : null,
                    });
                    continue;
                }

                match = _regexConst.Match(line);
                if (!match.Success || options.Count == 0)
                    throw new InvalidOperationException($"{filterName}: can't parse line '{line}'");
                int? value = match.Groups[2].Success ? int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture) : null;
                options[^1].Consts.Add(new FilterConst(match.Groups[1].Value, value, line.Trim()));
            }
            return options.GroupBy(x => x.Name).Select(x => x.First()).ToList();
        }
    }
}
