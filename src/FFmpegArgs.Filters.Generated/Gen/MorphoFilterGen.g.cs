namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// TS morpho            VV-&gt;V      Apply Morphological filter.
    /// </summary>
    public class MorphoFilterGen : ImageToImageFilter, ITimelineSupport, ISliceThreading
    {
        internal MorphoFilterGen(params ImageMap[] inputs) : base("morpho", inputs)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set morphological transform (from 0 to 6) (default erode)
        /// </summary>
        public MorphoFilterGen mode(MorphoFilterGenMode mode) => this.SetOption("mode", mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set morphological transform (from 0 to 6) (default erode)
        /// </summary>
        public MorphoFilterGen mode(int mode) => this.SetOptionRange("mode", mode, 0, 6);
        /// <summary>
        ///  set planes to filter (from 0 to 15) (default 7)
        /// </summary>
        public MorphoFilterGen planes(int planes) => this.SetOptionRange("planes", planes, 0, 15);
        /// <summary>
        ///  when to process structures (from 0 to 1) (default all)
        /// </summary>
        public MorphoFilterGen structure(MorphoFilterGenStructure structure) => this.SetOption("structure", structure.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  when to process structures (from 0 to 1) (default all)
        /// </summary>
        public MorphoFilterGen structure(int structure) => this.SetOptionRange("structure", structure, 0, 1);
        /// <summary>
        ///  Action to take when encountering EOF from secondary input  (from 0 to 2) (default repeat)
        /// </summary>
        public MorphoFilterGen eof_action(MorphoFilterGenEof_action eof_action) => this.SetOption("eof_action", eof_action.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  Action to take when encountering EOF from secondary input  (from 0 to 2) (default repeat)
        /// </summary>
        public MorphoFilterGen eof_action(int eof_action) => this.SetOptionRange("eof_action", eof_action, 0, 2);
        /// <summary>
        ///  force termination when the shortest input terminates (default false)
        /// </summary>
        public MorphoFilterGen shortest(bool shortest) => this.SetOption("shortest", shortest.ToFFmpegFlag());
        /// <summary>
        ///  extend last frame of secondary streams beyond EOF (default true)
        /// </summary>
        public MorphoFilterGen repeatlast(bool repeatlast) => this.SetOption("repeatlast", repeatlast.ToFFmpegFlag());
        /// <summary>
        ///  How strictly to sync streams based on secondary input timestamps (from 0 to 1) (default default)
        /// </summary>
        public MorphoFilterGen ts_sync_mode(MorphoFilterGenTs_sync_mode ts_sync_mode) => this.SetOption("ts_sync_mode", ts_sync_mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  How strictly to sync streams based on secondary input timestamps (from 0 to 1) (default default)
        /// </summary>
        public MorphoFilterGen ts_sync_mode(int ts_sync_mode) => this.SetOptionRange("ts_sync_mode", ts_sync_mode, 0, 1);
    }

    /// <summary>
    ///  set morphological transform (from 0 to 6) (default erode)
    /// </summary>
    public enum MorphoFilterGenMode
    {
        /// <summary>
        /// erode           0            ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("erode")]
        erode = 0,
        /// <summary>
        /// dilate          1            ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("dilate")]
        dilate = 1,
        /// <summary>
        /// open            2            ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("open")]
        open = 2,
        /// <summary>
        /// close           3            ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("close")]
        close = 3,
        /// <summary>
        /// gradient        4            ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("gradient")]
        gradient = 4,
        /// <summary>
        /// tophat          5            ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("tophat")]
        tophat = 5,
        /// <summary>
        /// blackhat        6            ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("blackhat")]
        blackhat = 6
    }

    /// <summary>
    ///  when to process structures (from 0 to 1) (default all)
    /// </summary>
    public enum MorphoFilterGenStructure
    {
        /// <summary>
        /// first           0            ..FV.....T. process only first structure, ignore rest
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("first")]
        first = 0,
        /// <summary>
        /// all             1            ..FV.....T. process all structure
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("all")]
        all = 1
    }

    /// <summary>
    ///  Action to take when encountering EOF from secondary input  (from 0 to 2) (default repeat)
    /// </summary>
    public enum MorphoFilterGenEof_action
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
    public enum MorphoFilterGenTs_sync_mode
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
        /// Apply Morphological filter.
        /// </summary>
        public static MorphoFilterGen MorphoFilterGen(this ImageMap input0, ImageMap input1) => new MorphoFilterGen(input0, input1);
    }
}