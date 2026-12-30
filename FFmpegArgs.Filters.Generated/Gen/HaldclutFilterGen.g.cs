namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// TS haldclut          VV-&gt;V      Adjust colors using a Hald CLUT.
    /// </summary>
    public class HaldclutFilterGen : ImageToImageFilter, ITimelineSupport, ISliceThreading
    {
        internal HaldclutFilterGen(params ImageMap[] inputs) : base("haldclut", inputs)
        {
            AddMapOut();
        }

        /// <summary>
        ///  when to process CLUT (from 0 to 1) (default all)
        /// </summary>
        public HaldclutFilterGen clut(HaldclutFilterGenClut clut) => this.SetOption("clut", clut.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  when to process CLUT (from 0 to 1) (default all)
        /// </summary>
        public HaldclutFilterGen clut(int clut) => this.SetOptionRange("clut", clut, 0, 1);
        /// <summary>
        ///  select interpolation mode (from 0 to 4) (default tetrahedral)
        /// </summary>
        public HaldclutFilterGen interp(HaldclutFilterGenInterp interp) => this.SetOption("interp", interp.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  select interpolation mode (from 0 to 4) (default tetrahedral)
        /// </summary>
        public HaldclutFilterGen interp(int interp) => this.SetOptionRange("interp", interp, 0, 4);
        /// <summary>
        ///  Action to take when encountering EOF from secondary input  (from 0 to 2) (default repeat)
        /// </summary>
        public HaldclutFilterGen eof_action(HaldclutFilterGenEof_action eof_action) => this.SetOption("eof_action", eof_action.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  Action to take when encountering EOF from secondary input  (from 0 to 2) (default repeat)
        /// </summary>
        public HaldclutFilterGen eof_action(int eof_action) => this.SetOptionRange("eof_action", eof_action, 0, 2);
        /// <summary>
        ///  force termination when the shortest input terminates (default false)
        /// </summary>
        public HaldclutFilterGen shortest(bool shortest) => this.SetOption("shortest", shortest.ToFFmpegFlag());
        /// <summary>
        ///  extend last frame of secondary streams beyond EOF (default true)
        /// </summary>
        public HaldclutFilterGen repeatlast(bool repeatlast) => this.SetOption("repeatlast", repeatlast.ToFFmpegFlag());
        /// <summary>
        ///  How strictly to sync streams based on secondary input timestamps (from 0 to 1) (default default)
        /// </summary>
        public HaldclutFilterGen ts_sync_mode(HaldclutFilterGenTs_sync_mode ts_sync_mode) => this.SetOption("ts_sync_mode", ts_sync_mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  How strictly to sync streams based on secondary input timestamps (from 0 to 1) (default default)
        /// </summary>
        public HaldclutFilterGen ts_sync_mode(int ts_sync_mode) => this.SetOptionRange("ts_sync_mode", ts_sync_mode, 0, 1);
    }

    /// <summary>
    ///  when to process CLUT (from 0 to 1) (default all)
    /// </summary>
    public enum HaldclutFilterGenClut
    {
        /// <summary>
        /// first           0            ..FV.....T. process only first CLUT, ignore rest
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("first")]
        first = 0,
        /// <summary>
        /// all             1            ..FV.....T. process all CLUTs
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("all")]
        all = 1
    }

    /// <summary>
    ///  select interpolation mode (from 0 to 4) (default tetrahedral)
    /// </summary>
    public enum HaldclutFilterGenInterp
    {
        /// <summary>
        /// nearest         0            ..FV.....T. use values from the nearest defined points
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("nearest")]
        nearest = 0,
        /// <summary>
        /// trilinear       1            ..FV.....T. interpolate values using the 8 points defining a cube
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("trilinear")]
        trilinear = 1,
        /// <summary>
        /// tetrahedral     2            ..FV.....T. interpolate values using a tetrahedron
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("tetrahedral")]
        tetrahedral = 2,
        /// <summary>
        /// pyramid         3            ..FV.....T. interpolate values using a pyramid
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("pyramid")]
        pyramid = 3,
        /// <summary>
        /// prism           4            ..FV.....T. interpolate values using a prism
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("prism")]
        prism = 4
    }

    /// <summary>
    ///  Action to take when encountering EOF from secondary input  (from 0 to 2) (default repeat)
    /// </summary>
    public enum HaldclutFilterGenEof_action
    {
        /// <summary>
        /// repeat          0            ..FV....... Repeat the previous frame.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("repeat")]
        repeat = 0,
        /// <summary>
        /// endall          1            ..FV....... End both streams.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("endall")]
        endall = 1,
        /// <summary>
        /// pass            2            ..FV....... Pass through the main input.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("pass")]
        pass = 2
    }

    /// <summary>
    ///  How strictly to sync streams based on secondary input timestamps (from 0 to 1) (default default)
    /// </summary>
    public enum HaldclutFilterGenTs_sync_mode
    {
        /// <summary>
        /// default         0            ..FV....... Frame from secondary input with the nearest lower or equal timestamp to the primary input frame
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("default")]
        _default = 0,
        /// <summary>
        /// nearest         1            ..FV....... Frame from secondary input with the absolute nearest timestamp to the primary input frame
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("nearest")]
        nearest = 1
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Adjust colors using a Hald CLUT.
        /// </summary>
        public static HaldclutFilterGen HaldclutFilterGen(this ImageMap input0, ImageMap input1) => new HaldclutFilterGen(input0, input1);
    }
}