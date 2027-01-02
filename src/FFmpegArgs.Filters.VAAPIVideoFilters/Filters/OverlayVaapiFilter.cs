/*
overlay_vaapi AVOptions:
   x                 <string>     ..FV....... Overlay x position (default "0")
   y                 <string>     ..FV....... Overlay y position (default "0")
   w                 <string>     ..FV....... Overlay width (default "overlay_iw")
   h                 <string>     ..FV....... Overlay height (default "overlay_ih*w/overlay_iw")
   alpha             <float>      ..FV....... Overlay global alpha (from 0 to 1) (default 1)
   eof_action        <int>        ..FV....... Action to take when encountering EOF from secondary input  (from 0 to 2) (default repeat)
     repeat          0            ..FV....... Repeat the previous frame.
     endall          1            ..FV....... End both streams.
     pass            2            ..FV....... Pass through the main input.
   shortest          <boolean>    ..FV....... force termination when the shortest input terminates (default false)
   repeatlast        <boolean>    ..FV....... repeat overlay of the last overlay frame (default true)

framesync AVOptions:
   ts_sync_mode      <int>        ..FV....... How strictly to sync streams based on secondary input timestamps (from 0 to 1) (default default)
     default         0            ..FV....... Frame from secondary input with the nearest lower or equal timestamp to the primary input frame
     nearest         1            ..FV....... Frame from secondary input with the absolute nearest timestamp to the primary input frame
*/
namespace FFmpegArgs.Filters.VAAPIVideoFilters
{
    /// <summary>
    /// ... overlay_vaapi     VV->V      Overlay one video on top of another<br></br>
    /// https://ffmpeg.org/ffmpeg-filters.html#overlay_005fvaapi
    /// </summary>
    public class OverlayVaapiFilter : ImageToImageFilter, IFramesync
    {
        static readonly IEnumerable<string> _variables = new string[]
        {
            "main_w", "W", "main_h", "H", "overlay_iw", "overlay_ih",
            "overlay_x", "x", "overlay_y", "y", "overlay_w", "w", "overlay_h", "h"
        };
        readonly FFmpegExpression expression = new FFmpegExpression(_variables);
        internal OverlayVaapiFilter(ImageMap main, ImageMap overlay) : base("overlay_vaapi", main, overlay)
        {
            AddMapOut();
        }
        /// <summary>
        /// Overlay x position expression. (default 0)
        /// </summary>
        public OverlayVaapiFilter X(ExpressionValue x)
            => this.SetOption("x", expression.Check(x));
        /// <summary>
        /// Overlay y position expression. (default 0)
        /// </summary>
        public OverlayVaapiFilter Y(ExpressionValue y)
            => this.SetOption("y", expression.Check(y));
        /// <summary>
        /// Overlay width expression. (default overlay_iw)
        /// </summary>
        public OverlayVaapiFilter W(ExpressionValue w)
            => this.SetOption("w", expression.Check(w));
        /// <summary>
        /// Overlay height expression. (default overlay_ih*w/overlay_iw)
        /// </summary>
        public OverlayVaapiFilter H(ExpressionValue h)
            => this.SetOption("h", expression.Check(h));
        /// <summary>
        /// Overlay global alpha. (from 0 to 1) (default 1)
        /// </summary>
        public OverlayVaapiFilter Alpha(float alpha)
            => this.SetOptionRange("alpha", alpha, 0, 1);
        /// <summary>
        /// How strictly to sync with the timestamps of the overlay input.
        /// </summary>
        public OverlayVaapiFilter TsSyncMode(OverlayVaapiTsSyncMode mode)
            => this.SetOption("ts_sync_mode", mode.ToString());
    }
    /// <summary>
    /// 
    /// </summary>
    public static class OverlayVaapiFilterExtensions
    {
        /// <summary>
        /// Overlay the second video on top of the first one, which is the main video.
        /// </summary>
        public static OverlayVaapiFilter OverlayVaapiFilter(this ImageMap main, ImageMap overlay)
            => new OverlayVaapiFilter(main, overlay);
        /// <summary>
        /// Overlay this video on top of the main one.
        /// </summary>
        public static OverlayVaapiFilter OverlayVaapiFilterOn(this ImageMap overlay, ImageMap main)
            => new OverlayVaapiFilter(main, overlay);
    }

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public enum OverlayVaapiTsSyncMode
    {
        @default = 0,
        nearest = 1,
    }
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
}
