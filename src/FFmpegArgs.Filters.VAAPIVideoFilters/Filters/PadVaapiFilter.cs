/*
pad_vaapi AVOptions:
   width             <string>     ..FV....... set the pad area width (default "iw")
   w                 <string>     ..FV....... set the pad area width (default "iw")
   height            <string>     ..FV....... set the pad area height (default "ih")
   h                 <string>     ..FV....... set the pad area height (default "ih")
   x                 <string>     ..FV....... set the x offset for the input image position (default "0")
   y                 <string>     ..FV....... set the y offset for the input image position (default "0")
   color             <color>      ..FV....... set the color of the padded area border (default "black")
   aspect            <rational>   ..FV....... pad to fit an aspect instead of a resolution (from 0 to 32767) (default 0/1)
*/
namespace FFmpegArgs.Filters.VAAPIVideoFilters
{
    /// <summary>
    /// ... pad_vaapi         V->V       Pad the input video.<br></br>
    /// https://ffmpeg.org/ffmpeg-filters.html#pad_005fvaapi
    /// </summary>
    public class PadVaapiFilter : ImageToImageFilter
    {
        static readonly IEnumerable<string> _variables = new string[]
        {
            "in_w", "iw", "in_h", "ih", "out_w", "ow", "out_h", "oh",
            "x", "y", "a", "sar", "dar"
        };
        readonly FFmpegExpression expression = new FFmpegExpression(_variables);
        internal PadVaapiFilter(ImageMap imageMap) : base("pad_vaapi", imageMap)
        {
            AddMapOut();
        }
        /// <summary>
        /// Width expression of the padded output, 0 means the input width. (default iw)
        /// </summary>
        public PadVaapiFilter W(ExpressionValue w)
            => this.SetOption("w", expression.Check(w));
        /// <summary>
        /// Height expression of the padded output, 0 means the input height. (default ih)
        /// </summary>
        public PadVaapiFilter H(ExpressionValue h)
            => this.SetOption("h", expression.Check(h));
        /// <summary>
        /// Horizontal offset expression of the input in the padded area. (default 0)
        /// </summary>
        public PadVaapiFilter X(ExpressionValue x)
            => this.SetOption("x", expression.Check(x));
        /// <summary>
        /// Vertical offset expression of the input in the padded area. (default 0)
        /// </summary>
        public PadVaapiFilter Y(ExpressionValue y)
            => this.SetOption("y", expression.Check(y));
        /// <summary>
        /// Color of the padded area. (default black)
        /// </summary>
        public PadVaapiFilter Color(Color color)
            => this.SetOption("color", color.ToHexStringRGBA());
        /// <summary>
        /// Pad to an aspect instead of a resolution. (from 0 to 32767)
        /// </summary>
        public PadVaapiFilter Aspect(Rational aspect)
            => this.SetOption("aspect", aspect.Check(0, 32767));
    }
    /// <summary>
    /// 
    /// </summary>
    public static class PadVaapiFilterExtensions
    {
        /// <summary>
        /// Pad the input video with VAAPI.
        /// </summary>
        public static PadVaapiFilter PadVaapiFilter(this ImageMap imageMap)
            => new PadVaapiFilter(imageMap);
    }
}
