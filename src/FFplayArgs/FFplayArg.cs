namespace FFplayArgs
{
    /// <summary>
    /// Arguments of ffplay: one input, optional video filters (-vf) and audio filters (-af).
    /// </summary>
    public class FFplayArg : BaseArgsOptionFlag, IFFplayArg
    {
        const string VideoFilterOption = "-vf";
        const string AudioFilterOption = "-af";
        const string VideoStreamOption = "-vst";
        const string AudioStreamOption = "-ast";
        const string StreamCodecOption = "-c";

        readonly List<BaseInput> _inputs = new List<BaseInput>();

        /// <summary>
        /// ffplay plays exactly one input
        /// </summary>
        public IEnumerable<BaseInput> Inputs { get { return _inputs; } }

        /// <summary>
        /// Filters between the input and the player.<br></br>
        /// Video filters and audio filters must be separate graphs, each one starts from one stream of the input and
        /// ends with exactly one open output, which is played (it does not have to be mapped to an output).
        /// </summary>
        public FilterGraph FilterGraph { get; } = new FilterGraph();





        /// <summary>
        ///
        /// </summary>
        /// <param name="audio"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException">ffplay only allows one input</exception>
        public IEnumerable<AudioMap> AddInput(AudioInput audio) => AddAudiosInput(audio);

        /// <summary>
        ///
        /// </summary>
        /// <param name="image"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException">ffplay only allows one input</exception>
        public IEnumerable<ImageMap> AddInput(ImageInput image) => AddImagesInput(image);

        /// <summary>
        ///
        /// </summary>
        /// <param name="video"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException">ffplay only allows one input</exception>
        public VideoMap AddInput(VideoInput video) => AddVideoInput(video);

        /// <summary>
        /// Audio with multi channel
        /// </summary>
        /// <param name="audio"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException">ffplay only allows one input</exception>
        public IEnumerable<AudioMap> AddAudiosInput(AudioInput audio)
        {
            if (audio == null) throw new ArgumentNullException(nameof(audio));
            SetInput(audio);
            return audio.AudioStreams.Select(x => new AudioMap(this, FilterGraph, x)).ToList();
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="image"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException">ffplay only allows one input</exception>
        public IEnumerable<ImageMap> AddImagesInput(ImageInput image)
        {
            if (image == null) throw new ArgumentNullException(nameof(image));
            SetInput(image);
            return image.ImageStreams.Select(x => new ImageMap(this, FilterGraph, x)).ToList();
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="video"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException">ffplay only allows one input</exception>
        public VideoMap AddVideoInput(VideoInput video)
        {
            if (video == null) throw new ArgumentNullException(nameof(video));
            SetInput(video);
            return new VideoMap(
                video.ImageStreams.Select(x => new ImageMap(this, FilterGraph, x)).ToList(),
                video.AudioStreams.Select(x => new AudioMap(this, FilterGraph, x)).ToList(),
                video.SubtitleStreams.Select(x => new SubtitleMap(this, FilterGraph, x)).ToList());
        }

        void SetInput(BaseInput input)
        {
            if (_inputs.Count > 0) throw new InvalidOperationException("ffplay only allows one input, an input was added before");
            _inputs.Add(input);
        }





        /// <summary>
        ///
        /// </summary>
        /// <returns></returns>
        public IEnumerable<string> GetGlobalArgs()
        {
            return GetFlagArgs().Concat(GetOptionArgs());
        }

        /// <summary>
        ///
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException">There is no input, or a decoder is set on a stream of the input</exception>
        public IEnumerable<string> GetInputsArgs()
        {
            if (_inputs.Count == 0) throw new InvalidOperationException("Input is empty");
            foreach (InputAVStream stream in _inputs.SelectMany(x => x.Streams)) ThrowIfHasCodec(stream);
            return _inputs.SelectMany(x => x.GetAllArgs());
        }

        /// <summary>
        /// ffplay has no option -c ("Option not found"), it takes the decoder from options of its own.
        /// </summary>
        static void ThrowIfHasCodec(InputAVStream stream)
        {
            if (!stream.Options.TryGetValue(StreamCodecOption, out string? codec)) return;
            bool isAudio = stream is IAudio;
            string method = isAudio ? nameof(FFplayAdvancedOptionsExtension.Acodec) : nameof(FFplayAdvancedOptionsExtension.Vcodec);
            string mediaType = $"{nameof(CodecMediaType)}.{(isAudio ? CodecMediaType.Audio : CodecMediaType.Video)}";
            throw new InvalidOperationException(FormattableString.Invariant(
                $"Codec \"{codec}\" is set on {(isAudio ? "audio" : "video")} stream {stream.StreamIndex} of the input, but ffplay has no codec option for a stream. ")
                + $"Use {method}(\"{codec}\") or Codec({mediaType}, \"{codec}\") of {nameof(FFplayArg)} instead.");
        }

        /// <summary>
        /// The filtergraph passed to -vf, null if <see cref="FilterGraph"/> has no video filter
        /// </summary>
        /// <param name="withNewLine">if true, Join filter with <see cref="Environment.NewLine"/></param>
        /// <param name="useChain">Make filter smaller by skipping map [map_name]</param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException">ffplay can not run <see cref="FilterGraph"/></exception>
        public string? GetVideoFilterArgs(bool withNewLine = false, bool useChain = true)
            => new FFplayFilters(FilterGraph).Video?.GetFilterArgs(withNewLine, useChain);

        /// <summary>
        /// The filtergraph passed to -af, null if <see cref="FilterGraph"/> has no audio filter
        /// </summary>
        /// <param name="withNewLine">if true, Join filter with <see cref="Environment.NewLine"/></param>
        /// <param name="useChain">Make filter smaller by skipping map [map_name]</param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException">ffplay can not run <see cref="FilterGraph"/></exception>
        public string? GetAudioFilterArgs(bool withNewLine = false, bool useChain = true)
            => new FFplayFilters(FilterGraph).Audio?.GetFilterArgs(withNewLine, useChain);

        /// <summary>
        ///
        /// </summary>
        /// <param name="useChain"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException">There is no input, a decoder is set on a stream of the input, or ffplay can not run <see cref="FilterGraph"/></exception>
        public IEnumerable<string> GetFullCommandline(bool useChain = true)
            => GetFullCommandlineWithFilterScript(null, null, useChain);

        /// <summary>
        /// Load the filters from files (-/vf and -/af, requires ffplay 7.0 or newer).<br></br>
        /// Content of the files: <see cref="GetVideoFilterArgs(bool, bool)"/> and <see cref="GetAudioFilterArgs(bool, bool)"/>.
        /// </summary>
        /// <param name="videoScriptPath">File with the video filters, null to write them (if any) in the command line</param>
        /// <param name="audioScriptPath">File with the audio filters, null to write them (if any) in the command line</param>
        /// <param name="useChain">Used for the filters written in the command line</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException">A path is given but <see cref="FilterGraph"/> has no filter of that type</exception>
        /// <exception cref="InvalidOperationException">There is no input, a decoder is set on a stream of the input, or ffplay can not run <see cref="FilterGraph"/></exception>
        public IEnumerable<string> GetFullCommandlineWithFilterScript(string? videoScriptPath, string? audioScriptPath, bool useChain = true)
        {
            FFplayFilters filters = new FFplayFilters(FilterGraph);
            if (filters.Video == null && videoScriptPath != null)
                throw new ArgumentException($"{nameof(FilterGraph)} has no video filter", nameof(videoScriptPath));
            if (filters.Audio == null && audioScriptPath != null)
                throw new ArgumentException($"{nameof(FilterGraph)} has no audio filter", nameof(audioScriptPath));

            List<string> args =
            [
                .. GetGlobalArgs(),
                .. GetInputsArgs(),
                .. GetFilterArgs(filters.Video, VideoFilterOption, VideoStreamOption, videoScriptPath, useChain),
                .. GetFilterArgs(filters.Audio, AudioFilterOption, AudioStreamOption, audioScriptPath, useChain),
            ];
            return args;
        }

        IEnumerable<string> GetFilterArgs(
            FFplayFilterComponent? component,
            string filterOption,
            string streamOption,
            string? scriptPath,
            bool useChain)
        {
            if (component == null) return Enumerable.Empty<string>();
            if (Options.ContainsKey(filterOption))
                throw new InvalidOperationException(
                    $"Option '{filterOption}' can not be used together with filter {component.FilterNames} of {nameof(FilterGraph)}");

            List<string> args = new List<string>();
            // Without it ffplay plays the "best" stream, which may not be the one the filters were built for
            if (!Options.ContainsKey(streamOption))
            {
                args.Add(streamOption);
                args.Add(component.StreamSpecifier);
            }
            if (scriptPath == null)
            {
                args.Add(filterOption);
                args.Add(component.GetFilterArgs(false, useChain));
            }
            else
            {
                if (string.IsNullOrWhiteSpace(scriptPath)) throw new ArgumentException("Path of filter script is empty", nameof(scriptPath));
                args.Add(filterOption.Insert(1, "/"));
                args.Add(scriptPath);
            }
            return args;
        }

        public override IEnumerable<string> GetAllArgs() => GetFullCommandline(true);
    }
}
