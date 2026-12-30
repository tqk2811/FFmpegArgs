namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. hdcd              A-&gt;A       Apply High Definition Compatible Digital (HDCD) decoding.
    /// </summary>
    public class HdcdFilterGen : AudioToAudioFilter
    {
        internal HdcdFilterGen(AudioMap input) : base("hdcd", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  Disable any format conversion or resampling in the filter graph. (default true)
        /// </summary>
        public HdcdFilterGen disable_autoconvert(bool disable_autoconvert) => this.SetOption("disable_autoconvert", disable_autoconvert.ToFFmpegFlag());
        /// <summary>
        ///  Process stereo channels together. Only apply target_gain when both channels match. (default true)
        /// </summary>
        public HdcdFilterGen process_stereo(bool process_stereo) => this.SetOption("process_stereo", process_stereo.ToFFmpegFlag());
        /// <summary>
        ///  Code detect timer period in ms. (from 100 to 60000) (default 2000)
        /// </summary>
        public HdcdFilterGen cdt_ms(int cdt_ms) => this.SetOptionRange("cdt_ms", cdt_ms, 100, 60000);
        /// <summary>
        ///  Always extend peaks above -3dBFS even when PE is not signaled. (default false)
        /// </summary>
        public HdcdFilterGen force_pe(bool force_pe) => this.SetOption("force_pe", force_pe.ToFFmpegFlag());
        /// <summary>
        ///  Replace audio with solid tone and signal some processing aspect in the amplitude. (from 0 to 4) (default off)
        /// </summary>
        public HdcdFilterGen analyze_mode(HdcdFilterGenAnalyze_mode analyze_mode) => this.SetOption("analyze_mode", analyze_mode.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  Replace audio with solid tone and signal some processing aspect in the amplitude. (from 0 to 4) (default off)
        /// </summary>
        public HdcdFilterGen analyze_mode(int analyze_mode) => this.SetOptionRange("analyze_mode", analyze_mode, 0, 4);
        /// <summary>
        ///  Valid bits per sample (location of the true LSB). (from 16 to 24) (default 16)
        /// </summary>
        public HdcdFilterGen bits_per_sample(HdcdFilterGenBits_per_sample bits_per_sample) => this.SetOption("bits_per_sample", bits_per_sample.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  Valid bits per sample (location of the true LSB). (from 16 to 24) (default 16)
        /// </summary>
        public HdcdFilterGen bits_per_sample(int bits_per_sample) => this.SetOptionRange("bits_per_sample", bits_per_sample, 16, 24);
    }

    /// <summary>
    ///  Replace audio with solid tone and signal some processing aspect in the amplitude. (from 0 to 4) (default off)
    /// </summary>
    public enum HdcdFilterGenAnalyze_mode
    {
        /// <summary>
        /// off             0            ..F.A...... disabled
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("off")]
        off = 0,
        /// <summary>
        /// lle             1            ..F.A...... gain adjustment level at each sample
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("lle")]
        lle = 1,
        /// <summary>
        /// pe              2            ..F.A...... samples where peak extend occurs
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("pe")]
        pe = 2,
        /// <summary>
        /// cdt             3            ..F.A...... samples where the code detect timer is active
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("cdt")]
        cdt = 3,
        /// <summary>
        /// tgm             4            ..F.A...... samples where the target gain does not match between channels
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("tgm")]
        tgm = 4
    }

    /// <summary>
    ///  Valid bits per sample (location of the true LSB). (from 16 to 24) (default 16)
    /// </summary>
    public enum HdcdFilterGenBits_per_sample
    {
        /// <summary>
        /// 16              16           ..F.A...... 16-bit (in s32 or s16)
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("16")]
        _16 = 16,
        /// <summary>
        /// 20              20           ..F.A...... 20-bit (in s32)
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("20")]
        _20 = 20,
        /// <summary>
        /// 24              24           ..F.A...... 24-bit (in s32)
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("24")]
        _24 = 24
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Apply High Definition Compatible Digital (HDCD) decoding.
        /// </summary>
        public static HdcdFilterGen HdcdFilterGen(this AudioMap input0) => new HdcdFilterGen(input0);
    }
}