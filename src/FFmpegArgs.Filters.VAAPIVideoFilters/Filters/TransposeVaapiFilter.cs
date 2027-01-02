/*
transpose_vaapi AVOptions:
   dir               <int>        ..FV....... set transpose direction (from 0 to 6) (default cclock_flip)
     cclock_flip     0            ..FV....... rotate counter-clockwise with vertical flip
     clock           1            ..FV....... rotate clockwise
     cclock          2            ..FV....... rotate counter-clockwise
     clock_flip      3            ..FV....... rotate clockwise with vertical flip
     reversal        4            ..FV....... rotate by half-turn
     hflip           5            ..FV....... flip horizontally
     vflip           6            ..FV....... flip vertically
   passthrough       <int>        ..FV....... do not apply transposition if the input matches the specified geometry (from 0 to INT_MAX) (default none)
     none            0            ..FV....... always apply transposition
     portrait        2            ..FV....... preserve portrait geometry
     landscape       1            ..FV....... preserve landscape geometry
*/
namespace FFmpegArgs.Filters.VAAPIVideoFilters
{
    /// <summary>
    /// ... transpose_vaapi   V->V       VAAPI VPP for transpose<br></br>
    /// https://ffmpeg.org/ffmpeg-filters.html#transpose_005fvaapi
    /// </summary>
    public class TransposeVaapiFilter : ImageToImageFilter
    {
        internal TransposeVaapiFilter(ImageMap imageMap) : base("transpose_vaapi", imageMap)
        {
            AddMapOut();
        }
        /// <summary>
        /// Transpose direction. (default cclock_flip)
        /// </summary>
        public TransposeVaapiFilter Dir(TransposeVaapiDir dir)
            => this.SetOption("dir", dir.ToString());
        /// <summary>
        /// Do not transpose if the input already has this geometry. (default none)
        /// </summary>
        public TransposeVaapiFilter Passthrough(TransposeVaapiPassthrough passthrough)
            => this.SetOption("passthrough", passthrough.ToString());
    }
    /// <summary>
    /// 
    /// </summary>
    public static class TransposeVaapiFilterExtensions
    {
        /// <summary>
        /// Transpose rows with columns with VAAPI.
        /// </summary>
        public static TransposeVaapiFilter TransposeVaapiFilter(this ImageMap imageMap)
            => new TransposeVaapiFilter(imageMap);
    }

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public enum TransposeVaapiDir
    {
        cclock_flip = 0,
        clock = 1,
        cclock = 2,
        clock_flip = 3,
        reversal = 4,
        hflip = 5,
        vflip = 6,
    }
    public enum TransposeVaapiPassthrough
    {
        none = 0,
        landscape = 1,
        portrait = 2,
    }
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
}
