namespace FFmpegArgs.Outputs
{
    /// <summary>
    /// Image/Video non audio
    /// </summary>
    public class ImageUrlOutput : ImageOutput
    {
        readonly Uri _url;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="url"></param>
        /// <param name="format"></param>
        /// <param name="imageMap"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public ImageUrlOutput(Uri url, MuxingFileFormat format, ImageMap imageMap) : this(url, format.GetEnumAttribute<NameAttribute>().Name, imageMap)
        {

        }

        /// <summary>
        /// Write to a url with the name of the format
        /// </summary>
        /// <param name="url">Where ffmpeg writes to</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="imageMap">Video stream to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        public ImageUrlOutput(Uri url, string format, ImageMap imageMap) : base(imageMap)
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
        /// <exception cref="ArgumentNullException"></exception>
        public ImageUrlOutput(Uri url, MuxingFileFormat format, params ImageMap[] imageMaps) : this(url, format.GetEnumAttribute<NameAttribute>().Name, imageMaps)
        {

        }

        /// <summary>
        /// Write to a url with the name of the format
        /// </summary>
        /// <param name="url">Where ffmpeg writes to</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="imageMaps">Video streams to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        public ImageUrlOutput(Uri url, string format, params ImageMap[] imageMaps) : base(imageMaps)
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
        /// <exception cref="ArgumentNullException"></exception>
        public ImageUrlOutput(Uri url, MuxingFileFormat format, IEnumerable<ImageMap> imageMaps) : this(url, format.GetEnumAttribute<NameAttribute>().Name, imageMaps)
        {

        }

        /// <summary>
        /// Write to a url with the name of the format
        /// </summary>
        /// <param name="url">Where ffmpeg writes to</param>
        /// <param name="format">Name of the muxer as in <c>ffmpeg -muxers</c>, such as <c>mpegts</c>. Also takes a name which <see cref="MuxingFileFormat"/> does not have</param>
        /// <param name="imageMaps">Video streams to write</param>
        /// <exception cref="ArgumentNullException"></exception>
        public ImageUrlOutput(Uri url, string format, IEnumerable<ImageMap> imageMaps) : base(imageMaps.ToArray())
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
