namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// T. il                V-&gt;V       Deinterleave or interleave fields.
    /// </summary>
    public class IlFilterGen : ImageToImageFilter, ITimelineSupport
    {
        internal IlFilterGen(ImageMap input) : base("il", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  select luma mode (from 0 to 2) (default none)
        /// </summary>
        public IlFilterGen luma_mode(IlFilterGenLuma_mode luma_mode) => this.SetOption("luma_mode", luma_mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  select luma mode (from 0 to 2) (default none)
        /// </summary>
        public IlFilterGen luma_mode(int luma_mode) => this.SetOptionRange("luma_mode", luma_mode, 0, 2);
        /// <summary>
        ///  select chroma mode (from 0 to 2) (default none)
        /// </summary>
        public IlFilterGen chroma_mode(IlFilterGenChroma_mode chroma_mode) => this.SetOption("chroma_mode", chroma_mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  select chroma mode (from 0 to 2) (default none)
        /// </summary>
        public IlFilterGen chroma_mode(int chroma_mode) => this.SetOptionRange("chroma_mode", chroma_mode, 0, 2);
        /// <summary>
        ///  select alpha mode (from 0 to 2) (default none)
        /// </summary>
        public IlFilterGen alpha_mode(IlFilterGenAlpha_mode alpha_mode) => this.SetOption("alpha_mode", alpha_mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  select alpha mode (from 0 to 2) (default none)
        /// </summary>
        public IlFilterGen alpha_mode(int alpha_mode) => this.SetOptionRange("alpha_mode", alpha_mode, 0, 2);
        /// <summary>
        ///  swap luma fields (default false)
        /// </summary>
        public IlFilterGen luma_swap(bool luma_swap) => this.SetOption("luma_swap", luma_swap.ToFFmpegFlag());
        /// <summary>
        ///  swap luma fields (default false)
        /// </summary>
        public IlFilterGen ls(bool ls) => this.SetOption("ls", ls.ToFFmpegFlag());
        /// <summary>
        ///  swap chroma fields (default false)
        /// </summary>
        public IlFilterGen chroma_swap(bool chroma_swap) => this.SetOption("chroma_swap", chroma_swap.ToFFmpegFlag());
        /// <summary>
        ///  swap chroma fields (default false)
        /// </summary>
        public IlFilterGen cs(bool cs) => this.SetOption("cs", cs.ToFFmpegFlag());
        /// <summary>
        ///  swap alpha fields (default false)
        /// </summary>
        public IlFilterGen alpha_swap(bool alpha_swap) => this.SetOption("alpha_swap", alpha_swap.ToFFmpegFlag());
        /// <summary>
        ///  swap alpha fields (default false)
        /// </summary>
        public IlFilterGen _as(bool _as) => this.SetOption("as", _as.ToFFmpegFlag());
    }

    /// <summary>
    ///  select luma mode (from 0 to 2) (default none)
    /// </summary>
    public enum IlFilterGenLuma_mode
    {
        /// <summary>
        /// none            0            ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("none")]
        none = 0,
        /// <summary>
        /// interleave      1            ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("interleave")]
        interleave = 1,
        /// <summary>
        /// i               1            ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("i")]
        i = 1,
        /// <summary>
        /// deinterleave    2            ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("deinterleave")]
        deinterleave = 2,
        /// <summary>
        /// d               2            ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("d")]
        d = 2
    }

    /// <summary>
    ///  select chroma mode (from 0 to 2) (default none)
    /// </summary>
    public enum IlFilterGenChroma_mode
    {
        /// <summary>
        /// none            0            ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("none")]
        none = 0,
        /// <summary>
        /// interleave      1            ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("interleave")]
        interleave = 1,
        /// <summary>
        /// i               1            ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("i")]
        i = 1,
        /// <summary>
        /// deinterleave    2            ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("deinterleave")]
        deinterleave = 2,
        /// <summary>
        /// d               2            ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("d")]
        d = 2
    }

    /// <summary>
    ///  select alpha mode (from 0 to 2) (default none)
    /// </summary>
    public enum IlFilterGenAlpha_mode
    {
        /// <summary>
        /// none            0            ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("none")]
        none = 0,
        /// <summary>
        /// interleave      1            ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("interleave")]
        interleave = 1,
        /// <summary>
        /// i               1            ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("i")]
        i = 1,
        /// <summary>
        /// deinterleave    2            ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("deinterleave")]
        deinterleave = 2,
        /// <summary>
        /// d               2            ..FV.....T.
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("d")]
        d = 2
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Deinterleave or interleave fields.
        /// </summary>
        public static IlFilterGen IlFilterGen(this ImageMap input0) => new IlFilterGen(input0);
    }
}