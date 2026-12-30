using System.Reflection;

namespace FFmpegArgs.Test.FilterOptions
{
    /// <summary>
    /// Compares every hand-written filter with the help of the real ffmpeg (FilterOptions.txt).
    /// </summary>
    [TestClass]
    public class HandwrittenFilterOptionTest
    {
        private static readonly FilterHelpTable _table = new FilterHelpTable();
        private static readonly IReadOnlyList<HandwrittenFilter> _filters = HandwrittenFilter.LoadAll();

        private static IEnumerable<(HandwrittenFilter Filter, FilterHelp Help)> CheckedFilters
            => _filters.Where(x => _table.Find(x.FilterName) is not null).Select(x => (x, _table.Find(x.FilterName)!));

        [TestMethod]
        public void EveryFilterIsInTheTable()
        {
            AssertEmpty(_filters.Where(x => _table.Find(x.FilterName) is null && !_table.IsMissingInBuild(x.FilterName))
                .Select(x => $"{x.Type.Name}: '{x.FilterName}' is not in FilterOptions.txt"));
        }

        [TestMethod]
        public void Factories_ConnectEveryPad()
        {
            List<string> errors = new List<string>();
            foreach ((HandwrittenFilter filter, FilterHelp help) in CheckedFilters)
                foreach (MethodInfo factory in filter.Factories)
                {
                    IFilter created = filter.Create(factory);
                    Compare("inputs", created.MapsIn.Where(x => !string.IsNullOrWhiteSpace(x.MapName)), help.Inputs);
                    Compare("outputs", created.MapsOut, help.Outputs);

                    void Compare(string pads, IEnumerable<BaseMap> maps, IReadOnlyList<string>? expected)
                    {
                        string actual = string.Join(",", maps.Select(x => x is AudioMap ? "audio" : "video"));
                        if (expected is not null && actual != string.Join(",", expected))
                            errors.Add($"{filter.Type.Name}: {pads} are [{actual}], ffmpeg has [{string.Join(",", expected)}]");
                    }
                }
            AssertEmpty(errors);
        }

        [TestMethod]
        public void Interfaces_MatchTheFeatures()
        {
            List<string> errors = new List<string>();
            foreach ((HandwrittenFilter filter, FilterHelp help) in CheckedFilters)
            {
                if (typeof(ITimelineSupport).IsAssignableFrom(filter.Type) != help.HasTimeline)
                    errors.Add($"{filter.Type.Name}: timeline support is {help.HasTimeline} in ffmpeg");
                // The other direction is harmless: every filter takes the option "threads".
                if (help.HasSliceThreading && !typeof(ISliceThreading).IsAssignableFrom(filter.Type))
                    errors.Add($"{filter.Type.Name}: ffmpeg supports slice threading");
            }
            AssertEmpty(errors);
        }

        [TestMethod]
        public void Factories_WriteOnlyOptionsOfTheFilter()
        {
            List<string> errors = new List<string>();
            foreach ((HandwrittenFilter filter, FilterHelp help) in CheckedFilters)
                foreach (MethodInfo factory in filter.Factories)
                    errors.AddRange(FindBadOptions(help, filter.Create(factory).Options).Select(x => $"{filter.Type.Name} factory: {x}"));
            AssertEmpty(errors);
        }

        [TestMethod]
        public void Setters_WriteOnlyOptionsOfTheFilter()
        {
            List<string> errors = new List<string>();
            foreach ((HandwrittenFilter filter, FilterHelp help) in CheckedFilters)
                foreach (FilterSetter setter in filter.Setters)
                {
                    try
                    {
                        errors.AddRange(FindBadOptions(help, setter.CallWithSamples()).Select(x => $"{setter}: {x}"));
                    }
                    catch (NotSupportedException ex)
                    {
                        errors.Add($"{setter}: {ex.Message}");
                    }
                }
            AssertEmpty(errors);
        }

        /// <summary>
        /// Catches a copied setter that still writes the option of its neighbour.
        /// </summary>
        [TestMethod]
        public void Setters_DoNotShareAnOption()
        {
            List<string> errors = new List<string>();
            foreach ((HandwrittenFilter filter, FilterHelp help) in CheckedFilters)
            {
                // DrawBox.ThicknessFill() is a shortcut for Thickness("fill").
                var written = filter.Setters.Where(x => x.Name != nameof(DrawBoxFilter.ThicknessFill)).SelectMany(s => GetWrittenOptions(s).Select(o => (Setter: s.Name, Option: help.Find(o)?.Names[0] ?? o)));
                foreach (var group in written.GroupBy(x => x.Option))
                {
                    string[] setters = group.Select(x => x.Setter).Distinct().ToArray();
                    if (setters.Length > 1) errors.Add($"{filter.Type.Name}: option '{group.Key}' is written by {string.Join(", ", setters)}");
                }
            }
            AssertEmpty(errors);
        }

        /// <summary>
        /// Range(...) of a filter that has an option "range" must write that option.
        /// </summary>
        [TestMethod]
        public void Setters_NamedAfterAnOption_WriteThatOption()
        {
            List<string> errors = new List<string>();
            foreach ((HandwrittenFilter filter, FilterHelp help) in CheckedFilters)
                foreach (FilterSetter setter in filter.Setters)
                {
                    FilterHelpOption? option = help.Find(setter.Name) ?? help.Options.FirstOrDefault(o => o.Names.Any(x => Normalize(x) == Normalize(setter.Name)));
                    string[] written = GetWrittenOptions(setter);
                    if (option is not null && written.Length > 0 && !written.Any(x => option.Names.Contains(x)))
                        errors.Add($"{setter} writes {string.Join(", ", written)}");
                }
            AssertEmpty(errors);

            static string Normalize(string name) => name.Replace("_", string.Empty).ToLowerInvariant();
        }

        [TestMethod]
        public void NumberSetters_UseTheRangeOfFFmpeg()
        {
            List<string> errors = new List<string>();
            foreach ((HandwrittenFilter filter, FilterHelp help) in CheckedFilters)
                foreach (FilterSetter setter in filter.Setters)
                {
                    // Set(number) or Set(plane, number)
                    Type[] types = setter.Parameters.Select(x => Nullable.GetUnderlyingType(x.ParameterType) ?? x.ParameterType).ToArray();
                    if (types.Length == 0 || types.SkipLast(1).Any(x => !x.IsEnum)) continue;
                    object[] planes = types.SkipLast(1).Select(x => Enum.GetValues(x).GetValue(0)!).ToArray();
                    Type type = types.Last();
                    string[] written = GetWrittenOptions(setter);
                    if (!FilterSampleArguments.IsNumber(type) || written.Length != 1) continue;
                    if (help.Find(written[0]) is not { IsNumber: true, Min: double min, Max: double max } option) continue;

                    foreach (double limit in new[] { min, max })
                    {
                        // The help prints 6 digits, so a longer limit may be a little outside of the real one.
                        bool isExact = double.Parse(limit.ToString("G5", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture) == limit;
                        double inside = isExact ? limit : limit + (limit == min ? 1 : -1) * Math.Abs(limit) * 1e-5;
                        object argument = FilterSampleArguments.ToNumber(type, inside);
                        if (GetError(setter, planes.Append(argument)) is InvalidRangeException) errors.Add($"{setter} rejects {argument}, ffmpeg takes {min}..{max}");
                    }
                    foreach (double outside in new[] { min - Step(min), max + Step(max) })
                    {
                        object argument = FilterSampleArguments.ToNumber(type, outside);
                        if (option.IsInRange(Convert.ToDouble(argument, CultureInfo.InvariantCulture))) continue;
                        if (GetError(setter, planes.Append(argument)) is null) errors.Add($"{setter} accepts {argument}, ffmpeg takes {min}..{max}");
                    }

                    double Step(double limit) => type == typeof(float) || type == typeof(double) || type == typeof(decimal)
                        ? Math.Max(Math.Abs(limit) * 1e-3, 1e-4)
                        : Math.Max(Math.Abs(limit) * 1e-3, 1);
                }
            AssertEmpty(errors);
        }

        [TestMethod]
        public void EnumSetters_WriteEveryConstantOfFFmpeg()
        {
            List<string> errors = new List<string>();
            foreach ((HandwrittenFilter filter, FilterHelp help) in CheckedFilters)
                foreach (FilterSetter setter in filter.Setters.Where(x => x.Parameters.Length == 1))
                {
                    Type type = Nullable.GetUnderlyingType(setter.Parameters[0].ParameterType) ?? setter.Parameters[0].ParameterType;
                    if (!type.IsEnum) continue;

                    HashSet<string> writtenNumbers = new HashSet<string>();
                    FilterHelpOption? option = null;
                    foreach (object value in Enum.GetValues(type))
                    {
                        IReadOnlyDictionary<string, string> options;
                        try
                        {
                            options = setter.Call(value);
                        }
                        catch (Exception ex)
                        {
                            errors.Add($"{setter} throws {ex.GetType().Name} for {value}");
                            continue;
                        }
                        errors.AddRange(FindBadOptions(help, options).Select(x => $"{setter} for {value}: {x}"));
                        if (options.Count != 1) continue;
                        option = help.Find(options.First().Key);
                        string text = options.First().Value;
                        writtenNumbers.Add(option is not null && option.Constants.TryGetValue(text, out string? number) && number.Length > 0 ? number : text);
                    }
                    if (option is null) continue;
                    // Two constants with the same number are aliases, one of them is enough.
                    string[] missing = option.Constants
                        .Where(x => !writtenNumbers.Contains(x.Value.Length > 0 ? x.Value : x.Key))
                        .Select(x => x.Key)
                        .ToArray();
                    if (missing.Length > 0) errors.Add($"{setter}: {type.Name} has no value for {string.Join(", ", missing)}");
                }
            AssertEmpty(errors);
        }

        private static IEnumerable<string> FindBadOptions(FilterHelp help, IReadOnlyDictionary<string, string> options)
        {
            foreach (KeyValuePair<string, string> pair in options)
            {
                FilterHelpOption? option = help.Find(pair.Key);
                if (option is null) yield return $"{help.Name} has no option '{pair.Key}'";
                else if (!option.Accepts(pair.Value)) yield return $"{help.Name} rejects {pair.Key}={pair.Value}";
            }
        }

        private static string[] GetWrittenOptions(FilterSetter setter)
        {
            try
            {
                return setter.CallWithSamples().Keys.ToArray();
            }
            catch (NotSupportedException)
            {
                return Array.Empty<string>();// reported by Setters_WriteOnlyOptionsOfTheFilter
            }
        }

        private static Exception? GetError(FilterSetter setter, IEnumerable<object> arguments)
        {
            try
            {
                setter.Call(arguments.ToArray());
                return null;
            }
            catch (Exception ex) when (ex is InvalidRangeException or InvalidOperationException)
            {
                return ex;// InvalidOperationException is another rule than the range, such as "must be odd"
            }
        }

        private static void AssertEmpty(IEnumerable<string> errors)
        {
            string[] distinct = errors.Distinct().ToArray();
            Assert.AreEqual(0, distinct.Length, Environment.NewLine + string.Join(Environment.NewLine, distinct));
        }
    }
}
