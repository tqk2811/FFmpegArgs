namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// T. spp               V-&gt;V       Apply a simple post processing filter.
    /// </summary>
    public class SppFilterGen : ImageToImageFilter, ITimelineSupport
    {
        internal SppFilterGen(ImageMap input) : base("spp", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set quality (from 0 to 6) (default 3)
        /// </summary>
        public SppFilterGen quality(int quality) => this.SetOptionRange("quality", quality, 0, 6);
        /// <summary>
        ///  force a constant quantizer parameter (from 0 to 63) (default 0)
        /// </summary>
        public SppFilterGen qp(int qp) => this.SetOptionRange("qp", qp, 0, 63);
        /// <summary>
        ///  set thresholding mode (from 0 to 1) (default hard)
        /// </summary>
        public SppFilterGen mode(SppFilterGenMode mode) => this.SetOption("mode", mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set thresholding mode (from 0 to 1) (default hard)
        /// </summary>
        public SppFilterGen mode(int mode) => this.SetOptionRange("mode", mode, 0, 1);
        /// <summary>
        ///  use B-frames&#39; QP (default false)
        /// </summary>
        public SppFilterGen use_bframe_qp(bool use_bframe_qp) => this.SetOption("use_bframe_qp", use_bframe_qp.ToFFmpegFlag());
        /// <summary>
        ///  DCT algorithm (from 0 to INT_MAX) (default auto)
        /// </summary>
        public SppFilterGen dct(SppFilterGenDct dct) => this.SetOption("dct", dct.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  DCT algorithm (from 0 to INT_MAX) (default auto)
        /// </summary>
        public SppFilterGen dct(int dct) => this.SetOptionRange("dct", dct, 0, INT_MAX);
        /// <summary>
        ///  select IDCT implementation (from 0 to INT_MAX) (default auto)
        /// </summary>
        public SppFilterGen idct(SppFilterGenIdct idct) => this.SetOption("idct", idct.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  select IDCT implementation (from 0 to INT_MAX) (default auto)
        /// </summary>
        public SppFilterGen idct(int idct) => this.SetOptionRange("idct", idct, 0, INT_MAX);
    }

    /// <summary>
    ///  set thresholding mode (from 0 to 1) (default hard)
    /// </summary>
    public enum SppFilterGenMode
    {
        /// <summary>
        /// hard            0            ..FV....... hard thresholding
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("hard")]
        hard = 0,
        /// <summary>
        /// soft            1            ..FV....... soft thresholding
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("soft")]
        soft = 1
    }

    /// <summary>
    ///  DCT algorithm (from 0 to INT_MAX) (default auto)
    /// </summary>
    public enum SppFilterGenDct
    {
        /// <summary>
        /// auto            0            E..V....... autoselect a good one
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("auto")]
        auto = 0,
        /// <summary>
        /// fastint         1            E..V....... fast integer (experimental / for debugging)
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("fastint")]
        fastint = 1,
        /// <summary>
        /// int             2            E..V....... accurate integer
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("int")]
        _int = 2,
        /// <summary>
        /// mmx             3            E..V....... experimental / for debugging
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("mmx")]
        mmx = 3,
        /// <summary>
        /// altivec         5            E..V....... experimental / for debugging
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("altivec")]
        altivec = 5,
        /// <summary>
        /// faan            6            E..V....... floating point AAN DCT (experimental / for debugging)
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("faan")]
        faan = 6
    }

    /// <summary>
    ///  select IDCT implementation (from 0 to INT_MAX) (default auto)
    /// </summary>
    public enum SppFilterGenIdct
    {
        /// <summary>
        /// auto            0            ED.V....... autoselect a good one
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("auto")]
        auto = 0,
        /// <summary>
        /// int             1            ED.V....... experimental / for debugging
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("int")]
        _int = 1,
        /// <summary>
        /// simple          2            ED.V....... experimental / for debugging
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("simple")]
        simple = 2,
        /// <summary>
        /// simplemmx       3            ED.V....... experimental / for debugging
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("simplemmx")]
        simplemmx = 3,
        /// <summary>
        /// arm             7            ED.V....... experimental / for debugging
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("arm")]
        arm = 7,
        /// <summary>
        /// altivec         8            ED.V....... experimental / for debugging
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("altivec")]
        altivec = 8,
        /// <summary>
        /// simplearm       10           ED.V....... experimental / for debugging
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("simplearm")]
        simplearm = 10,
        /// <summary>
        /// simplearmv5te   16           ED.V....... experimental / for debugging
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("simplearmv5te")]
        simplearmv5te = 16,
        /// <summary>
        /// simplearmv6     17           ED.V....... experimental / for debugging
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("simplearmv6")]
        simplearmv6 = 17,
        /// <summary>
        /// simpleneon      22           ED.V....... experimental / for debugging
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("simpleneon")]
        simpleneon = 22,
        /// <summary>
        /// xvid            14           ED.V....... experimental / for debugging
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("xvid")]
        xvid = 14,
        /// <summary>
        /// xvidmmx         14           ED.V....... experimental / for debugging
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("xvidmmx")]
        xvidmmx = 14,
        /// <summary>
        /// faani           20           ED.V....... floating point AAN IDCT (experimental / for debugging)
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("faani")]
        faani = 20,
        /// <summary>
        /// simpleauto      128          ED.V....... experimental / for debugging
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("simpleauto")]
        simpleauto = 128
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Apply a simple post processing filter.
        /// </summary>
        public static SppFilterGen SppFilterGen(this ImageMap input0) => new SppFilterGen(input0);
    }
}