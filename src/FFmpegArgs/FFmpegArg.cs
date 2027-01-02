using System.Diagnostics;

namespace FFmpegArgs
{
    /// <summary>
    /// 
    /// </summary>
    public class FFmpegArg : BaseArgsOptionFlag, IFFmpegArg
    {
        /// <summary>
        /// 
        /// </summary>
        public IEnumerable<BaseInput> Inputs { get { return _inputs; } }
        /// <summary>
        /// 
        /// </summary>
        public IEnumerable<BaseOutput> Outputs { get { return _outputs; } }



        readonly List<BaseInput> _inputs = new List<BaseInput>();
        readonly List<BaseOutput> _outputs = new List<BaseOutput>();

        /// <summary>
        /// 
        /// </summary>
        public FilterGraph FilterGraph { get; } = new FilterGraph();

        /// <summary>
        /// Without -y: ffmpeg does not overwrite an existing output file, see <see cref="FFmpegArg(bool)"/>
        /// </summary>
        public FFmpegArg()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="overWriteOutput"><see langword="true"/>: add -y, ffmpeg overwrites existing output files.<br></br>
        /// <see langword="false"/>: add nothing, same as <see cref="FFmpegArg()"/>. If an output file exists, ffmpeg does not render
        /// but still exits with 0; EnsureSuccess of the render result throws in that case.</param>
        public FFmpegArg(bool overWriteOutput)// not an optional parameter: generic code needs the parameterless constructor (where T : new())
        {
            if (overWriteOutput) this.SetFlag("-y");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="audio"></param>
        /// <returns></returns>
        public IEnumerable<AudioMap> AddInput(AudioInput audio) => AddAudiosInput(audio);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="image"></param>
        /// <returns></returns>
        public IEnumerable<ImageMap> AddInput(ImageInput image) => AddImagesInput(image);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="video"></param>
        /// <returns></returns>
        public VideoMap AddInput(VideoInput video) => AddVideoInput(video);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="subtitle"></param>
        /// <returns></returns>
        public IEnumerable<SubtitleMap> AddInput(SubtitleInput subtitle) => AddSubtitlesInput(subtitle);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="audio"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="InvalidRangeException"></exception>
        public IEnumerable<AudioMap> AddAudiosInput(AudioInput audio)
        {
            if (audio == null) throw new ArgumentNullException(nameof(audio));
            if (_inputs.Contains(audio)) throw new InvalidOperationException("Sound was add to input before");
            //if (count <= 0) throw new InvalidRangeException($"{nameof(count)} must be greater than 0");
            if (audio.PipeStream != null && _inputs.FirstOrDefault(x => x.PipeStream != null)?.PipeStream != null)
                throw new InvalidOperationException("Only allow one PipeStream (stdin)");
            _inputs.Add(audio);

            List<AudioMap> results = new List<AudioMap>();
            foreach (var inputStream in audio.AudioStreams)
            {
                results.Add(new AudioMap(this, FilterGraph, inputStream));
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="image"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="InvalidRangeException"></exception>
        public IEnumerable<ImageMap> AddImagesInput(ImageInput image)
        {
            if (image == null) throw new ArgumentNullException(nameof(image));
            if (_inputs.Contains(image)) throw new InvalidOperationException("Image was add to input before");
            //if (count <= 0) throw new InvalidRangeException($"{nameof(count)} must be greater than 0");
            if (image.PipeStream != null && _inputs.FirstOrDefault(x => x.PipeStream != null)?.PipeStream != null)
                throw new InvalidOperationException("Only allow one PipeStream (stdin)");
            _inputs.Add(image);

            List<ImageMap> results = new List<ImageMap>();
            foreach (var inputStream in image.ImageStreams)
            {
                results.Add(new ImageMap(this, FilterGraph, inputStream));
            }
            return results;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="video"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public VideoMap AddVideoInput(VideoInput video)
        {
            if (video == null) throw new ArgumentNullException(nameof(video));
            if (_inputs.Contains(video)) throw new InvalidOperationException("Video was add to input before");
            if (video.PipeStream != null && _inputs.FirstOrDefault(x => x.PipeStream != null)?.PipeStream != null)
                throw new InvalidOperationException("Only allow one PipeStream (stdin)");

            _inputs.Add(video);

            List<ImageMap> imageMaps = new List<ImageMap>();
            List<AudioMap> audioMaps = new List<AudioMap>();
            List<SubtitleMap> subtitleMaps = new List<SubtitleMap>();
            foreach (var inputStream in video.ImageStreams)
            {
                imageMaps.Add(new ImageMap(this, FilterGraph, inputStream));
            }
            foreach (var inputStream in video.AudioStreams)
            {
                audioMaps.Add(new AudioMap(this, FilterGraph, inputStream));
            }
            foreach (var inputStream in video.SubtitleStreams)
            {
                subtitleMaps.Add(new SubtitleMap(this, FilterGraph, inputStream));
            }
            return new VideoMap(imageMaps, audioMaps, subtitleMaps);
        }

        /// <summary>
        /// Add an input with subtitles only, such as a .srt file. The maps can only go to an output, not to a filter.
        /// </summary>
        /// <param name="subtitle"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public IEnumerable<SubtitleMap> AddSubtitlesInput(SubtitleInput subtitle)
        {
            if (subtitle == null) throw new ArgumentNullException(nameof(subtitle));
            if (_inputs.Contains(subtitle)) throw new InvalidOperationException("Subtitle was add to input before");
            if (subtitle.PipeStream != null && _inputs.Any(x => x.PipeStream != null))
                throw new InvalidOperationException("Only allow one PipeStream (stdin)");
            _inputs.Add(subtitle);

            List<SubtitleMap> results = new List<SubtitleMap>();
            foreach (var inputStream in subtitle.SubtitleStreams)
            {
                results.Add(new SubtitleMap(this, FilterGraph, inputStream));
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="output"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public void AddOutput(BaseOutput output)
        {
            if (output == null) throw new ArgumentNullException(nameof(output));
            if (_outputs.Contains(output)) throw new InvalidOperationException("This output was add before");
            if (output.FilterGraph != this.FilterGraph) throw new InvalidOperationException("This output are not same FilterGraph");

            if (output.PipeStream != null && _outputs.FirstOrDefault(x => x.PipeStream != null)?.PipeStream != null)
                throw new InvalidOperationException("Only allow one PipeStream (stdout)");

            _outputs.Add(output);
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
        /// The global options, with <c>-filter_hw_device</c> last.
        /// </summary>
        /// <returns></returns>
        public override IEnumerable<string> GetOptionArgs()
        {
            // ffmpeg looks the device of -filter_hw_device up while it parses, so it must follow every -init_hw_device
            return Options.Concat(RepeatedOptions)
                .OrderBy(x => x.Key == "-filter_hw_device")
                .SelectMany(x => new[] { x.Key, x.Value });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerable<string> GetInputsArgs()
        {
            if (!_inputs.Any()) throw new InvalidOperationException($"Input is empty");
            return _inputs.SelectMany(x => x.GetAllArgs());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerable<string> GetOutputsArgs()
        {
            if (!_outputs.Any()) throw new InvalidOperationException($"Output is empty");
            return _outputs.SelectMany(x => x.GetAllArgs());
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="useChain"></param>
        /// <returns></returns>
        public IEnumerable<string> GetFullCommandline(bool useChain = true)
        {
            string filter = FilterGraph.GetFiltersArgs(false, useChain);
            string[] filter_complex;
            if (!string.IsNullOrWhiteSpace(filter))
            {
                filter_complex = new string[]
                {
                    "-filter_complex",
                    filter,
                };
            }
            else
            {
                filter_complex = new string[0];
            }
            List<string> args =
            [
                .. GetGlobalArgs(),
                .. GetInputsArgs(),
                .. filter_complex,
                .. GetOutputsArgs(),
            ];
            return args;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="script_name_or_path"></param>
        /// <returns></returns>
        public IEnumerable<string> GetFullCommandlineWithFilterScript(string script_name_or_path)
        {
            if (string.IsNullOrWhiteSpace(script_name_or_path)) throw new ArgumentNullException(nameof(script_name_or_path));
            List<string> args =
            [
                .. GetGlobalArgs(),
                .. GetInputsArgs(),
                "-/filter_complex",// ffmpeg >= 7.0; -filter_complex_script was removed in 9.0
                script_name_or_path,
                .. GetOutputsArgs()
            ];
            return args;
        }

        public override IEnumerable<string> GetAllArgs() => GetFullCommandline(true);
    }
}
