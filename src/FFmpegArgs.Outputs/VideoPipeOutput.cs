namespace FFmpegArgs.Outputs
{
    /// <summary>
    /// 
    /// </summary>
    public class VideoPipeOutput : VideoOutput
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="streamOutput"></param>
        /// <param name="format"></param>
        /// <param name="imageMap"></param>
        /// <param name="audioMap"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public VideoPipeOutput(Stream streamOutput, MuxingFileFormat format, ImageMap imageMap, AudioMap audioMap)
            : this(streamOutput, format.GetEnumAttribute<NameAttribute>().Name, imageMap, audioMap)
        {

        }

        /// <summary>
        /// Write to a pipe with the name of the format
        /// </summary>
        /// <param name="streamOutput">Receives the output of ffmpeg</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="imageMap">Video stream to write</param>
        /// <param name="audioMap">Audio stream to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public VideoPipeOutput(Stream streamOutput, string format, ImageMap imageMap, AudioMap audioMap)
            : base(new List<ImageMap>() { imageMap }, new List<AudioMap>() { audioMap })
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
        /// <param name="audioMaps"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public VideoPipeOutput(Stream streamOutput, MuxingFileFormat format, IEnumerable<ImageMap> imageMaps, IEnumerable<AudioMap> audioMaps)
            : this(streamOutput, format.GetEnumAttribute<NameAttribute>().Name, imageMaps, audioMaps)
        {

        }

        /// <summary>
        /// Write to a pipe with the name of the format
        /// </summary>
        /// <param name="streamOutput">Receives the output of ffmpeg</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="imageMaps">Video streams to write</param>
        /// <param name="audioMaps">Audio streams to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public VideoPipeOutput(Stream streamOutput, string format, IEnumerable<ImageMap> imageMaps, IEnumerable<AudioMap> audioMaps)
            : base(imageMaps, audioMaps)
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
        /// <param name="audioMaps"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public VideoPipeOutput(Stream streamOutput, MuxingFileFormat format, ImageMap[] imageMaps, AudioMap[] audioMaps)
            : this(streamOutput, format.GetEnumAttribute<NameAttribute>().Name, imageMaps, audioMaps)
        {

        }

        /// <summary>
        /// Write to a pipe with the name of the format
        /// </summary>
        /// <param name="streamOutput">Receives the output of ffmpeg</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="imageMaps">Video streams to write</param>
        /// <param name="audioMaps">Audio streams to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public VideoPipeOutput(Stream streamOutput, string format, ImageMap[] imageMaps, AudioMap[] audioMaps)
            : base(imageMaps, audioMaps)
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
        /// <param name="imageMap"></param>
        /// <param name="audioMap"></param>
        /// <param name="subtitleMaps"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public VideoPipeOutput(Stream streamOutput, MuxingFileFormat format, ImageMap imageMap, AudioMap audioMap, params SubtitleMap[] subtitleMaps)
            : this(streamOutput, format.GetEnumAttribute<NameAttribute>().Name, imageMap, audioMap, subtitleMaps)
        {

        }

        /// <summary>
        /// Write to a pipe with the name of the format
        /// </summary>
        /// <param name="streamOutput">Receives the output of ffmpeg</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="imageMap">Video stream to write</param>
        /// <param name="audioMap">Audio stream to write</param>
        /// <param name="subtitleMaps">Subtitle streams to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public VideoPipeOutput(Stream streamOutput, string format, ImageMap imageMap, AudioMap audioMap, params SubtitleMap[] subtitleMaps)
            : base(new List<ImageMap>() { imageMap }, new List<AudioMap>() { audioMap }, subtitleMaps)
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
        /// <param name="imageMap"></param>
        /// <param name="audioMap"></param>
        /// <param name="subtitleMaps"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public VideoPipeOutput(Stream streamOutput, MuxingFileFormat format, ImageMap imageMap, AudioMap audioMap, IEnumerable<SubtitleMap> subtitleMaps)
            : this(streamOutput, format.GetEnumAttribute<NameAttribute>().Name, imageMap, audioMap, subtitleMaps)
        {

        }

        /// <summary>
        /// Write to a pipe with the name of the format
        /// </summary>
        /// <param name="streamOutput">Receives the output of ffmpeg</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="imageMap">Video stream to write</param>
        /// <param name="audioMap">Audio stream to write</param>
        /// <param name="subtitleMaps">Subtitle streams to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public VideoPipeOutput(Stream streamOutput, string format, ImageMap imageMap, AudioMap audioMap, IEnumerable<SubtitleMap> subtitleMaps)
            : base(new List<ImageMap>() { imageMap }, new List<AudioMap>() { audioMap }, subtitleMaps)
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
        /// <param name="audioMaps"></param>
        /// <param name="subtitleMaps"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public VideoPipeOutput(Stream streamOutput, MuxingFileFormat format, IEnumerable<ImageMap> imageMaps, IEnumerable<AudioMap> audioMaps, IEnumerable<SubtitleMap> subtitleMaps)
            : this(streamOutput, format.GetEnumAttribute<NameAttribute>().Name, imageMaps, audioMaps, subtitleMaps)
        {

        }

        /// <summary>
        /// Write to a pipe with the name of the format
        /// </summary>
        /// <param name="streamOutput">Receives the output of ffmpeg</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="imageMaps">Video streams to write</param>
        /// <param name="audioMaps">Audio streams to write</param>
        /// <param name="subtitleMaps">Subtitle streams to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public VideoPipeOutput(Stream streamOutput, string format, IEnumerable<ImageMap> imageMaps, IEnumerable<AudioMap> audioMaps, IEnumerable<SubtitleMap> subtitleMaps)
            : base(imageMaps, audioMaps, subtitleMaps)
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
