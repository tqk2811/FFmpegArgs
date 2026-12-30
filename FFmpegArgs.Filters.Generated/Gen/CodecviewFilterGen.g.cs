namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// T. codecview         V-&gt;V       Visualize information about some codecs.
    /// </summary>
    public class CodecviewFilterGen : ImageToImageFilter, ITimelineSupport
    {
        internal CodecviewFilterGen(ImageMap input) : base("codecview", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set motion vectors to visualize (default 0)
        /// </summary>
        public CodecviewFilterGen mv(CodecviewFilterGenMv mv) => this.SetOption("mv", mv.ToFlagNames());
        /// <summary>
        ///  (default false)
        /// </summary>
        public CodecviewFilterGen qp(bool qp) => this.SetOption("qp", qp.ToFFmpegFlag());
        /// <summary>
        ///  set motion vectors type (default 0)
        /// </summary>
        public CodecviewFilterGen mv_type(CodecviewFilterGenMv_type mv_type) => this.SetOption("mv_type", mv_type.ToFlagNames());
        /// <summary>
        ///  set motion vectors type (default 0)
        /// </summary>
        public CodecviewFilterGen mvt(CodecviewFilterGenMvt mvt) => this.SetOption("mvt", mvt.ToFlagNames());
        /// <summary>
        ///  set frame types to visualize motion vectors of (default 0)
        /// </summary>
        public CodecviewFilterGen frame_type(CodecviewFilterGenFrame_type frame_type) => this.SetOption("frame_type", frame_type.ToFlagNames());
        /// <summary>
        ///  set frame types to visualize motion vectors of (default 0)
        /// </summary>
        public CodecviewFilterGen ft(CodecviewFilterGenFt ft) => this.SetOption("ft", ft.ToFlagNames());
        /// <summary>
        ///  set block partitioning structure to visualize (default false)
        /// </summary>
        public CodecviewFilterGen block(bool block) => this.SetOption("block", block.ToFFmpegFlag());
    }

    /// <summary>
    ///  set motion vectors to visualize (default 0)
    /// </summary>
    [Flags]
    public enum CodecviewFilterGenMv
    {
        /// <summary>
        /// pf                           ..FV....... forward predicted MVs of P-frames
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("pf")]
        pf = 1,
        /// <summary>
        /// bf                           ..FV....... forward predicted MVs of B-frames
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bf")]
        bf = 2,
        /// <summary>
        /// bb                           ..FV....... backward predicted MVs of B-frames
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bb")]
        bb = 4
    }

    /// <summary>
    ///  set motion vectors type (default 0)
    /// </summary>
    [Flags]
    public enum CodecviewFilterGenMv_type
    {
        /// <summary>
        /// fp                           ..FV....... forward predicted MVs
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("fp")]
        fp = 1,
        /// <summary>
        /// bp                           ..FV....... backward predicted MVs
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bp")]
        bp = 2
    }

    /// <summary>
    ///  set motion vectors type (default 0)
    /// </summary>
    [Flags]
    public enum CodecviewFilterGenMvt
    {
        /// <summary>
        /// fp                           ..FV....... forward predicted MVs
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("fp")]
        fp = 1,
        /// <summary>
        /// bp                           ..FV....... backward predicted MVs
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bp")]
        bp = 2
    }

    /// <summary>
    ///  set frame types to visualize motion vectors of (default 0)
    /// </summary>
    [Flags]
    public enum CodecviewFilterGenFrame_type
    {
        /// <summary>
        /// if                           ..FV....... I-frames
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("if")]
        _if = 1,
        /// <summary>
        /// pf                           ..FV....... P-frames
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("pf")]
        pf = 2,
        /// <summary>
        /// bf                           ..FV....... B-frames
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bf")]
        bf = 4
    }

    /// <summary>
    ///  set frame types to visualize motion vectors of (default 0)
    /// </summary>
    [Flags]
    public enum CodecviewFilterGenFt
    {
        /// <summary>
        /// if                           ..FV....... I-frames
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("if")]
        _if = 1,
        /// <summary>
        /// pf                           ..FV....... P-frames
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("pf")]
        pf = 2,
        /// <summary>
        /// bf                           ..FV....... B-frames
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bf")]
        bf = 4
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Visualize information about some codecs.
        /// </summary>
        public static CodecviewFilterGen CodecviewFilterGen(this ImageMap input0) => new CodecviewFilterGen(input0);
    }
}