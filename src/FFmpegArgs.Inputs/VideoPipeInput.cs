namespace FFmpegArgs.Inputs
{
    /// <summary>
    /// 
    /// </summary>
    public class VideoPipeInput : VideoInput
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="format"></param>
        /// <param name="imageStreamCount"></param>
        /// <param name="audioStreamCount">Number of audio streams of the input to map, 0 when it has no audio</param>
        /// <param name="subtitleCount">Number of subtitle streams of the input to map, see <see cref="FFmpegArgs.Cores.Maps.VideoMap.SubtitleMaps"/></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public VideoPipeInput(
            Stream stream,
            DemuxingFileFormat format,
            int imageStreamCount = 1,
            int audioStreamCount = 1,
            int subtitleCount = 0) : base(imageStreamCount, audioStreamCount, subtitleCount)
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
