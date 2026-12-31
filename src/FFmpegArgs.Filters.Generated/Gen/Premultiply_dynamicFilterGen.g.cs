namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .S premultiply_dynamic V-&gt;V       Premultiply or unpremultiply an image in-place, as needed.
    /// </summary>
    public class Premultiply_dynamicFilterGen : ImageToImageFilter, ISliceThreading
    {
        internal Premultiply_dynamicFilterGen(ImageMap input) : base("premultiply_dynamic", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set planes (from 0 to 15) (default 15)
        /// </summary>
        public Premultiply_dynamicFilterGen planes(int planes) => this.SetOptionRange("planes", planes, 0, 15);
        /// <summary>
        ///  enable inplace mode (default false)
        /// </summary>
        public Premultiply_dynamicFilterGen inplace(bool inplace) => this.SetOption("inplace", inplace.ToFFmpegFlag());
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Premultiply or unpremultiply an image in-place, as needed.
        /// </summary>
        public static Premultiply_dynamicFilterGen Premultiply_dynamicFilterGen(this ImageMap input0) => new Premultiply_dynamicFilterGen(input0);
    }
}