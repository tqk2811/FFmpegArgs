namespace FFmpegArgs.Cores.Inputs
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class VideoInput : BaseInput, IAudioInput, IImageInput, ISubtitleInput
    {
        readonly List<AudioInputAVStream> _audioInputAVStreams = new List<AudioInputAVStream>();
        readonly List<ImageInputAVStream> _imageInputAVStreams = new List<ImageInputAVStream>();
        readonly List<SubtitleInputAVStream> _subtitleInputAVStreams = new List<SubtitleInputAVStream>();

        /// <summary>
        /// 
        /// </summary>
        protected VideoInput(int imageStreamCount, int audioStreamCount, int subtitleCount = 0)
        {
            if (imageStreamCount < 1) throw new InvalidRangeException($"{nameof(imageStreamCount)} should large than 0");
            if (audioStreamCount < 0) throw new InvalidRangeException($"{nameof(audioStreamCount)} should not less than 0");
            if (subtitleCount < 0) throw new InvalidRangeException($"{nameof(subtitleCount)} should not less than 0");

            for (int i = 0; i < imageStreamCount; i++)
            {
                _imageInputAVStreams.Add(new ImageInputAVStream(this, i));
            }
            for (int i = 0; i < audioStreamCount; i++)
            {
                _audioInputAVStreams.Add(new AudioInputAVStream(this, i));
            }
            for (int i = 0; i < subtitleCount; i++)
            {
                _subtitleInputAVStreams.Add(new SubtitleInputAVStream(this, i));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public override IEnumerable<InputAVStream> Streams
            => _imageInputAVStreams.Cast<InputAVStream>().Concat(_audioInputAVStreams).Concat(_subtitleInputAVStreams);


        /// <summary>
        /// 
        /// </summary>
        public virtual IEnumerable<ImageInputAVStream> ImageStreams { get { return _imageInputAVStreams; } }
        /// <summary>
        /// 
        /// </summary>
        public virtual ImageInputAVStream ImageStream => ImageStreams.First();

        /// <summary>
        /// 
        /// </summary>
        public virtual IEnumerable<AudioInputAVStream> AudioStreams { get { return _audioInputAVStreams; } }

        /// <summary>
        /// 
        /// </summary>
        public virtual AudioInputAVStream AudioStream => AudioStreams.FirstOrDefault()
            ?? throw new InvalidOperationException("The input has no audio stream: its audioStreamCount is 0");

        /// <inheritdoc/>
        public virtual IEnumerable<SubtitleInputAVStream> SubtitleStreams => _subtitleInputAVStreams;

        /// <inheritdoc/>
        public virtual SubtitleInputAVStream SubtitleStream => SubtitleStreams.First();
    }
}
