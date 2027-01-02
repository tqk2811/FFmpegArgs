/*
xstack_vaapi AVOptions:
   inputs            <int>        ..FV....... Set number of inputs (from 2 to 65535) (default 2)
   shortest          <boolean>    ..FV....... Force termination when the shortest input terminates (default false)
   layout            <string>     ..FV....... Set custom layout
   grid              <image_size> ..FV....... set fixed size grid layout
   grid_tile_size    <image_size> ..FV....... set tile size in grid layout
   fill              <string>     ..FV....... Set the color for unused pixels (default "none")
*/
namespace FFmpegArgs.Filters.VAAPIVideoFilters
{
    /// <summary>
    /// ... xstack_vaapi      N->V       "VA-API" xstack<br></br>
    /// https://ffmpeg.org/ffmpeg-filters.html#xstack_005fvaapi
    /// </summary>
    /// <remarks>
    /// Use either <see cref="Layout(string)"/> or <see cref="Grid(Size)"/>, ffmpeg rejects both.
    /// Two inputs need neither, they are put side by side.
    /// </remarks>
    public class XstackVaapiFilter : ImageToImageFilter
    {
        internal XstackVaapiFilter(ImageMap[] imageMaps) : base("xstack_vaapi", imageMaps)
        {
            if (imageMaps.Length < 2)
                throw new ArgumentException("xstack_vaapi: The number of input images must be at least 2");
            AddMapOut();
            this.SetOption("inputs", imageMaps.Length);
        }
        /// <summary>
        /// Terminate when the shortest input terminates. (default false)
        /// </summary>
        public XstackVaapiFilter Shortest(bool shortest)
            => this.SetOption("shortest", shortest.ToFFmpegFlag());
        /// <summary>
        /// Custom layout: one <c>x_y</c> position for each input, separated by '|', ex: <c>0_0|w0_0</c>
        /// </summary>
        public XstackVaapiFilter Layout(string layout)
            => this.SetOption("layout", layout);
        /// <summary>
        /// Fixed grid, Width is the number of columns and Height the number of rows.
        /// Their product must be the number of inputs.<br></br>
        /// The grid is filled column by column, unlike <c>xstack</c>: in a 2x2 grid the second input is below the first one.
        /// Use <see cref="Layout(string)"/> for another order.
        /// </summary>
        public XstackVaapiFilter Grid(Size grid)
            => this.SetOption("grid", grid);
        /// <summary>
        /// Size of each tile of <see cref="Grid(Size)"/>, the size of the first input when not set.
        /// </summary>
        public XstackVaapiFilter GridTileSize(Size tileSize)
            => this.SetOption("grid_tile_size", tileSize);
        /// <summary>
        /// Color of the pixels which no input covers. (default none)
        /// </summary>
        public XstackVaapiFilter Fill(Color color)
            => this.SetOption("fill", color.ToHexStringRGBA());
    }
    /// <summary>
    /// 
    /// </summary>
    public static class XstackVaapiFilterExtensions
    {
        /// <summary>
        /// Stack input videos into a custom layout with VAAPI.
        /// </summary>
        public static XstackVaapiFilter XstackVaapiFilter(this ImageMap imageMap, params ImageMap[] imageMaps)
            => new XstackVaapiFilter(new ImageMap[] { imageMap }.Concat(imageMaps).ToArray());
        /// <summary>
        /// Stack input videos into a custom layout with VAAPI.
        /// </summary>
        public static XstackVaapiFilter XstackVaapiFilter(this ImageMap[] imageMaps)
            => new XstackVaapiFilter(imageMaps);
        /// <summary>
        /// Stack input videos into a custom layout with VAAPI.
        /// </summary>
        public static XstackVaapiFilter XstackVaapiFilter(this IEnumerable<ImageMap> imageMaps)
            => new XstackVaapiFilter(imageMaps.ToArray());
    }
}
