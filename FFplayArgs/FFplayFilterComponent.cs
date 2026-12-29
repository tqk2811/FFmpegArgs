namespace FFplayArgs
{
    /// <summary>
    /// A group of connected filters which goes from one stream of the input to one open output:
    /// the value of one -vf or -af option.
    /// </summary>
    internal sealed class FFplayFilterComponent
    {
        const string LavfiHint = "To mix audio and video, put the whole graph in an input of format lavfi "
            + "and name its outputs [out0], [out1]";

        readonly FilterGraph _filterGraph;
        readonly IReadOnlyList<IFilter> _filters;
        readonly BaseMap _input;
        readonly BaseMap _output;

        /// <summary>
        ///
        /// </summary>
        /// <param name="filterGraph"></param>
        /// <param name="filters">Connected filters of <paramref name="filterGraph"/></param>
        /// <exception cref="InvalidOperationException">ffplay can not run these filters</exception>
        internal FFplayFilterComponent(FilterGraph filterGraph, IReadOnlyList<IFilter> filters)
        {
            _filterGraph = filterGraph;
            _filters = filters;

            IFilter? mixed = filters.FirstOrDefault(x => LinkedMaps(x).Any(IsAudioMap) && LinkedMaps(x).Any(y => !IsAudioMap(y)));
            if (mixed != null)
                throw new InvalidOperationException(
                    $"Filter \"{mixed.FilterName}\" mixes audio and video, but ffplay only has -vf (video to video) and -af (audio to audio). {LavfiHint}.");

            IsAudio = filters.SelectMany(LinkedMaps).Any(IsAudioMap);

            var inputs = filters.SelectMany(x => x.MapsIn.Where(y => y.IsInput).Select(y => (Filter: x, Map: y))).ToList();
            if (inputs.Count == 0)
                throw new InvalidOperationException(
                    $"Filter {Names(filters)} is not connected to the input, ffplay only plays filters fed by its input. " +
                    "Use the source filter as input (format lavfi) instead.");
            if (inputs.Select(x => x.Map.InputAVStream).Distinct().Count() > 1)
                throw new InvalidOperationException(
                    $"Filter {Names(inputs.Select(x => x.Filter))} use several streams of the input, ffplay only decodes one {MediaName} stream. " +
                    "Use an input of format lavfi (movie/amovie filter) instead.");
            if (inputs.Count > 1)
                throw new InvalidOperationException(
                    $"The same input map is used {inputs.Count} times by filter {Names(inputs.Select(x => x.Filter))}, ffplay only allows once. " +
                    $"Duplicate it with filter \"{(IsAudio ? "asplit" : "split")}\" first.");

            var outputs = filters
                .SelectMany(x => x.MapsOut.Select(y => (Filter: x, Map: y)))
                .Where(x => !filters.Any(y => y.MapsIn.Contains(x.Map)))
                .ToList();
            if (outputs.Count == 0)
                throw new InvalidOperationException(
                    $"Filter {Names(filters)} have no open output, ffplay needs exactly one {MediaName} output to play.");
            if (outputs.Count > 1)
                throw new InvalidOperationException(
                    $"Filter {Names(outputs.Select(x => x.Filter))} have {outputs.Count} open outputs, ffplay needs exactly one {MediaName} output to play. " +
                    $"Merge them or end the others with filter \"{(IsAudio ? "anullsink" : "nullsink")}\".");

            _input = inputs[0].Map;
            _output = outputs[0].Map;
        }

        /// <summary>
        /// true: -af, false: -vf
        /// </summary>
        internal bool IsAudio { get; }

        /// <summary>
        /// Stream specifier of the input stream used by the filters (ex: v:0)
        /// </summary>
        internal string StreamSpecifier
            => FormattableString.Invariant($"{(IsAudio ? "a" : "v")}:{_input.InputAVStream!.StreamIndex}");

        /// <summary>
        /// Names of the filters, for messages
        /// </summary>
        internal string FilterNames => Names(_filters);

        string MediaName => IsAudio ? "audio" : "video";

        internal string GetFilterArgs(bool withNewLine, bool useChain)
            => _filterGraph.GetFiltersArgs(_filters, GetLabel, withNewLine, useChain);

        string GetLabel(BaseMap map)
        {
            if (ReferenceEquals(map, _input)) return "in";
            if (ReferenceEquals(map, _output)) return "out";
            return map.MapName;
        }

        /// <summary>
        /// Source filters have an input map without name, which is not a link
        /// </summary>
        static IEnumerable<BaseMap> LinkedMaps(IFilter filter)
            => filter.MapsIn.Where(x => !string.IsNullOrWhiteSpace(x.MapName)).Concat(filter.MapsOut);

        static bool IsAudioMap(BaseMap map) => map is AudioMap;

        static string Names(IEnumerable<IFilter> filters)
            => string.Join(", ", filters.Select(x => $"\"{x.FilterName}\"").Distinct());
    }
}
