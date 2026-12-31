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

        readonly List<AudioMap> _audioMaps = new List<AudioMap>();
        readonly List<ImageMap> _imageMaps = new List<ImageMap>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="imageMaps"></param>
        /// <param name="audioMaps"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public VideoMap(IEnumerable<ImageMap> imageMaps, IEnumerable<AudioMap> audioMaps)
        {
            // enumerate once: a lazy sequence may create new filters each time
            _imageMaps.AddRange(imageMaps ?? throw new ArgumentNullException(nameof(imageMaps)));
            _audioMaps.AddRange(audioMaps ?? throw new ArgumentNullException(nameof(audioMaps)));
            if (_imageMaps.Any(x => x == null)) throw new ArgumentNullException(nameof(imageMaps));
            if (_audioMaps.Any(x => x == null)) throw new ArgumentNullException(nameof(audioMaps));
            if (_imageMaps.Select(x => x.FilterGraph).Concat(_audioMaps.Select(x => x.FilterGraph)).Distinct().Count() != 1)
            {
                throw new InvalidOperationException("Map input are not same FilterGraph");
            }
        }
    }
}
