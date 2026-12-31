namespace FFmpegArgs.Outputs
{
    /// <summary>
    /// 
    /// </summary>
    public class VideoUrlOutput : VideoOutput
    {
        readonly Uri _url;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="url"></param>
        /// <param name="format"></param>
        /// <param name="imageMap"></param>
        /// <param name="audioMap"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public VideoUrlOutput(Uri url, MuxingFileFormat format, ImageMap imageMap, AudioMap audioMap)
            : this(url, format.GetEnumAttribute<NameAttribute>().Name, imageMap, audioMap)
        {

        }

        /// <summary>
        /// Write to a url with the name of the format
        /// </summary>
        /// <param name="url">Where ffmpeg writes to</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="imageMap">Video stream to write</param>
        /// <param name="audioMap">Audio stream to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        public VideoUrlOutput(Uri url, string format, ImageMap imageMap, AudioMap audioMap)
            : base(new List<ImageMap>() { imageMap }, new List<AudioMap>() { audioMap })
        {
            this._url = url ?? throw new ArgumentNullException(nameof(url));
            this.Format(format);
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="url"></param>
        /// <param name="format"></param>
        /// <param name="imageMaps"></param>
        /// <param name="audioMaps"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public VideoUrlOutput(Uri url, MuxingFileFormat format, IEnumerable<ImageMap> imageMaps, IEnumerable<AudioMap> audioMaps)
            : this(url, format.GetEnumAttribute<NameAttribute>().Name, imageMaps, audioMaps)
        {

        }

        /// <summary>
        /// Write to a url with the name of the format
        /// </summary>
        /// <param name="url">Where ffmpeg writes to</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="imageMaps">Video streams to write</param>
        /// <param name="audioMaps">Audio streams to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        public VideoUrlOutput(Uri url, string format, IEnumerable<ImageMap> imageMaps, IEnumerable<AudioMap> audioMaps)
            : base(imageMaps, audioMaps)
        {
            this._url = url ?? throw new ArgumentNullException(nameof(url));
            this.Format(format);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="url"></param>
        /// <param name="format"></param>
        /// <param name="imageMaps"></param>
        /// <param name="audioMaps"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public VideoUrlOutput(Uri url, MuxingFileFormat format, ImageMap[] imageMaps, AudioMap[] audioMaps)
            : this(url, format.GetEnumAttribute<NameAttribute>().Name, imageMaps, audioMaps)
        {

        }

        /// <summary>
        /// Write to a url with the name of the format
        /// </summary>
        /// <param name="url">Where ffmpeg writes to</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="imageMaps">Video streams to write</param>
        /// <param name="audioMaps">Audio streams to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        public VideoUrlOutput(Uri url, string format, ImageMap[] imageMaps, AudioMap[] audioMaps)
            : base(imageMaps, audioMaps)
        {
            this._url = url ?? throw new ArgumentNullException(nameof(url));
            this.Format(format);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="url"></param>
        /// <param name="format"></param>
        /// <param name="imageMap"></param>
        /// <param name="audioMap"></param>
        /// <param name="subtitleMaps"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public VideoUrlOutput(Uri url, MuxingFileFormat format, ImageMap imageMap, AudioMap audioMap, params SubtitleMap[] subtitleMaps)
            : this(url, format.GetEnumAttribute<NameAttribute>().Name, imageMap, audioMap, subtitleMaps)
        {

        }

        /// <summary>
        /// Write to a url with the name of the format
        /// </summary>
        /// <param name="url">Where ffmpeg writes to</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="imageMap">Video stream to write</param>
        /// <param name="audioMap">Audio stream to write</param>
        /// <param name="subtitleMaps">Subtitle streams to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        public VideoUrlOutput(Uri url, string format, ImageMap imageMap, AudioMap audioMap, params SubtitleMap[] subtitleMaps)
            : base(new List<ImageMap>() { imageMap }, new List<AudioMap>() { audioMap }, subtitleMaps)
        {
            this._url = url ?? throw new ArgumentNullException(nameof(url));
            this.Format(format);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="url"></param>
        /// <param name="format"></param>
        /// <param name="imageMap"></param>
        /// <param name="audioMap"></param>
        /// <param name="subtitleMaps"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public VideoUrlOutput(Uri url, MuxingFileFormat format, ImageMap imageMap, AudioMap audioMap, IEnumerable<SubtitleMap> subtitleMaps)
            : this(url, format.GetEnumAttribute<NameAttribute>().Name, imageMap, audioMap, subtitleMaps)
        {

        }

        /// <summary>
        /// Write to a url with the name of the format
        /// </summary>
        /// <param name="url">Where ffmpeg writes to</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="imageMap">Video stream to write</param>
        /// <param name="audioMap">Audio stream to write</param>
        /// <param name="subtitleMaps">Subtitle streams to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        public VideoUrlOutput(Uri url, string format, ImageMap imageMap, AudioMap audioMap, IEnumerable<SubtitleMap> subtitleMaps)
            : base(new List<ImageMap>() { imageMap }, new List<AudioMap>() { audioMap }, subtitleMaps)
        {
            this._url = url ?? throw new ArgumentNullException(nameof(url));
            this.Format(format);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="url"></param>
        /// <param name="format"></param>
        /// <param name="imageMaps"></param>
        /// <param name="audioMaps"></param>
        /// <param name="subtitleMaps"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public VideoUrlOutput(Uri url, MuxingFileFormat format, IEnumerable<ImageMap> imageMaps, IEnumerable<AudioMap> audioMaps, IEnumerable<SubtitleMap> subtitleMaps)
            : this(url, format.GetEnumAttribute<NameAttribute>().Name, imageMaps, audioMaps, subtitleMaps)
        {

        }

        /// <summary>
        /// Write to a url with the name of the format
        /// </summary>
        /// <param name="url">Where ffmpeg writes to</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="imageMaps">Video streams to write</param>
        /// <param name="audioMaps">Audio streams to write</param>
        /// <param name="subtitleMaps">Subtitle streams to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        public VideoUrlOutput(Uri url, string format, IEnumerable<ImageMap> imageMaps, IEnumerable<AudioMap> audioMaps, IEnumerable<SubtitleMap> subtitleMaps)
            : base(imageMaps, audioMaps, subtitleMaps)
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
