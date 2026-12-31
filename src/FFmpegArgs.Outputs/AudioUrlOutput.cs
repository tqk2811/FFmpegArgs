namespace FFmpegArgs.Outputs
{
    /// <summary>
    /// 
    /// </summary>
    public class AudioUrlOutput : AudioOutput
    {
        readonly Uri _url;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="url"></param>
        /// <param name="format"></param>
        /// <param name="audioMap"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public AudioUrlOutput(Uri url, MuxingFileFormat format, AudioMap audioMap) : this(url, format.GetEnumAttribute<NameAttribute>().Name, audioMap)
        {

        }

        /// <summary>
        /// Write to a url with the name of the format
        /// </summary>
        /// <param name="url">Where ffmpeg writes to</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="audioMap">Audio stream to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        public AudioUrlOutput(Uri url, string format, AudioMap audioMap) : base(audioMap)
        {
            this._url = url ?? throw new ArgumentNullException(nameof(url));
            this.Format(format);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="url"></param>
        /// <param name="format"></param>
        /// <param name="audioMaps"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public AudioUrlOutput(Uri url, MuxingFileFormat format, params AudioMap[] audioMaps) : this(url, format.GetEnumAttribute<NameAttribute>().Name, audioMaps)
        {

        }

        /// <summary>
        /// Write to a url with the name of the format
        /// </summary>
        /// <param name="url">Where ffmpeg writes to</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="audioMaps">Audio streams to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        public AudioUrlOutput(Uri url, string format, params AudioMap[] audioMaps) : base(audioMaps)
        {
            this._url = url ?? throw new ArgumentNullException(nameof(url));
            this.Format(format);
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="url"></param>
        /// <param name="format"></param>
        /// <param name="audioMaps"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public AudioUrlOutput(Uri url, MuxingFileFormat format, IEnumerable<AudioMap> audioMaps) : this(url, format.GetEnumAttribute<NameAttribute>().Name, audioMaps)
        {

        }

        /// <summary>
        /// Write to a url with the name of the format
        /// </summary>
        /// <param name="url">Where ffmpeg writes to</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="audioMaps">Audio streams to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        public AudioUrlOutput(Uri url, string format, IEnumerable<AudioMap> audioMaps) : base(audioMaps.ToArray())
        {
            this._url = url ?? throw new ArgumentNullException(nameof(url));
            this.Format(format);
        }

        public override IEnumerable<string> GetAllArgs()
        {
            List<string> args =
            [
                .. GetFlagArgs(),
                .. GetOptionArgs(),
                .. GetAVStreamArgs(),
                GetUrlArg(_url)
            ];
            return args;
        }
    }
}
