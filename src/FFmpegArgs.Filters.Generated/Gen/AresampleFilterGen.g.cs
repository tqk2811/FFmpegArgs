namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. aresample         A-&gt;A       Resample audio data.
    /// </summary>
    public class AresampleFilterGen : AudioToAudioFilter
    {
        internal AresampleFilterGen(AudioMap input) : base("aresample", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  (from 0 to INT_MAX) (default 0)
        /// </summary>
        public AresampleFilterGen sample_rate(int sample_rate) => this.SetOptionRange("sample_rate", sample_rate, 0, INT_MAX);
        /// <summary>
        ///  set input sample rate (from 0 to INT_MAX) (default 0)
        /// </summary>
        public AresampleFilterGen isr(int isr) => this.SetOptionRange("isr", isr, 0, INT_MAX);
        /// <summary>
        ///  set input sample rate (from 0 to INT_MAX) (default 0)
        /// </summary>
        public AresampleFilterGen in_sample_rate(int in_sample_rate) => this.SetOptionRange("in_sample_rate", in_sample_rate, 0, INT_MAX);
        /// <summary>
        ///  set output sample rate (from 0 to INT_MAX) (default 0)
        /// </summary>
        public AresampleFilterGen osr(int osr) => this.SetOptionRange("osr", osr, 0, INT_MAX);
        /// <summary>
        ///  set output sample rate (from 0 to INT_MAX) (default 0)
        /// </summary>
        public AresampleFilterGen out_sample_rate(int out_sample_rate) => this.SetOptionRange("out_sample_rate", out_sample_rate, 0, INT_MAX);
        /// <summary>
        ///  set input sample format (default none)
        /// </summary>
        public AresampleFilterGen isf(AVSampleFormat isf) => this.SetOption("isf", isf.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set input sample format (default none)
        /// </summary>
        public AresampleFilterGen in_sample_fmt(AVSampleFormat in_sample_fmt) => this.SetOption("in_sample_fmt", in_sample_fmt.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set output sample format (default none)
        /// </summary>
        public AresampleFilterGen osf(AVSampleFormat osf) => this.SetOption("osf", osf.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set output sample format (default none)
        /// </summary>
        public AresampleFilterGen out_sample_fmt(AVSampleFormat out_sample_fmt) => this.SetOption("out_sample_fmt", out_sample_fmt.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set internal sample format (default none)
        /// </summary>
        public AresampleFilterGen tsf(AVSampleFormat tsf) => this.SetOption("tsf", tsf.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set internal sample format (default none)
        /// </summary>
        public AresampleFilterGen internal_sample_fmt(AVSampleFormat internal_sample_fmt) => this.SetOption("internal_sample_fmt", internal_sample_fmt.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set input channel layout
        /// </summary>
        public AresampleFilterGen ichl(ChannelLayout ichl) => this.SetOption("ichl", ichl.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set input channel layout
        /// </summary>
        public AresampleFilterGen in_chlayout(ChannelLayout in_chlayout) => this.SetOption("in_chlayout", in_chlayout.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set output channel layout
        /// </summary>
        public AresampleFilterGen ochl(ChannelLayout ochl) => this.SetOption("ochl", ochl.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set output channel layout
        /// </summary>
        public AresampleFilterGen out_chlayout(ChannelLayout out_chlayout) => this.SetOption("out_chlayout", out_chlayout.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set used channel layout
        /// </summary>
        public AresampleFilterGen uchl(ChannelLayout uchl) => this.SetOption("uchl", uchl.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set used channel layout
        /// </summary>
        public AresampleFilterGen used_chlayout(ChannelLayout used_chlayout) => this.SetOption("used_chlayout", used_chlayout.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set center mix level (from -32 to 32) (default 0.707107)
        /// </summary>
        public AresampleFilterGen clev(float clev) => this.SetOptionRange("clev", clev, -32, 32);
        /// <summary>
        ///  set center mix level (from -32 to 32) (default 0.707107)
        /// </summary>
        public AresampleFilterGen center_mix_level(float center_mix_level) => this.SetOptionRange("center_mix_level", center_mix_level, -32, 32);
        /// <summary>
        ///  set surround mix level (from -32 to 32) (default 0.707107)
        /// </summary>
        public AresampleFilterGen slev(float slev) => this.SetOptionRange("slev", slev, -32, 32);
        /// <summary>
        ///  set surround mix Level (from -32 to 32) (default 0.707107)
        /// </summary>
        public AresampleFilterGen surround_mix_level(float surround_mix_level) => this.SetOptionRange("surround_mix_level", surround_mix_level, -32, 32);
        /// <summary>
        ///  set LFE mix level (from -32 to 32) (default 0)
        /// </summary>
        public AresampleFilterGen lfe_mix_level(float lfe_mix_level) => this.SetOptionRange("lfe_mix_level", lfe_mix_level, -32, 32);
        /// <summary>
        ///  set rematrix volume (from -1000 to 1000) (default 1)
        /// </summary>
        public AresampleFilterGen rmvol(float rmvol) => this.SetOptionRange("rmvol", rmvol, -1000, 1000);
        /// <summary>
        ///  set rematrix volume (from -1000 to 1000) (default 1)
        /// </summary>
        public AresampleFilterGen rematrix_volume(float rematrix_volume) => this.SetOptionRange("rematrix_volume", rematrix_volume, -1000, 1000);
        /// <summary>
        ///  set rematrix maxval (from 0 to 1000) (default 0)
        /// </summary>
        public AresampleFilterGen rematrix_maxval(float rematrix_maxval) => this.SetOptionRange("rematrix_maxval", rematrix_maxval, 0, 1000);
        /// <summary>
        ///  set flags (default 0)
        /// </summary>
        public AresampleFilterGen flags(AresampleFilterGenFlags flags) => this.SetOption("flags", flags.ToFlagNames());
        /// <summary>
        ///  set flags (default 0)
        /// </summary>
        public AresampleFilterGen swr_flags(AresampleFilterGenSwr_flags swr_flags) => this.SetOption("swr_flags", swr_flags.ToFlagNames());
        /// <summary>
        ///  set dither scale (from 0 to INT_MAX) (default 1)
        /// </summary>
        public AresampleFilterGen dither_scale(float dither_scale) => this.SetOptionRange("dither_scale", dither_scale, 0, INT_MAX);
        /// <summary>
        ///  set dither method (from 0 to 71) (default 0)
        /// </summary>
        public AresampleFilterGen dither_method(AresampleFilterGenDither_method dither_method) => this.SetOption("dither_method", dither_method.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set dither method (from 0 to 71) (default 0)
        /// </summary>
        public AresampleFilterGen dither_method(int dither_method) => this.SetOptionRange("dither_method", dither_method, 0, 71);
        /// <summary>
        ///  set swr resampling filter size (from 0 to INT_MAX) (default 32)
        /// </summary>
        public AresampleFilterGen filter_size(int filter_size) => this.SetOptionRange("filter_size", filter_size, 0, INT_MAX);
        /// <summary>
        ///  set swr resampling phase shift (from 0 to 24) (default 10)
        /// </summary>
        public AresampleFilterGen phase_shift(int phase_shift) => this.SetOptionRange("phase_shift", phase_shift, 0, 24);
        /// <summary>
        ///  enable linear interpolation (default true)
        /// </summary>
        public AresampleFilterGen linear_interp(bool linear_interp) => this.SetOption("linear_interp", linear_interp.ToFFmpegFlag());
        /// <summary>
        ///  enable exact rational (default true)
        /// </summary>
        public AresampleFilterGen exact_rational(bool exact_rational) => this.SetOption("exact_rational", exact_rational.ToFFmpegFlag());
        /// <summary>
        ///  set cutoff frequency ratio (from 0 to 1) (default 0)
        /// </summary>
        public AresampleFilterGen cutoff(double cutoff) => this.SetOptionRange("cutoff", cutoff, 0, 1);
        /// <summary>
        ///  set cutoff frequency ratio (from 0 to 1) (default 0)
        /// </summary>
        public AresampleFilterGen resample_cutoff(double resample_cutoff) => this.SetOptionRange("resample_cutoff", resample_cutoff, 0, 1);
        /// <summary>
        ///  set resampling Engine (from 0 to 1) (default swr)
        /// </summary>
        public AresampleFilterGen resampler(AresampleFilterGenResampler resampler) => this.SetOption("resampler", resampler.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set resampling Engine (from 0 to 1) (default swr)
        /// </summary>
        public AresampleFilterGen resampler(int resampler) => this.SetOptionRange("resampler", resampler, 0, 1);
        /// <summary>
        ///  set soxr resampling precision (in bits) (from 15 to 33) (default 20)
        /// </summary>
        public AresampleFilterGen precision(double precision) => this.SetOptionRange("precision", precision, 15, 33);
        /// <summary>
        ///  enable soxr Chebyshev passband &amp; higher-precision irrational ratio approximation (default false)
        /// </summary>
        public AresampleFilterGen cheby(bool cheby) => this.SetOption("cheby", cheby.ToFFmpegFlag());
        /// <summary>
        ///  set minimum difference between timestamps and audio data (in seconds) below which no timestamp compensation of either kind is applied (from 0 to FLT_MAX) (default FLT_MAX)
        /// </summary>
        public AresampleFilterGen min_comp(float min_comp) => this.SetOptionRange("min_comp", min_comp, 0, FLT_MAX);
        /// <summary>
        ///  set minimum difference between timestamps and audio data (in seconds) to trigger padding/trimming the data. (from 0 to INT_MAX) (default 0.1)
        /// </summary>
        public AresampleFilterGen min_hard_comp(float min_hard_comp) => this.SetOptionRange("min_hard_comp", min_hard_comp, 0, INT_MAX);
        /// <summary>
        ///  set duration (in seconds) over which data is stretched/squeezed to make it match the timestamps. (from 0 to INT_MAX) (default 1)
        /// </summary>
        public AresampleFilterGen comp_duration(float comp_duration) => this.SetOptionRange("comp_duration", comp_duration, 0, INT_MAX);
        /// <summary>
        ///  set maximum factor by which data is stretched/squeezed to make it match the timestamps. (from INT_MIN to INT_MAX) (default 0)
        /// </summary>
        public AresampleFilterGen max_soft_comp(float max_soft_comp) => this.SetOptionRange("max_soft_comp", max_soft_comp, INT_MIN, INT_MAX);
        /// <summary>
        ///  simplified 1 parameter audio timestamp matching, 0(disabled), 1(filling and trimming), &gt;1(maximum stretch/squeeze in samples per second) (from INT_MIN to INT_MAX) (default 0)
        /// </summary>
        public AresampleFilterGen _async(float _async) => this.SetOptionRange("async", _async, INT_MIN, INT_MAX);
        /// <summary>
        ///  Assume the first pts should be this value (in samples). (from I64_MIN to I64_MAX) (default I64_MIN)
        /// </summary>
        public AresampleFilterGen first_pts(long first_pts) => this.SetOptionRange("first_pts", first_pts, I64_MIN, I64_MAX);
        /// <summary>
        ///  set matrixed stereo encoding (from 0 to 6) (default none)
        /// </summary>
        public AresampleFilterGen matrix_encoding(AresampleFilterGenMatrix_encoding matrix_encoding) => this.SetOption("matrix_encoding", matrix_encoding.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set matrixed stereo encoding (from 0 to 6) (default none)
        /// </summary>
        public AresampleFilterGen matrix_encoding(int matrix_encoding) => this.SetOptionRange("matrix_encoding", matrix_encoding, 0, 6);
        /// <summary>
        ///  select swr filter type (from 0 to 2) (default kaiser)
        /// </summary>
        public AresampleFilterGen filter_type(AresampleFilterGenFilter_type filter_type) => this.SetOption("filter_type", filter_type.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  select swr filter type (from 0 to 2) (default kaiser)
        /// </summary>
        public AresampleFilterGen filter_type(int filter_type) => this.SetOptionRange("filter_type", filter_type, 0, 2);
        /// <summary>
        ///  set swr Kaiser window beta (from 2 to 16) (default 9)
        /// </summary>
        public AresampleFilterGen kaiser_beta(double kaiser_beta) => this.SetOptionRange("kaiser_beta", kaiser_beta, 2, 16);
        /// <summary>
        ///  set swr number of output sample bits (from 0 to 64) (default 0)
        /// </summary>
        public AresampleFilterGen output_sample_bits(int output_sample_bits) => this.SetOptionRange("output_sample_bits", output_sample_bits, 0, 64);
    }

    /// <summary>
    ///  set flags (default 0)
    /// </summary>
    [Flags]
    public enum AresampleFilterGenFlags
    {
        /// <summary>
        /// res                          ....A...... force resampling
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("res")]
        res = 1
    }

    /// <summary>
    ///  set flags (default 0)
    /// </summary>
    [Flags]
    public enum AresampleFilterGenSwr_flags
    {
        /// <summary>
        /// res                          ....A...... force resampling
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("res")]
        res = 1
    }

    /// <summary>
    ///  set dither method (from 0 to 71) (default 0)
    /// </summary>
    public enum AresampleFilterGenDither_method
    {
        /// <summary>
        /// rectangular     1            ....A...... select rectangular dither
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("rectangular")]
        rectangular = 1,
        /// <summary>
        /// triangular      2            ....A...... select triangular dither
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("triangular")]
        triangular = 2,
        /// <summary>
        /// triangular_hp   3            ....A...... select triangular dither with high pass
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("triangular_hp")]
        triangular_hp = 3,
        /// <summary>
        /// lipshitz        65           ....A...... select Lipshitz noise shaping dither
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("lipshitz")]
        lipshitz = 65,
        /// <summary>
        /// shibata         69           ....A...... select Shibata noise shaping dither
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("shibata")]
        shibata = 69,
        /// <summary>
        /// low_shibata     70           ....A...... select low Shibata noise shaping dither
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("low_shibata")]
        low_shibata = 70,
        /// <summary>
        /// high_shibata    71           ....A...... select high Shibata noise shaping dither
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("high_shibata")]
        high_shibata = 71,
        /// <summary>
        /// f_weighted      66           ....A...... select f-weighted noise shaping dither
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("f_weighted")]
        f_weighted = 66,
        /// <summary>
        /// modified_e_weighted 67           ....A...... select modified-e-weighted noise shaping dither
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("modified_e_weighted")]
        modified_e_weighted = 67,
        /// <summary>
        /// improved_e_weighted 68           ....A...... select improved-e-weighted noise shaping dither
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("improved_e_weighted")]
        improved_e_weighted = 68
    }

    /// <summary>
    ///  set resampling Engine (from 0 to 1) (default swr)
    /// </summary>
    public enum AresampleFilterGenResampler
    {
        /// <summary>
        /// swr             0            ....A...... select SW Resampler
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("swr")]
        swr = 0,
        /// <summary>
        /// soxr            1            ....A...... select SoX Resampler
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("soxr")]
        soxr = 1
    }

    /// <summary>
    ///  set matrixed stereo encoding (from 0 to 6) (default none)
    /// </summary>
    public enum AresampleFilterGenMatrix_encoding
    {
        /// <summary>
        /// none            0            ....A...... select none
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("none")]
        none = 0,
        /// <summary>
        /// dolby           1            ....A...... select Dolby
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("dolby")]
        dolby = 1,
        /// <summary>
        /// dplii           2            ....A...... select Dolby Pro Logic II
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("dplii")]
        dplii = 2
    }

    /// <summary>
    ///  select swr filter type (from 0 to 2) (default kaiser)
    /// </summary>
    public enum AresampleFilterGenFilter_type
    {
        /// <summary>
        /// cubic           0            ....A...... select cubic
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("cubic")]
        cubic = 0,
        /// <summary>
        /// blackman_nuttall 1            ....A...... select Blackman Nuttall windowed sinc
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("blackman_nuttall")]
        blackman_nuttall = 1,
        /// <summary>
        /// kaiser          2            ....A...... select Kaiser windowed sinc
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("kaiser")]
        kaiser = 2
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Resample audio data.
        /// </summary>
        public static AresampleFilterGen AresampleFilterGen(this AudioMap input0) => new AresampleFilterGen(input0);
    }
}