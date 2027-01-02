/*
tonemap_vaapi AVOptions:
   format            <string>     ..FV....... Output pixel format set
   matrix            <string>     ..FV....... Output color matrix coefficient set
   m                 <string>     ..FV....... Output color matrix coefficient set
   primaries         <string>     ..FV....... Output color primaries set
   p                 <string>     ..FV....... Output color primaries set
   transfer          <string>     ..FV....... Output color transfer characteristics set
   t                 <string>     ..FV....... Output color transfer characteristics set
   display           <string>     ..FV....... set mastering display colour volume
   light             <string>     ..FV....... set content light level information
*/
namespace FFmpegArgs.Filters.VAAPIVideoFilters
{
    /// <summary>
    /// ... tonemap_vaapi     V->V       VAAPI VPP for tone-mapping<br></br>
    /// https://ffmpeg.org/ffmpeg-filters.html#tonemap_005fvaapi
    /// </summary>
    public class TonemapVaapiFilter : ImageToImageFilter
    {
        internal TonemapVaapiFilter(ImageMap imageMap) : base("tonemap_vaapi", imageMap)
        {
            AddMapOut();
        }
        /// <summary>
        /// Output pixel format. (default nv12, or p010 when Display is set)
        /// </summary>
        public TonemapVaapiFilter Format(PixFmt format)
            => this.SetOption("format", format.ToFFmpegName());
        /// <summary>
        /// Output colour matrix.
        /// </summary>
        public TonemapVaapiFilter Matrix(Colorspace matrix)
            => this.SetOption("matrix", matrix.ToVaapiName());
        /// <summary>
        /// Output colour primaries.
        /// </summary>
        public TonemapVaapiFilter Primaries(ColorPrimaries primaries)
            => this.SetOption("primaries", primaries.ToVaapiName());
        /// <summary>
        /// Output colour transfer characteristics.
        /// </summary>
        public TonemapVaapiFilter Transfer(ColorTrc transfer)
            => this.SetOption("transfer", transfer.ToVaapiName());
        /// <summary>
        /// Mastering display colour volume of an HDR output, as ffmpeg reads it:<br></br>
        /// <c>Gx Gy|Bx By|Rx Ry|WPx WPy|MinLuminance MaxLuminance</c>
        /// </summary>
        public TonemapVaapiFilter Display(string masteringDisplay)
            => this.SetOption("display", masteringDisplay);
        /// <summary>
        /// Content light level of an HDR output, ffmpeg reads it only together with <see cref="Display(string)"/>.
        /// </summary>
        /// <param name="maxContentLightLevel">MaxCLL (from 0 to 65535)</param>
        /// <param name="maxPictureAverageLightLevel">MaxFALL (from 0 to 65535)</param>
        public TonemapVaapiFilter Light(int maxContentLightLevel, int maxPictureAverageLightLevel)
        {
            Check(maxContentLightLevel, nameof(maxContentLightLevel));
            Check(maxPictureAverageLightLevel, nameof(maxPictureAverageLightLevel));
            return this.SetOption("light", FormattableString.Invariant($"{maxContentLightLevel} {maxPictureAverageLightLevel}"));

            static void Check(int value, string name)
            {
                if (value < 0 || value > ushort.MaxValue)
                    throw new InvalidRangeException($"Range Required: 0 <= {name} <= {ushort.MaxValue}");
            }
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public static class TonemapVaapiFilterExtensions
    {
        /// <summary>
        /// Perform HDR tone-mapping with VAAPI.
        /// </summary>
        public static TonemapVaapiFilter TonemapVaapiFilter(this ImageMap imageMap)
            => new TonemapVaapiFilter(imageMap);
    }
}
