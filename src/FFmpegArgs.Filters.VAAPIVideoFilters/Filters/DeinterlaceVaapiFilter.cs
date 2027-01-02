/*
deinterlace_vaapi AVOptions:
   mode              <int>        ..FV....... Deinterlacing mode (from 0 to 4) (default default)
     default         0            ..FV....... Use the highest-numbered (and therefore possibly most advanced) deinterlacing algorithm
     bob             1            ..FV....... Use the bob deinterlacing algorithm
     weave           2            ..FV....... Use the weave deinterlacing algorithm
     motion_adaptive 3            ..FV....... Use the motion adaptive deinterlacing algorithm
     motion_compensated 4            ..FV....... Use the motion compensated deinterlacing algorithm
   rate              <int>        ..FV....... Generate output at frame rate or field rate (from 1 to 2) (default frame)
     frame           1            ..FV....... Output at frame rate (one frame of output for each field-pair)
     field           2            ..FV....... Output at field rate (one frame of output for each field)
   auto              <int>        ..FV....... Only deinterlace fields, passing frames through unchanged (from 0 to 1) (default 0)
*/
namespace FFmpegArgs.Filters.VAAPIVideoFilters
{
    /// <summary>
    /// ... deinterlace_vaapi V->V       Deinterlacing of VAAPI surfaces<br></br>
    /// https://ffmpeg.org/ffmpeg-filters.html#deinterlace_005fvaapi
    /// </summary>
    public class DeinterlaceVaapiFilter : ImageToImageFilter
    {
        internal DeinterlaceVaapiFilter(ImageMap imageMap) : base("deinterlace_vaapi", imageMap)
        {
            AddMapOut();
        }
        /// <summary>
        /// Deinterlacing algorithm. (default default)
        /// </summary>
        public DeinterlaceVaapiFilter Mode(DeinterlaceVaapiMode mode)
            => this.SetOption("mode", mode.ToString());
        /// <summary>
        /// Output one frame for each field pair or for each field. (default frame)
        /// </summary>
        public DeinterlaceVaapiFilter Rate(DeinterlaceVaapiRate rate)
            => this.SetOption("rate", rate.ToString());
        /// <summary>
        /// Only deinterlace fields, passing frames through unchanged.
        /// </summary>
        public DeinterlaceVaapiFilter Auto(bool auto)
            => this.SetOption("auto", auto.ToFFmpegFlag());
    }
    /// <summary>
    /// 
    /// </summary>
    public static class DeinterlaceVaapiFilterExtensions
    {
        /// <summary>
        /// Deinterlace VAAPI surfaces.
        /// </summary>
        public static DeinterlaceVaapiFilter DeinterlaceVaapiFilter(this ImageMap imageMap)
            => new DeinterlaceVaapiFilter(imageMap);
    }

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public enum DeinterlaceVaapiMode
    {
        @default = 0,
        bob = 1,
        weave = 2,
        motion_adaptive = 3,
        motion_compensated = 4,
    }
    public enum DeinterlaceVaapiRate
    {
        frame = 1,
        field = 2,
    }
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
}
