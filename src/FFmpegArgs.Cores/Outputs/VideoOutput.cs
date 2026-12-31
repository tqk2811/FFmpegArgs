namespace FFmpegArgs.Cores.Outputs
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class VideoOutput : BaseOutput, IAudioOutput, IImageOutput, ISubtitleOutput
    {
        readonly List<ImageOutputAVStream> _imageOutputAVStreams = new List<ImageOutputAVStream>();
        readonly List<AudioOutputAVStream> _audioOutputAVStreams = new List<AudioOutputAVStream>();
        readonly List<ImageMap> _imageMaps = new List<ImageMap>();
        readonly List<AudioMap> _audioMaps = new List<AudioMap>();
        readonly List<SubtitleOutputAVStream> _subtitleOutputAVStreams = new List<SubtitleOutputAVStream>();
        readonly List<SubtitleMap> _subtitleMaps = new List<SubtitleMap>();

        /// <summary>
        /// 
        /// </summary>
        public override IEnumerable<OutputAVStream> Streams
            => _imageOutputAVStreams.Cast<OutputAVStream>().Concat(_audioOutputAVStreams).Concat(_subtitleOutputAVStreams);



        /// <summary>
        /// 
        /// </summary>
        public virtual IEnumerable<ImageOutputAVStream> ImageStreams => _imageOutputAVStreams;

        /// <summary>
        /// 
        /// </summary>
        public virtual ImageOutputAVStream ImageStream => ImageStreams.First();

        /// <summary>
        /// 
        /// </summary>
        public virtual IEnumerable<AudioOutputAVStream> AudioStreams => _audioOutputAVStreams;

        /// <summary>
        /// 
        /// </summary>
        public virtual AudioOutputAVStream AudioStream => AudioStreams.First();

        /// <inheritdoc/>
        public virtual IEnumerable<SubtitleOutputAVStream> SubtitleStreams => _subtitleOutputAVStreams;

        /// <inheritdoc/>
        public virtual SubtitleOutputAVStream SubtitleStream => SubtitleStreams.First();




        /// <summary>
        /// 
        /// </summary>
        public virtual IEnumerable<ImageMap> ImageMaps => _imageMaps;

        /// <summary>
        /// 
        /// </summary>
        public virtual ImageMap ImageMap => ImageMaps.First();

        /// <summary>
        /// 
        /// </summary>
        public virtual IEnumerable<AudioMap> AudioMaps => _audioMaps;

        /// <summary>
        /// 
        /// </summary>
        public virtual AudioMap AudioMap => AudioMaps.First();

        /// <inheritdoc/>
        public virtual IEnumerable<SubtitleMap> SubtitleMaps => _subtitleMaps;

        /// <inheritdoc/>
        public virtual SubtitleMap SubtitleMap => SubtitleMaps.First();


        /// <summary>
        /// 
        /// </summary>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        protected VideoOutput(IEnumerable<ImageMap> imageMaps, IEnumerable<AudioMap> audioMaps)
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
        protected VideoOutput(IEnumerable<ImageMap> imageMaps, IEnumerable<AudioMap> audioMaps, IEnumerable<SubtitleMap> subtitleMaps)
            : this(
                  (imageMaps ?? throw new ArgumentNullException(nameof(imageMaps))).ToArray(),
                  (audioMaps ?? throw new ArgumentNullException(nameof(audioMaps))).ToArray(),
                  (subtitleMaps ?? throw new ArgumentNullException(nameof(subtitleMaps))).ToArray())
        {
        }

        /// <summary>
        /// Takes arrays, because a lazy sequence may create new filters each time it is enumerated.
        /// </summary>
        private VideoOutput(ImageMap[] imageMaps, AudioMap[] audioMaps, SubtitleMap[] subtitleMaps)
            : base(imageMaps.Concat<BaseMap>(audioMaps).Concat(subtitleMaps).ToArray())
        {
            _imageMaps.AddRange(imageMaps);
            _audioMaps.AddRange(audioMaps);
            _subtitleMaps.AddRange(subtitleMaps);

            for (int i = 0; i < _imageMaps.Count; i++)
            {
                _imageOutputAVStreams.Add(new ImageOutputAVStream(_imageMaps[i], i));
            }
            for (int i = 0; i < _audioMaps.Count; i++)
            {
                _audioOutputAVStreams.Add(new AudioOutputAVStream(_audioMaps[i], i));
            }
            for (int i = 0; i < _subtitleMaps.Count; i++)
            {
                _subtitleOutputAVStreams.Add(new SubtitleOutputAVStream(_subtitleMaps[i], i));
            }
        }
    }
}
