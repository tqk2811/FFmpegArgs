namespace FFmpegArgs.Cores.Outputs
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class BaseOutput : BaseInputOutput, IOutput
    {
        /// <summary>
        /// 
        /// </summary>
        protected const int StdOut = 1;

        /// <summary>
        /// 
        /// </summary>
        public IFilterGraph FilterGraph { get; }

        /// <summary>
        /// 
        /// </summary>
        public abstract IEnumerable<OutputAVStream> Streams { get; }

        /// <summary>
        /// Without <see cref="BaseArgsOption.RepeatedOptions"/>: <see cref="GetAVStreamArgs"/> writes them.
        /// </summary>
        /// <returns></returns>
        public override IEnumerable<string> GetOptionArgs()
        {
            foreach (var item in Options)
            {
                yield return item.Key;
                yield return item.Value;
            }
        }

        /// <summary>
        /// The streams, then <see cref="BaseArgsOption.RepeatedOptions"/>: a -map added there must come after the maps of
        /// <see cref="Streams"/>, whose options count on being the first streams of the output (-c:v:0).
        /// </summary>
        /// <returns></returns>
        public override IEnumerable<string> GetAVStreamArgs()
        {
            return Streams.SelectMany(x => x.GetAllArgs()).Concat(RepeatedOptions.SelectMany(x => new[] { x.Key, x.Value }));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="baseMaps"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        internal BaseOutput(params BaseMap[] baseMaps)
        {
            if (baseMaps.Any(x => x == null)) throw new ArgumentNullException(nameof(baseMaps));
            if (baseMaps.Length == 0) throw new InvalidOperationException("Output needs at least one map");
            // ffmpeg selects streams by itself when it skips every map, so it would write another stream
            if (baseMaps.All(x => x is SubtitleMap { IsOptional: true })) throw new InvalidOperationException("Output needs at least one map which is not optional");
            if (baseMaps.Any(x => !x.IsInput && x.IsMapped)) throw new InvalidOperationException($"Some map to Output was Mapped, map only one-to-one except map from input");
            if (baseMaps.HasRepeatedMap()) throw new InvalidOperationException("The same map is given twice to Output, map only one-to-one except map from input");
            var filterGraphs = baseMaps.Select(x => x.FilterGraph).Distinct().ToList();
            if (filterGraphs.Count != 1) throw new InvalidOperationException($"Map to Output are not same FilterGraph");
            this.FilterGraph = filterGraphs.First();
        }
    }
}
