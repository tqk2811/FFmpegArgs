namespace FFmpegArgs.Inputs
{
    public class AudioPipeInput : AudioInput
    {
        public AudioPipeInput(
            Stream stream,
            DemuxingFileFormat format,
            int audioStreamCount = 1
            )
            : this(stream, format.GetEnumAttribute<NameAttribute>().Name, audioStreamCount)
        {

        }

        /// <summary>
        /// Read a pipe with the name of the format
        /// </summary>
        /// <param name="stream">Read by ffmpeg</param>
        /// <param name="format">Name of the demuxer as in <c>ffmpeg -demuxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="DemuxingFileFormat"/> does not have</param>
        /// <param name="audioStreamCount">Number of audio streams of the input to map</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public AudioPipeInput(
            Stream stream,
            string format,
            int audioStreamCount = 1
            )
            : base(audioStreamCount)
        {
            this.PipeStream = stream ?? throw new ArgumentNullException(nameof(stream));
            if (!stream.CanRead) throw new InvalidOperationException("input stream.CanRead is required");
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
                "-i",
                $"pipe:{StdIn}"
            ];
            return args;
        }
    }
}
