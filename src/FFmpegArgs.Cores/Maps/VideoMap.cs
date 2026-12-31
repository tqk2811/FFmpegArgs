namespace FFmpegArgs.Cores.Maps
{
    /// <summary>
    /// 
    /// </summary>
    public class VideoMap
    {
        /// <summary>
        /// 
        /// </summary>
        public IEnumerable<AudioMap> AudioMaps => _audioMaps;

        /// <summary>
        /// 
        /// </summary>
        public IEnumerable<ImageMap> ImageMaps => _imageMaps;

        /// <summary>
        /// Empty unless the input was created with a subtitle count
        /// </summary>
        public IEnumerable<SubtitleMap> SubtitleMaps => _subtitleMaps;

        readonly List<AudioMap> _audioMaps = new List<AudioMap>();
        readonly List<ImageMap> _imageMaps = new List<ImageMap>();
        readonly List<SubtitleMap> _subtitleMaps = new List<SubtitleMap>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="imageMaps"></param>
        /// <param name="audioMaps"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public VideoMap(IEnumerable<ImageMap> imageMaps, IEnumerable<AudioMap> audioMaps)
            : this(imageMaps, audioMaps, Enumerable.Empty<SubtitleMap>())
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="imageMaps"></param>
        /// <param name="audioMaps"></param>
        /// <param name="subtitleMaps"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public VideoMap(IEnumerable<ImageMap> imageMaps, IEnumerable<AudioMap> audioMaps, IEnumerable<SubtitleMap> subtitleMaps)
        {
            // enumerate once: a lazy sequence may create new filters each time
            _imageMaps.AddRange(imageMaps ?? throw new ArgumentNullException(nameof(imageMaps)));
            _audioMaps.AddRange(audioMaps ?? throw new ArgumentNullException(nameof(audioMaps)));
            _subtitleMaps.AddRange(subtitleMaps ?? throw new ArgumentNullException(nameof(subtitleMaps)));
            if (_imageMaps.Any(x => x == null)) throw new ArgumentNullException(nameof(imageMaps));
            if (_audioMaps.Any(x => x == null)) throw new ArgumentNullException(nameof(audioMaps));
            if (_subtitleMaps.Any(x => x == null)) throw new ArgumentNullException(nameof(subtitleMaps));
            if (_imageMaps.Concat<BaseMap>(_audioMaps).Concat(_subtitleMaps).Select(x => x.FilterGraph).Distinct().Count() != 1)
            {
                throw new InvalidOperationException("Map input are not same FilterGraph");
            }
        }
    }
}
