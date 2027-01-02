/*
drawbox_vaapi AVOptions:
   x                 <string>     ..FV....... set horizontal position of the left box edge (default "0")
   y                 <string>     ..FV....... set vertical position of the top box edge (default "0")
   width             <string>     ..FV....... set width of the box (default "0")
   w                 <string>     ..FV....... set width of the box (default "0")
   height            <string>     ..FV....... set height of the box (default "0")
   h                 <string>     ..FV....... set height of the box (default "0")
   color             <color>      ..FV....... set color of the box (default "black")
   c                 <color>      ..FV....... set color of the box (default "black")
   thickness         <string>     ..FV....... set the box thickness (default "3")
   t                 <string>     ..FV....... set the box thickness (default "3")
   replace           <boolean>    ..FV....... replace color (default false)
*/
namespace FFmpegArgs.Filters.VAAPIVideoFilters
{
    /// <summary>
    /// ... drawbox_vaapi     V->V       Draw a colored box on the input video.<br></br>
    /// https://ffmpeg.org/ffmpeg-filters.html#drawbox_005fvaapi
    /// </summary>
    public class DrawboxVaapiFilter : ImageToImageFilter
    {
        static readonly IEnumerable<string> _variables = new string[]
        {
            "in_h", "ih", "in_w", "iw", "x", "y", "h", "w", "t", "fill"
        };
        readonly FFmpegExpression expression = new FFmpegExpression(_variables);
        internal DrawboxVaapiFilter(ImageMap imageMap) : base("drawbox_vaapi", imageMap)
        {
            AddMapOut();
        }
        /// <summary>
        /// Horizontal position expression of the left box edge. (default 0)
        /// </summary>
        public DrawboxVaapiFilter X(ExpressionValue x)
            => this.SetOption("x", expression.Check(x));
        /// <summary>
        /// Vertical position expression of the top box edge. (default 0)
        /// </summary>
        public DrawboxVaapiFilter Y(ExpressionValue y)
            => this.SetOption("y", expression.Check(y));
        /// <summary>
        /// Width expression of the box, 0 means the input width. (default 0)
        /// </summary>
        public DrawboxVaapiFilter W(ExpressionValue w)
            => this.SetOption("w", expression.Check(w));
        /// <summary>
        /// Height expression of the box, 0 means the input height. (default 0)
        /// </summary>
        public DrawboxVaapiFilter H(ExpressionValue h)
            => this.SetOption("h", expression.Check(h));
        /// <summary>
        /// Color of the box. (default black)
        /// </summary>
        public DrawboxVaapiFilter Color(Color color)
            => this.SetOption("color", color.ToHexStringRGBA());
        /// <summary>
        /// Thickness expression of the box edge. (default 3)
        /// </summary>
        public DrawboxVaapiFilter Thickness(ExpressionValue thickness)
            => this.SetOption("t", expression.Check(thickness));
        /// <summary>
        /// Draw a filled box.
        /// </summary>
        public DrawboxVaapiFilter ThicknessFill()
            => this.SetOption("t", "fill");
        /// <summary>
        /// Overwrite the color and alpha of the video with the box instead of blending. (default false)
        /// </summary>
        public DrawboxVaapiFilter Replace(bool replace)
            => this.SetOption("replace", replace.ToFFmpegFlag());
    }
    /// <summary>
    /// 
    /// </summary>
    public static class DrawboxVaapiFilterExtensions
    {
        /// <summary>
        /// Draw a colored box on the input video with VAAPI.
        /// </summary>
        public static DrawboxVaapiFilter DrawboxVaapiFilter(this ImageMap imageMap)
            => new DrawboxVaapiFilter(imageMap);
    }
}
