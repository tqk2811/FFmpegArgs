namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. program_opencl    N-&gt;V       Filter video using an OpenCL program
    /// </summary>
    public class Program_openclFilterGen : ImageToImageFilter
    {
        internal Program_openclFilterGen(params ImageMap[] inputs) : base("program_opencl", inputs)
        {
            this.SetOptionRange("inputs", inputs.Length, 1, INT_MAX);
            AddMapOut();
        }

        /// <summary>
        ///  OpenCL program source file
        /// </summary>
        public Program_openclFilterGen source(String source) => this.SetOption("source", source.ToString());
        /// <summary>
        ///  Kernel name in program
        /// </summary>
        public Program_openclFilterGen kernel(String kernel) => this.SetOption("kernel", kernel.ToString());
        /// <summary>
        ///  Number of inputs (from 1 to INT_MAX) (default 1)
        /// </summary>
        public Program_openclFilterGen inputs(int inputs) => this.SetOptionRange("inputs", inputs, 1, INT_MAX);
        /// <summary>
        ///  Video size
        /// </summary>
        public Program_openclFilterGen size(Size size) => this.SetOption("size", $"{size.Width}x{size.Height}");
        /// <summary>
        ///  Action to take when encountering EOF from secondary input  (from 0 to 2) (default repeat)
        /// </summary>
        public Program_openclFilterGen eof_action(Program_openclFilterGenEof_action eof_action) => this.SetOption("eof_action", eof_action.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  Action to take when encountering EOF from secondary input  (from 0 to 2) (default repeat)
        /// </summary>
        public Program_openclFilterGen eof_action(int eof_action) => this.SetOptionRange("eof_action", eof_action, 0, 2);
        /// <summary>
        ///  force termination when the shortest input terminates (default false)
        /// </summary>
        public Program_openclFilterGen shortest(bool shortest) => this.SetOption("shortest", shortest.ToFFmpegFlag());
        /// <summary>
        ///  extend last frame of secondary streams beyond EOF (default true)
        /// </summary>
        public Program_openclFilterGen repeatlast(bool repeatlast) => this.SetOption("repeatlast", repeatlast.ToFFmpegFlag());
        /// <summary>
        ///  How strictly to sync streams based on secondary input timestamps (from 0 to 1) (default default)
        /// </summary>
        public Program_openclFilterGen ts_sync_mode(Program_openclFilterGenTs_sync_mode ts_sync_mode) => this.SetOption("ts_sync_mode", ts_sync_mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  How strictly to sync streams based on secondary input timestamps (from 0 to 1) (default default)
        /// </summary>
        public Program_openclFilterGen ts_sync_mode(int ts_sync_mode) => this.SetOptionRange("ts_sync_mode", ts_sync_mode, 0, 1);
    }

    /// <summary>
    ///  Action to take when encountering EOF from secondary input  (from 0 to 2) (default repeat)
    /// </summary>
    public enum Program_openclFilterGenEof_action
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
    public enum Program_openclFilterGenTs_sync_mode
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
        /// Filter video using an OpenCL program
        /// </summary>
        public static Program_openclFilterGen Program_openclFilterGen(this ImageMap input, params ImageMap[] inputs) => new Program_openclFilterGen([input, ..inputs]);
    }
}