namespace FFmpegArgs.Outputs
{
    /// <summary>
    /// 
    /// </summary>
    public class AudioPipeOutput : AudioOutput
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="streamOutput"></param>
        /// <param name="format"></param>
        /// <param name="audioMap"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public AudioPipeOutput(Stream streamOutput, MuxingFileFormat format, AudioMap audioMap) : this(streamOutput, format.GetEnumAttribute<NameAttribute>().Name, audioMap)
        {

        }

        /// <summary>
        /// Write to a pipe with the name of the format
        /// </summary>
        /// <param name="streamOutput">Receives the output of ffmpeg</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="audioMap">Audio stream to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public AudioPipeOutput(Stream streamOutput, string format, AudioMap audioMap) : base(audioMap)
        {
            PipeStream = streamOutput ?? throw new ArgumentNullException(nameof(streamOutput));
            if (!streamOutput.CanWrite) throw new InvalidOperationException("input stream.CanWrite is required");
            this.Format(format);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="streamOutput"></param>
        /// <param name="format"></param>
        /// <param name="audioMaps"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public AudioPipeOutput(Stream streamOutput, MuxingFileFormat format, params AudioMap[] audioMaps) : this(streamOutput, format.GetEnumAttribute<NameAttribute>().Name, audioMaps)
        {

        }

        /// <summary>
        /// Write to a pipe with the name of the format
        /// </summary>
        /// <param name="streamOutput">Receives the output of ffmpeg</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="audioMaps">Audio streams to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public AudioPipeOutput(Stream streamOutput, string format, params AudioMap[] audioMaps) : base(audioMaps)
        {
            PipeStream = streamOutput ?? throw new ArgumentNullException(nameof(streamOutput));
            if (!streamOutput.CanWrite) throw new InvalidOperationException("input stream.CanWrite is required");
            this.Format(format);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="streamOutput"></param>
        /// <param name="format"></param>
        /// <param name="audioMaps"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public AudioPipeOutput(Stream streamOutput, MuxingFileFormat format, IEnumerable<AudioMap> audioMaps) : this(streamOutput, format.GetEnumAttribute<NameAttribute>().Name, audioMaps)
        {

        }

        /// <summary>
        /// Write to a pipe with the name of the format
        /// </summary>
        /// <param name="streamOutput">Receives the output of ffmpeg</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="audioMaps">Audio streams to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public AudioPipeOutput(Stream streamOutput, string format, IEnumerable<AudioMap> audioMaps) : base(audioMaps.ToArray())
        {
            PipeStream = streamOutput ?? throw new ArgumentNullException(nameof(streamOutput));
            if (!streamOutput.CanWrite) throw new InvalidOperationException("input stream.CanWrite is required");
            this.Format(format);
        }

        /// <summary>
        /// 
        /// </summary>
        public override Stream PipeStream { get; }

        public override IEnumerable<string> GetAllArgs()
        {
            List<string> args =
            [
                .. GetFlagArgs(),
                .. GetOptionArgs(),
                .. GetAVStreamArgs(),
                $"pipe:{StdOut}"
            ];
            return args;
        }
    }
}
