namespace FFmpegArgs.Outputs
{
    /// <summary>
    /// Image/Video non audio
    /// </summary>
    public class ImagePipeOutput : ImageOutput
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="streamOutput"></param>
        /// <param name="format"></param>
        /// <param name="imageMap"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public ImagePipeOutput(Stream streamOutput, MuxingFileFormat format, ImageMap imageMap) : this(streamOutput, format.GetEnumAttribute<NameAttribute>().Name, imageMap)
        {

        }

        /// <summary>
        /// Write to a pipe with the name of the format
        /// </summary>
        /// <param name="streamOutput">Receives the output of ffmpeg</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="imageMap">Video stream to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public ImagePipeOutput(Stream streamOutput, string format, ImageMap imageMap) : base(imageMap)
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
        /// <param name="imageMaps"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public ImagePipeOutput(Stream streamOutput, MuxingFileFormat format, params ImageMap[] imageMaps) : this(streamOutput, format.GetEnumAttribute<NameAttribute>().Name, imageMaps)
        {

        }

        /// <summary>
        /// Write to a pipe with the name of the format
        /// </summary>
        /// <param name="streamOutput">Receives the output of ffmpeg</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="imageMaps">Video streams to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public ImagePipeOutput(Stream streamOutput, string format, params ImageMap[] imageMaps) : base(imageMaps)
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
        /// <param name="imageMaps"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public ImagePipeOutput(Stream streamOutput, MuxingFileFormat format, IEnumerable<ImageMap> imageMaps) : this(streamOutput, format.GetEnumAttribute<NameAttribute>().Name, imageMaps)
        {

        }

        /// <summary>
        /// Write to a pipe with the name of the format
        /// </summary>
        /// <param name="streamOutput">Receives the output of ffmpeg</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="imageMaps">Video streams to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public ImagePipeOutput(Stream streamOutput, string format, IEnumerable<ImageMap> imageMaps) : base(imageMaps.ToArray())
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
