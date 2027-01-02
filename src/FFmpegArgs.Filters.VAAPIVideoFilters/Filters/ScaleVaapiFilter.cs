/*
scale_vaapi AVOptions:
   w                 <string>     ..FV....... Output video width (default "iw")
   h                 <string>     ..FV....... Output video height (default "ih")
   format            <string>     ..FV....... Output video format (software format of hardware frames)
   mode              <int>        ..FV....... Scaling mode (from 0 to 768) (default hq)
     default         0            ..FV....... Use the default (depend on the driver) scaling algorithm
     fast            256          ..FV....... Use fast scaling algorithm
     hq              512          ..FV....... Use high quality scaling algorithm
     nl_anamorphic   768          ..FV....... Use nolinear anamorphic scaling algorithm
   out_color_matrix  <string>     ..FV....... Output colour matrix coefficient set
   out_range         <int>        ..FV....... Output colour range (from 0 to 2) (default 0)
     full            2            ..FV....... Full range
     limited         1            ..FV....... Limited range
     jpeg            2            ..FV....... Full range
     mpeg            1            ..FV....... Limited range
     tv              1            ..FV....... Limited range
     pc              2            ..FV....... Full range
   out_color_primaries <string>     ..FV....... Output colour primaries
   out_color_transfer <string>     ..FV....... Output colour transfer characteristics
   out_chroma_location <string>     ..FV....... Output chroma sample location
   force_original_aspect_ratio <int>        ..FV....... decrease or increase w/h if necessary to keep the original AR (from 0 to 2) (default disable)
     disable         0            ..FV.......
     decrease        1            ..FV.......
     increase        2            ..FV.......
   force_divisible_by <int>        ..FV....... enforce that the output resolution is divisible by a defined integer when force_original_aspect_ratio is used (from 1 to 256) (default 1)
   reset_sar         <boolean>    ..FV....... reset SAR to 1 and scale to square pixels if scaling proportionally (default false)
*/
namespace FFmpegArgs.Filters.VAAPIVideoFilters
{
    /// <summary>
    /// ... scale_vaapi       V->V       Scale to/from VAAPI surfaces.<br></br>
    /// https://ffmpeg.org/ffmpeg-filters.html#scale_005fvaapi
    /// </summary>
    public class ScaleVaapiFilter : ImageToImageFilter
    {
        static readonly IEnumerable<string> _variables = new string[]
        {
            "in_w", "iw", "in_h", "ih", "out_w", "ow", "out_h", "oh",
            "a", "sar", "dar", "hsub", "vsub", "ohsub", "ovsub"
        };
        readonly FFmpegExpression expression = new FFmpegExpression(_variables);
        internal ScaleVaapiFilter(ImageMap imageMap) : base("scale_vaapi", imageMap)
        {
            AddMapOut();
        }
        /// <summary>
        /// Output width expression. (default iw)
        /// </summary>
        public ScaleVaapiFilter W(ExpressionValue w)
            => this.SetOption("w", expression.Check(w));
        /// <summary>
        /// Output height expression. (default ih)
        /// </summary>
        public ScaleVaapiFilter H(ExpressionValue h)
            => this.SetOption("h", expression.Check(h));
        /// <summary>
        /// Software pixel format of the output hardware frames.
        /// </summary>
        public ScaleVaapiFilter Format(PixFmt format)
            => this.SetOption("format", format.ToFFmpegName());
        /// <summary>
        /// Scaling algorithm. (default hq)
        /// </summary>
        public ScaleVaapiFilter Mode(ScaleVaapiMode mode)
            => this.SetOption("mode", mode.ToString());
        /// <summary>
        /// Output colour matrix.
        /// </summary>
        public ScaleVaapiFilter OutColorMatrix(Colorspace matrix)
            => this.SetOption("out_color_matrix", matrix.ToVaapiName());
        /// <summary>
        /// Output colour range.
        /// </summary>
        public ScaleVaapiFilter OutRange(ScaleVaapiRange range)
            => this.SetOption("out_range", range.ToString());
        /// <summary>
        /// Output colour primaries.
        /// </summary>
        public ScaleVaapiFilter OutColorPrimaries(ColorPrimaries primaries)
            => this.SetOption("out_color_primaries", primaries.ToVaapiName());
        /// <summary>
        /// Output colour transfer characteristics.
        /// </summary>
        public ScaleVaapiFilter OutColorTransfer(ColorTrc transfer)
            => this.SetOption("out_color_transfer", transfer.ToVaapiName());
        /// <summary>
        /// Output chroma sample location.
        /// </summary>
        public ScaleVaapiFilter OutChromaLocation(ScaleVaapiChromaLocation location)
            => this.SetOption("out_chroma_location", location.ToString());
        /// <summary>
        /// Decrease or increase width/height if necessary to keep the original aspect ratio. (default disable)
        /// </summary>
        public ScaleVaapiFilter ForceOriginalAspectRatio(ScaleVaapiAspectRatio ratio)
            => this.SetOption("force_original_aspect_ratio", ratio.ToString());
        /// <summary>
        /// Keep the output size divisible by this when ForceOriginalAspectRatio is used. (from 1 to 256) (default 1)
        /// </summary>
        public ScaleVaapiFilter ForceDivisibleBy(int value)
            => this.SetOptionRange("force_divisible_by", value, 1, 256);
        /// <summary>
        /// Reset SAR to 1 and scale to square pixels if scaling proportionally.
        /// </summary>
        public ScaleVaapiFilter ResetSar(bool resetSar)
            => this.SetOption("reset_sar", resetSar.ToFFmpegFlag());
    }
    /// <summary>
    /// 
    /// </summary>
    public static class ScaleVaapiFilterExtensions
    {
        /// <summary>
        /// Scale to/from VAAPI surfaces.
        /// </summary>
        public static ScaleVaapiFilter ScaleVaapiFilter(this ImageMap imageMap)
            => new ScaleVaapiFilter(imageMap);
    }

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public enum ScaleVaapiMode
    {
        @default = 0,
        fast = 256,
        hq = 512,
        nl_anamorphic = 768,
    }
    public enum ScaleVaapiRange
    {
        limited = 1,
        full = 2,
    }
    public enum ScaleVaapiChromaLocation
    {
        unspecified,
        left,
        center,
        topleft,
        top,
        bottomleft,
        bottom,
    }
    public enum ScaleVaapiAspectRatio
    {
        disable,
        decrease,
        increase,
    }
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
}
