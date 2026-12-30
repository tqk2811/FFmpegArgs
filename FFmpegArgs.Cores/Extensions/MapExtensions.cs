namespace FFmpegArgs.Cores.Extensions
{
    internal static class MapExtensions
    {
        /// <summary>
        /// True if a map other than an input map appears more than once: <see cref="BaseMap.IsMapped"/> does not see this yet,
        /// because none of the maps of the call is bound.
        /// </summary>
        internal static bool HasRepeatedMap(this IEnumerable<BaseMap> maps)
        {
            HashSet<BaseMap> seen = new HashSet<BaseMap>();
            return maps.Any(x => !x.IsInput && !seen.Add(x));
        }
    }
}
