namespace FFplayArgs
{
    /// <summary>
    /// ffplay has no -filter_complex: a <see cref="FilterGraph"/> is split into one video (-vf) and one audio (-af) graph.
    /// </summary>
    internal sealed class FFplayFilters
    {
        /// <summary>
        ///
        /// </summary>
        /// <param name="filterGraph"></param>
        /// <exception cref="InvalidOperationException">ffplay can not run this graph</exception>
        internal FFplayFilters(FilterGraph filterGraph)
        {
            List<FFplayFilterComponent> components = GetConnectedFilters(filterGraph.Filters.ToList())
                .Select(x => new FFplayFilterComponent(filterGraph, x))
                .ToList();
            Video = GetSingle(components.Where(x => !x.IsAudio).ToList(), "video", "-vf");
            Audio = GetSingle(components.Where(x => x.IsAudio).ToList(), "audio", "-af");
        }

        internal FFplayFilterComponent? Video { get; }

        internal FFplayFilterComponent? Audio { get; }

        static FFplayFilterComponent? GetSingle(IReadOnlyList<FFplayFilterComponent> components, string mediaName, string option)
        {
            if (components.Count > 1)
                throw new InvalidOperationException(
                    $"There are {components.Count} separate {mediaName} filter graphs ({string.Join(" and ", components.Select(x => x.FilterNames))}), " +
                    $"ffplay only allows one ({option}).");
            return components.FirstOrDefault();
        }

        /// <summary>
        /// Order of filters is kept
        /// </summary>
        static IEnumerable<IReadOnlyList<IFilter>> GetConnectedFilters(IReadOnlyList<IFilter> filters)
        {
            HashSet<IFilter> visited = new HashSet<IFilter>();
            foreach (IFilter first in filters)
            {
                if (!visited.Add(first)) continue;
                HashSet<IFilter> connected = new HashSet<IFilter>() { first };
                Queue<IFilter> queue = new Queue<IFilter>(connected);
                while (queue.Count > 0)
                {
                    IFilter current = queue.Dequeue();
                    foreach (IFilter next in filters.Where(x => !visited.Contains(x) && IsConnected(current, x)))
                    {
                        visited.Add(next);
                        connected.Add(next);
                        queue.Enqueue(next);
                    }
                }
                yield return filters.Where(connected.Contains).ToList();
            }
        }

        static bool IsConnected(IFilter a, IFilter b)
            => a.MapsOut.Any(x => b.MapsIn.Contains(x))
            || b.MapsOut.Any(x => a.MapsIn.Contains(x))
            // both fed by the same stream of the input
            || a.MapsIn.Any(x => x.IsInput && b.MapsIn.Any(y => ReferenceEquals(x.InputAVStream, y.InputAVStream)));
    }
}
