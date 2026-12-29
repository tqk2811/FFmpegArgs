using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FFmpegArgs.Cores.Filters
{
    /// <summary>
    /// 
    /// </summary>
    public class FilterGraph : IFilterGraph, IImageFilterGraph, IAudioFilterGraph
    {
        /// <summary>
        /// 
        /// </summary>
        public IEnumerable<IFilter> Filters { get { return _filters; } }

        readonly List<IFilter> _filters = new List<IFilter>();

        int AddFilter(IFilter filter)
        {
            if (filter == null)
                throw new ArgumentNullException(nameof(filter));

            if (_filters.IndexOf(filter) >= 0)
                throw new InvalidOperationException("this filter was added");

            if (!this.Equals(filter.FilterGraph))
                throw new InvalidOperationException("this filter.FilterGraph not same with this FilterGraph");


            _filters.Add(filter);
            return _filters.IndexOf(filter);
        }

        int IFilterGraph.AddFilter(IFilter filter) => AddFilter(filter);
        int IImageFilterGraph.AddFilter<TIn, TOut>(BaseFilter<TIn, TOut> filter) => AddFilter(filter);
        int IAudioFilterGraph.AddFilter<TIn, TOut>(BaseFilter<TIn, TOut> filter) => AddFilter(filter);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="withNewLine">if true, Join filter with <see cref="Environment.NewLine"/></param>
        /// <param name="useChain">Make filter smaller by skipping map [map_name]</param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException">Have map not bind</exception>
        public string GetFiltersArgs(bool withNewLine = false, bool useChain = true)
        {
            var filter_not_bind = Filters.FirstOrDefault(x => x.MapsOut.Any(y => !y.IsMapped));
            if (filter_not_bind != null)
                throw new InvalidOperationException($"Have Map in filter \"{filter_not_bind.FilterName}\" are not bind");
            string joinValue = withNewLine ? $";{Environment.NewLine}" : ";";
            if (useChain)
            {
                var chains = FilterChain.BuildChains(Filters, true);
                return string.Join(joinValue, chains.Select(x => x.GetChainValue(true, true)));
            }
            else
            {
                return string.Join(joinValue, Filters.Select(x => x.GetFilterValue()));
            }
        }

        /// <summary>
        /// Build only the given <paramref name="filters"/> of this graph, with custom link labels
        /// (ex: ffplay requires the open ends of a graph to be named [in] and [out]).<br></br>
        /// Unlike <see cref="GetFiltersArgs(bool, bool)"/>, maps which are not bound are not checked.
        /// </summary>
        /// <param name="filters">Filters to write, in order</param>
        /// <param name="getLabel">Label (without brackets) of a map</param>
        /// <param name="withNewLine">if true, Join filter with <see cref="Environment.NewLine"/></param>
        /// <param name="useChain">Make filter smaller by skipping map [map_name]</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public string GetFiltersArgs(IEnumerable<IFilter> filters, Func<BaseMap, string> getLabel, bool withNewLine = false, bool useChain = true)
        {
            if (filters == null) throw new ArgumentNullException(nameof(filters));
            if (getLabel == null) throw new ArgumentNullException(nameof(getLabel));
            IEnumerable<FilterChain> chains = useChain
                ? FilterChain.BuildChains(filters, true)
                : filters.Select(x => new FilterChain(new List<IFilter>() { x }));
            return string.Join(withNewLine ? $";{Environment.NewLine}" : ";", chains.Select(x => x.GetChainValue(true, true, getLabel)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public string GetFiltersInputArgs()
        {
            var chains = FilterChain.BuildChains(Filters, false);
            if (chains.Count() != 1) throw new InvalidOperationException($"Filter input allow only one chain");
            return chains.First().GetChainValue(false, false);
        }

    }
}
