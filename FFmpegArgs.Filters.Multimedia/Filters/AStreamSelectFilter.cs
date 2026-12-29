/*
(a)streamselect AVOptions:
  inputs            <int>        ..FVA...... number of input streams (from 2 to INT_MAX) (default 2)
  map               <string>     ..FVA....T. input indexes to remap to outputs
*/
namespace FFmpegArgs.Filters.Multimedia
{
    /// <summary>
    /// ..C astreamselect      N-&gt;N       Select audio streams<br></br>
    /// https://ffmpeg.org/ffmpeg-filters.html#streamselect_002c-astreamselect
    /// </summary>
    public class AStreamSelectFilter : AudioToAudioFilter, ICommandSupport
    {
        internal AStreamSelectFilter(int[] map, params AudioMap[] mapsIn) : base("astreamselect", mapsIn)
        {
            if (mapsIn.Length < 2) throw new InvalidRangeException($"{nameof(mapsIn)} requires at least 2 inputs");
            if (map == null || map.Length == 0) throw new ArgumentNullException(nameof(map));
            if (map.Any(x => x < 0 || x >= mapsIn.Length))
                throw new InvalidRangeException($"{nameof(map)} index out of range [0,{mapsIn.Length - 1}]");
            this.SetOption("inputs", mapsIn.Length);
            this.SetOption("map", string.Join(" ", map));
            AddMultiMapOut(map.Length);//output count = number of mapped indexes
        }
    }
    /// <summary>
    ///
    /// </summary>
    public static class AStreamSelectFilterExtension
    {
        /// <summary>
        /// Select audio streams: remap N input audio streams to outputs.<br></br>
        /// Output count equals the number of indexes in <paramref name="map"/>; output[i] takes input[map[i]].
        /// </summary>
        /// <param name="mapsIn">Input audio maps (at least 2).</param>
        /// <param name="map">Input indexes to remap to outputs (e.g. <c>1, 0</c> swaps the two streams).</param>
        /// <returns></returns>
        public static AStreamSelectFilter AStreamSelectFilter(this IEnumerable<AudioMap> mapsIn, params int[] map)
            => new AStreamSelectFilter(map, (mapsIn ?? throw new ArgumentNullException(nameof(mapsIn))).ToArray());
    }
}
