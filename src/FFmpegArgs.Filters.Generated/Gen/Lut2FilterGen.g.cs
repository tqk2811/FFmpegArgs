namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// TS lut2              VV-&gt;V      Compute and apply a lookup table from two video inputs.
    /// </summary>
    public class Lut2FilterGen : ImageToImageFilter, ITimelineSupport, ISliceThreading
    {
        internal Lut2FilterGen(params ImageMap[] inputs) : base("lut2", inputs)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set component #0 expression (default &quot;x&quot;)
        /// </summary>
        public Lut2FilterGen c0(ExpressionValue c0) => this.SetOption("c0", (string)c0);
        /// <summary>
        ///  set component #1 expression (default &quot;x&quot;)
        /// </summary>
        public Lut2FilterGen c1(ExpressionValue c1) => this.SetOption("c1", (string)c1);
        /// <summary>
        ///  set component #2 expression (default &quot;x&quot;)
        /// </summary>
        public Lut2FilterGen c2(ExpressionValue c2) => this.SetOption("c2", (string)c2);
        /// <summary>
        ///  set component #3 expression (default &quot;x&quot;)
        /// </summary>
        public Lut2FilterGen c3(ExpressionValue c3) => this.SetOption("c3", (string)c3);
        /// <summary>
        ///  set output depth (from 0 to 16) (default 0)
        /// </summary>
        public Lut2FilterGen d(int d) => this.SetOptionRange("d", d, 0, 16);
        /// <summary>
        ///  Action to take when encountering EOF from secondary input  (from 0 to 2) (default repeat)
        /// </summary>
        public Lut2FilterGen eof_action(Lut2FilterGenEof_action eof_action) => this.SetOption("eof_action", eof_action.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  Action to take when encountering EOF from secondary input  (from 0 to 2) (default repeat)
        /// </summary>
        public Lut2FilterGen eof_action(int eof_action) => this.SetOptionRange("eof_action", eof_action, 0, 2);
        /// <summary>
        ///  force termination when the shortest input terminates (default false)
        /// </summary>
        public Lut2FilterGen shortest(bool shortest) => this.SetOption("shortest", shortest.ToFFmpegFlag());
        /// <summary>
        ///  extend last frame of secondary streams beyond EOF (default true)
        /// </summary>
        public Lut2FilterGen repeatlast(bool repeatlast) => this.SetOption("repeatlast", repeatlast.ToFFmpegFlag());
        /// <summary>
        ///  How strictly to sync streams based on secondary input timestamps (from 0 to 1) (default default)
        /// </summary>
        public Lut2FilterGen ts_sync_mode(Lut2FilterGenTs_sync_mode ts_sync_mode) => this.SetOption("ts_sync_mode", ts_sync_mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  How strictly to sync streams based on secondary input timestamps (from 0 to 1) (default default)
        /// </summary>
        public Lut2FilterGen ts_sync_mode(int ts_sync_mode) => this.SetOptionRange("ts_sync_mode", ts_sync_mode, 0, 1);
    }

    /// <summary>
    ///  Action to take when encountering EOF from secondary input  (from 0 to 2) (default repeat)
    /// </summary>
    public enum Lut2FilterGenEof_action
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
    public enum Lut2FilterGenTs_sync_mode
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
        /// Compute and apply a lookup table from two video inputs.
        /// </summary>
        public static Lut2FilterGen Lut2FilterGen(this ImageMap input0, ImageMap input1) => new Lut2FilterGen(input0, input1);
    }
}