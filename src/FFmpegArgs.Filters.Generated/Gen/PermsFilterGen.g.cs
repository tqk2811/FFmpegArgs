namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// T. perms             V-&gt;V       Set permissions for the output video frame.
    /// </summary>
    public class PermsFilterGen : ImageToImageFilter, ITimelineSupport
    {
        internal PermsFilterGen(ImageMap input) : base("perms", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  select permissions mode (from 0 to 4) (default none)
        /// </summary>
        public PermsFilterGen mode(PermsFilterGenMode mode) => this.SetOption("mode", mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  select permissions mode (from 0 to 4) (default none)
        /// </summary>
        public PermsFilterGen mode(int mode) => this.SetOptionRange("mode", mode, 0, 4);
        /// <summary>
        ///  set the seed for the random mode (from -1 to UINT32_MAX) (default -1)
        /// </summary>
        public PermsFilterGen seed(long seed) => this.SetOptionRange("seed", seed, -1, UINT32_MAX);
    }

    /// <summary>
    ///  select permissions mode (from 0 to 4) (default none)
    /// </summary>
    public enum PermsFilterGenMode
    {
        /// <summary>
        /// none            0            ..FVA....T. do nothing
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("none")]
        none = 0,
        /// <summary>
        /// ro              1            ..FVA....T. set all output frames read-only
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("ro")]
        ro = 1,
        /// <summary>
        /// rw              2            ..FVA....T. set all output frames writable
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("rw")]
        rw = 2,
        /// <summary>
        /// toggle          3            ..FVA....T. switch permissions
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("toggle")]
        toggle = 3,
        /// <summary>
        /// random          4            ..FVA....T. set permissions randomly
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("random")]
        random = 4
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Set permissions for the output video frame.
        /// </summary>
        public static PermsFilterGen PermsFilterGen(this ImageMap input0) => new PermsFilterGen(input0);
    }
}