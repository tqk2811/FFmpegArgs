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
        public void Factories_WriteOnlyOptionsOfTheFilter()
        {
            List<string> errors = new List<string>();
            foreach ((HandwrittenFilter filter, FilterHelp help) in CheckedFilters)
                foreach (MethodInfo factory in filter.Factories)
                    errors.AddRange(FindBadOptions(help, filter.Create(factory).Options).Select(x => $"{filter.Type.Name} factory: {x}"));
            AssertEmpty(errors);
        }

        private static IEnumerable<string> FindBadOptions(FilterHelp help, IReadOnlyDictionary<string, string> options)
        {
            foreach (KeyValuePair<string, string> pair in options)
            {
                if (pair.Key == "enable" && help.HasTimeline) continue;
                if (pair.Key == "threads" && help.HasSliceThreading) continue;
                FilterHelpOption? option = help.Find(pair.Key);
                if (option is null) yield return $"{help.Name} has no option '{pair.Key}'";
                else if (!option.Accepts(pair.Value)) yield return $"{help.Name} rejects {pair.Key}={pair.Value}";
            }
        }

        private static void AssertEmpty(IEnumerable<string> errors)
        {
            string[] distinct = errors.Distinct().ToArray();
            Assert.AreEqual(0, distinct.Length, Environment.NewLine + string.Join(Environment.NewLine, distinct));
        }
    }
}
