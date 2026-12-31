namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. scale2ref         VV-&gt;VV     Scale the input video size and/or convert the image format to the given reference.
    /// </summary>
    public class Scale2refFilterGen : ImageToImageFilter
    {
        internal Scale2refFilterGen(params ImageMap[] inputs) : base("scale2ref", inputs)
        {
            AddMultiMapOut(2);
        }

        /// <summary>
        ///  Output video width
        /// </summary>
        public Scale2refFilterGen width(String width) => this.SetOption("width", width.ToString());
        /// <summary>
        ///  Output video height
        /// </summary>
        public Scale2refFilterGen height(String height) => this.SetOption("height", height.ToString());
        /// <summary>
        ///  Flags to pass to libswscale (default &quot;&quot;)
        /// </summary>
        public Scale2refFilterGen flags(String flags) => this.SetOption("flags", flags.ToString());
        /// <summary>
        ///  set interlacing (default false)
        /// </summary>
        public Scale2refFilterGen interl(bool interl) => this.SetOption("interl", interl.ToFFmpegFlag());
        /// <summary>
        ///  set video size
        /// </summary>
        public Scale2refFilterGen size(String size) => this.SetOption("size", size.ToString());
        /// <summary>
        ///  set input YCbCr type (from -1 to 17) (default auto)
        /// </summary>
        public Scale2refFilterGen in_color_matrix(Scale2refFilterGenIn_color_matrix in_color_matrix) => this.SetOption("in_color_matrix", in_color_matrix.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set input YCbCr type (from -1 to 17) (default auto)
        /// </summary>
        public Scale2refFilterGen in_color_matrix(int in_color_matrix) => this.SetOptionRange("in_color_matrix", in_color_matrix, -1, 17);
        /// <summary>
        ///  set output YCbCr type (from 0 to 17) (default 2)
        /// </summary>
        public Scale2refFilterGen out_color_matrix(Scale2refFilterGenOut_color_matrix out_color_matrix) => this.SetOption("out_color_matrix", out_color_matrix.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set output YCbCr type (from 0 to 17) (default 2)
        /// </summary>
        public Scale2refFilterGen out_color_matrix(int out_color_matrix) => this.SetOptionRange("out_color_matrix", out_color_matrix, 0, 17);
        /// <summary>
        ///  set input color range (from 0 to 2) (default auto)
        /// </summary>
        public Scale2refFilterGen in_range(Scale2refFilterGenIn_range in_range) => this.SetOption("in_range", in_range.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set input color range (from 0 to 2) (default auto)
        /// </summary>
        public Scale2refFilterGen in_range(int in_range) => this.SetOptionRange("in_range", in_range, 0, 2);
        /// <summary>
        ///  set output color range (from 0 to 2) (default auto)
        /// </summary>
        public Scale2refFilterGen out_range(Scale2refFilterGenOut_range out_range) => this.SetOption("out_range", out_range.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set output color range (from 0 to 2) (default auto)
        /// </summary>
        public Scale2refFilterGen out_range(int out_range) => this.SetOptionRange("out_range", out_range, 0, 2);
        /// <summary>
        ///  set input chroma sample location (from 0 to 6) (default auto)
        /// </summary>
        public Scale2refFilterGen in_chroma_loc(Scale2refFilterGenIn_chroma_loc in_chroma_loc) => this.SetOption("in_chroma_loc", in_chroma_loc.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set input chroma sample location (from 0 to 6) (default auto)
        /// </summary>
        public Scale2refFilterGen in_chroma_loc(int in_chroma_loc) => this.SetOptionRange("in_chroma_loc", in_chroma_loc, 0, 6);
        /// <summary>
        ///  set output chroma sample location (from 0 to 6) (default auto)
        /// </summary>
        public Scale2refFilterGen out_chroma_loc(Scale2refFilterGenOut_chroma_loc out_chroma_loc) => this.SetOption("out_chroma_loc", out_chroma_loc.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set output chroma sample location (from 0 to 6) (default auto)
        /// </summary>
        public Scale2refFilterGen out_chroma_loc(int out_chroma_loc) => this.SetOptionRange("out_chroma_loc", out_chroma_loc, 0, 6);
        /// <summary>
        ///  set input primaries (from -1 to 22) (default auto)
        /// </summary>
        public Scale2refFilterGen in_primaries(Scale2refFilterGenIn_primaries in_primaries) => this.SetOption("in_primaries", in_primaries.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set input primaries (from -1 to 22) (default auto)
        /// </summary>
        public Scale2refFilterGen in_primaries(int in_primaries) => this.SetOptionRange("in_primaries", in_primaries, -1, 22);
        /// <summary>
        ///  set output primaries (from -1 to 22) (default auto)
        /// </summary>
        public Scale2refFilterGen out_primaries(Scale2refFilterGenOut_primaries out_primaries) => this.SetOption("out_primaries", out_primaries.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set output primaries (from -1 to 22) (default auto)
        /// </summary>
        public Scale2refFilterGen out_primaries(int out_primaries) => this.SetOptionRange("out_primaries", out_primaries, -1, 22);
        /// <summary>
        ///  set output color transfer (from -1 to 18) (default auto)
        /// </summary>
        public Scale2refFilterGen in_transfer(Scale2refFilterGenIn_transfer in_transfer) => this.SetOption("in_transfer", in_transfer.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set output color transfer (from -1 to 18) (default auto)
        /// </summary>
        public Scale2refFilterGen in_transfer(int in_transfer) => this.SetOptionRange("in_transfer", in_transfer, -1, 18);
        /// <summary>
        ///  set output color transfer (from -1 to 18) (default auto)
        /// </summary>
        public Scale2refFilterGen out_transfer(Scale2refFilterGenOut_transfer out_transfer) => this.SetOption("out_transfer", out_transfer.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set output color transfer (from -1 to 18) (default auto)
        /// </summary>
        public Scale2refFilterGen out_transfer(int out_transfer) => this.SetOptionRange("out_transfer", out_transfer, -1, 18);
        /// <summary>
        ///  input vertical chroma position in luma grid/256 (from -513 to 512) (default -513)
        /// </summary>
        public Scale2refFilterGen in_v_chr_pos(int in_v_chr_pos) => this.SetOptionRange("in_v_chr_pos", in_v_chr_pos, -513, 512);
        /// <summary>
        ///  input horizontal chroma position in luma grid/256 (from -513 to 512) (default -513)
        /// </summary>
        public Scale2refFilterGen in_h_chr_pos(int in_h_chr_pos) => this.SetOptionRange("in_h_chr_pos", in_h_chr_pos, -513, 512);
        /// <summary>
        ///  output vertical chroma position in luma grid/256 (from -513 to 512) (default -513)
        /// </summary>
        public Scale2refFilterGen out_v_chr_pos(int out_v_chr_pos) => this.SetOptionRange("out_v_chr_pos", out_v_chr_pos, -513, 512);
        /// <summary>
        ///  output horizontal chroma position in luma grid/256 (from -513 to 512) (default -513)
        /// </summary>
        public Scale2refFilterGen out_h_chr_pos(int out_h_chr_pos) => this.SetOptionRange("out_h_chr_pos", out_h_chr_pos, -513, 512);
        /// <summary>
        ///  decrease or increase w/h if necessary to keep the original AR (from 0 to 2) (default disable)
        /// </summary>
        public Scale2refFilterGen force_original_aspect_ratio(Scale2refFilterGenForce_original_aspect_ratio force_original_aspect_ratio) => this.SetOption("force_original_aspect_ratio", force_original_aspect_ratio.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  decrease or increase w/h if necessary to keep the original AR (from 0 to 2) (default disable)
        /// </summary>
        public Scale2refFilterGen force_original_aspect_ratio(int force_original_aspect_ratio) => this.SetOptionRange("force_original_aspect_ratio", force_original_aspect_ratio, 0, 2);
        /// <summary>
        ///  enforce that the output resolution is divisible by a defined integer when force_original_aspect_ratio is used (from 1 to 256) (default 1)
        /// </summary>
        public Scale2refFilterGen force_divisible_by(int force_divisible_by) => this.SetOptionRange("force_divisible_by", force_divisible_by, 1, 256);
        /// <summary>
        ///  reset SAR to 1 and scale to square pixels if scaling proportionally (default false)
        /// </summary>
        public Scale2refFilterGen reset_sar(bool reset_sar) => this.SetOption("reset_sar", reset_sar.ToFFmpegFlag());
        /// <summary>
        ///  Scaler param 0 (from -DBL_MAX to DBL_MAX) (default DBL_MAX)
        /// </summary>
        public Scale2refFilterGen param0(double param0) => this.SetOptionRange("param0", param0, -DBL_MAX, DBL_MAX);
        /// <summary>
        ///  Scaler param 1 (from -DBL_MAX to DBL_MAX) (default DBL_MAX)
        /// </summary>
        public Scale2refFilterGen param1(double param1) => this.SetOptionRange("param1", param1, -DBL_MAX, DBL_MAX);
        /// <summary>
        ///  specify when to evaluate expressions (from 0 to 1) (default init)
        /// </summary>
        public Scale2refFilterGen eval(Scale2refFilterGenEval eval) => this.SetOption("eval", eval.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  specify when to evaluate expressions (from 0 to 1) (default init)
        /// </summary>
        public Scale2refFilterGen eval(int eval) => this.SetOptionRange("eval", eval, 0, 1);
        /// <summary>
        ///  swscale flags (default bicubic)
        /// </summary>
        public Scale2refFilterGen sws_flags(Scale2refFilterGenSws_flags sws_flags) => this.SetOption("sws_flags", sws_flags.ToFlagNames());
        /// <summary>
        ///  set scaling algorithm (from 0 to 8) (default auto)
        /// </summary>
        public Scale2refFilterGen scaler(Scale2refFilterGenScaler scaler) => this.SetOption("scaler", scaler.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set scaling algorithm (from 0 to 8) (default auto)
        /// </summary>
        public Scale2refFilterGen scaler(int scaler) => this.SetOptionRange("scaler", scaler, 0, 8);
        /// <summary>
        ///  set subsampling algorithm (from 0 to 8) (default auto)
        /// </summary>
        public Scale2refFilterGen scaler_sub(Scale2refFilterGenScaler_sub scaler_sub) => this.SetOption("scaler_sub", scaler_sub.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set subsampling algorithm (from 0 to 8) (default auto)
        /// </summary>
        public Scale2refFilterGen scaler_sub(int scaler_sub) => this.SetOptionRange("scaler_sub", scaler_sub, 0, 8);
        /// <summary>
        ///  source width (from 1 to INT_MAX) (default 16)
        /// </summary>
        public Scale2refFilterGen srcw(int srcw) => this.SetOptionRange("srcw", srcw, 1, INT_MAX);
        /// <summary>
        ///  source height (from 1 to INT_MAX) (default 16)
        /// </summary>
        public Scale2refFilterGen srch(int srch) => this.SetOptionRange("srch", srch, 1, INT_MAX);
        /// <summary>
        ///  destination width (from 1 to INT_MAX) (default 16)
        /// </summary>
        public Scale2refFilterGen dstw(int dstw) => this.SetOptionRange("dstw", dstw, 1, INT_MAX);
        /// <summary>
        ///  destination height (from 1 to INT_MAX) (default 16)
        /// </summary>
        public Scale2refFilterGen dsth(int dsth) => this.SetOptionRange("dsth", dsth, 1, INT_MAX);
        /// <summary>
        ///  source format (default yuv420p)
        /// </summary>
        public Scale2refFilterGen src_format(PixFmt src_format) => this.SetOption("src_format", src_format.ToFFmpegName());
        /// <summary>
        ///  destination format (default yuv420p)
        /// </summary>
        public Scale2refFilterGen dst_format(PixFmt dst_format) => this.SetOption("dst_format", dst_format.ToFFmpegName());
        /// <summary>
        ///  source is full range (default false)
        /// </summary>
        public Scale2refFilterGen src_range(bool src_range) => this.SetOption("src_range", src_range.ToFFmpegFlag());
        /// <summary>
        ///  destination is full range (default false)
        /// </summary>
        public Scale2refFilterGen dst_range(bool dst_range) => this.SetOption("dst_range", dst_range.ToFFmpegFlag());
        /// <summary>
        ///  gamma correct scaling (default false)
        /// </summary>
        public Scale2refFilterGen gamma(bool gamma) => this.SetOption("gamma", gamma.ToFFmpegFlag());
        /// <summary>
        ///  source vertical chroma position in luma grid/256 (from -513 to 1024) (default -513)
        /// </summary>
        public Scale2refFilterGen src_v_chr_pos(int src_v_chr_pos) => this.SetOptionRange("src_v_chr_pos", src_v_chr_pos, -513, 1024);
        /// <summary>
        ///  source horizontal chroma position in luma grid/256 (from -513 to 1024) (default -513)
        /// </summary>
        public Scale2refFilterGen src_h_chr_pos(int src_h_chr_pos) => this.SetOptionRange("src_h_chr_pos", src_h_chr_pos, -513, 1024);
        /// <summary>
        ///  destination vertical chroma position in luma grid/256 (from -513 to 1024) (default -513)
        /// </summary>
        public Scale2refFilterGen dst_v_chr_pos(int dst_v_chr_pos) => this.SetOptionRange("dst_v_chr_pos", dst_v_chr_pos, -513, 1024);
        /// <summary>
        ///  destination horizontal chroma position in luma grid/256 (from -513 to 1024) (default -513)
        /// </summary>
        public Scale2refFilterGen dst_h_chr_pos(int dst_h_chr_pos) => this.SetOptionRange("dst_h_chr_pos", dst_h_chr_pos, -513, 1024);
        /// <summary>
        ///  set dithering algorithm (from 0 to 5) (default auto)
        /// </summary>
        public Scale2refFilterGen sws_dither(Scale2refFilterGenSws_dither sws_dither) => this.SetOption("sws_dither", sws_dither.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set dithering algorithm (from 0 to 5) (default auto)
        /// </summary>
        public Scale2refFilterGen sws_dither(int sws_dither) => this.SetOptionRange("sws_dither", sws_dither, 0, 5);
        /// <summary>
        ///  mode for alpha -&gt; non alpha (from 0 to 2) (default none)
        /// </summary>
        public Scale2refFilterGen alphablend(Scale2refFilterGenAlphablend alphablend) => this.SetOption("alphablend", alphablend.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  mode for alpha -&gt; non alpha (from 0 to 2) (default none)
        /// </summary>
        public Scale2refFilterGen alphablend(int alphablend) => this.SetOptionRange("alphablend", alphablend, 0, 2);
        /// <summary>
        ///  number of threads (from 0 to INT_MAX) (default 1)
        /// </summary>
        public Scale2refFilterGen threads(Scale2refFilterGenThreads threads) => this.SetOption("threads", threads.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  number of threads (from 0 to INT_MAX) (default 1)
        /// </summary>
        public Scale2refFilterGen threads(int threads) => this.SetOptionRange("threads", threads, 0, INT_MAX);
        /// <summary>
        ///  color mapping intent (from 0 to 3) (default relative_colorimetric)
        /// </summary>
        public Scale2refFilterGen intent(Scale2refFilterGenIntent intent) => this.SetOption("intent", intent.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  color mapping intent (from 0 to 3) (default relative_colorimetric)
        /// </summary>
        public Scale2refFilterGen intent(int intent) => this.SetOptionRange("intent", intent, 0, 3);
        /// <summary>
        ///  set allowed swscale backends (default 0)
        /// </summary>
        public Scale2refFilterGen sws_backends(Scale2refFilterGenSws_backends sws_backends) => this.SetOption("sws_backends", sws_backends.ToFlagNames());
    }

    /// <summary>
    ///  set input YCbCr type (from -1 to 17) (default auto)
    /// </summary>
    public enum Scale2refFilterGenIn_color_matrix
    {
        /// <summary>
        /// auto            -1           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("auto")]
        auto = -1,
        /// <summary>
        /// bt601           5            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt601")]
        bt601 = 5,
        /// <summary>
        /// bt470           5            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt470")]
        bt470 = 5,
        /// <summary>
        /// smpte170m       5            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("smpte170m")]
        smpte170m = 5,
        /// <summary>
        /// bt470bg         5            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt470bg")]
        bt470bg = 5,
        /// <summary>
        /// bt709           1            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt709")]
        bt709 = 1,
        /// <summary>
        /// fcc             4            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("fcc")]
        fcc = 4,
        /// <summary>
        /// smpte240m       7            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("smpte240m")]
        smpte240m = 7,
        /// <summary>
        /// bt2020          9            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt2020")]
        bt2020 = 9,
        /// <summary>
        /// bt2020nc        9            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt2020nc")]
        bt2020nc = 9
    }

    /// <summary>
    ///  set output YCbCr type (from 0 to 17) (default 2)
    /// </summary>
    public enum Scale2refFilterGenOut_color_matrix
    {
        /// <summary>
        /// auto            -1           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("auto")]
        [Obsolete("ffmpeg lists this value but rejects it, it is out of the range 0 to 17 of out_color_matrix. Some older versions accept it. To use the default value, do not set the option.")]
        auto = -1,
        /// <summary>
        /// bt601           5            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt601")]
        bt601 = 5,
        /// <summary>
        /// bt470           5            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt470")]
        bt470 = 5,
        /// <summary>
        /// smpte170m       5            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("smpte170m")]
        smpte170m = 5,
        /// <summary>
        /// bt470bg         5            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt470bg")]
        bt470bg = 5,
        /// <summary>
        /// bt709           1            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt709")]
        bt709 = 1,
        /// <summary>
        /// fcc             4            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("fcc")]
        fcc = 4,
        /// <summary>
        /// smpte240m       7            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("smpte240m")]
        smpte240m = 7,
        /// <summary>
        /// bt2020          9            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt2020")]
        bt2020 = 9,
        /// <summary>
        /// bt2020nc        9            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt2020nc")]
        bt2020nc = 9
    }

    /// <summary>
    ///  set input color range (from 0 to 2) (default auto)
    /// </summary>
    public enum Scale2refFilterGenIn_range
    {
        /// <summary>
        /// auto            0            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("auto")]
        auto = 0,
        /// <summary>
        /// unknown         0            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("unknown")]
        unknown = 0,
        /// <summary>
        /// full            2            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("full")]
        full = 2,
        /// <summary>
        /// limited         1            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("limited")]
        limited = 1,
        /// <summary>
        /// jpeg            2            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("jpeg")]
        jpeg = 2,
        /// <summary>
        /// mpeg            1            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("mpeg")]
        mpeg = 1,
        /// <summary>
        /// tv              1            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("tv")]
        tv = 1,
        /// <summary>
        /// pc              2            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("pc")]
        pc = 2
    }

    /// <summary>
    ///  set output color range (from 0 to 2) (default auto)
    /// </summary>
    public enum Scale2refFilterGenOut_range
    {
        /// <summary>
        /// auto            0            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("auto")]
        auto = 0,
        /// <summary>
        /// unknown         0            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("unknown")]
        unknown = 0,
        /// <summary>
        /// full            2            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("full")]
        full = 2,
        /// <summary>
        /// limited         1            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("limited")]
        limited = 1,
        /// <summary>
        /// jpeg            2            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("jpeg")]
        jpeg = 2,
        /// <summary>
        /// mpeg            1            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("mpeg")]
        mpeg = 1,
        /// <summary>
        /// tv              1            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("tv")]
        tv = 1,
        /// <summary>
        /// pc              2            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("pc")]
        pc = 2
    }

    /// <summary>
    ///  set input chroma sample location (from 0 to 6) (default auto)
    /// </summary>
    public enum Scale2refFilterGenIn_chroma_loc
    {
        /// <summary>
        /// auto            0            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("auto")]
        auto = 0,
        /// <summary>
        /// unknown         0            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("unknown")]
        unknown = 0,
        /// <summary>
        /// left            1            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("left")]
        left = 1,
        /// <summary>
        /// center          2            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("center")]
        center = 2,
        /// <summary>
        /// topleft         3            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("topleft")]
        topleft = 3,
        /// <summary>
        /// top             4            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("top")]
        top = 4,
        /// <summary>
        /// bottomleft      5            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bottomleft")]
        bottomleft = 5,
        /// <summary>
        /// bottom          6            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bottom")]
        bottom = 6
    }

    /// <summary>
    ///  set output chroma sample location (from 0 to 6) (default auto)
    /// </summary>
    public enum Scale2refFilterGenOut_chroma_loc
    {
        /// <summary>
        /// auto            0            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("auto")]
        auto = 0,
        /// <summary>
        /// unknown         0            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("unknown")]
        unknown = 0,
        /// <summary>
        /// left            1            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("left")]
        left = 1,
        /// <summary>
        /// center          2            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("center")]
        center = 2,
        /// <summary>
        /// topleft         3            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("topleft")]
        topleft = 3,
        /// <summary>
        /// top             4            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("top")]
        top = 4,
        /// <summary>
        /// bottomleft      5            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bottomleft")]
        bottomleft = 5,
        /// <summary>
        /// bottom          6            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bottom")]
        bottom = 6
    }

    /// <summary>
    ///  set input primaries (from -1 to 22) (default auto)
    /// </summary>
    public enum Scale2refFilterGenIn_primaries
    {
        /// <summary>
        /// auto            -1           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("auto")]
        auto = -1,
        /// <summary>
        /// bt709           1            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt709")]
        bt709 = 1,
        /// <summary>
        /// bt470m          4            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt470m")]
        bt470m = 4,
        /// <summary>
        /// bt470bg         5            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt470bg")]
        bt470bg = 5,
        /// <summary>
        /// smpte170m       6            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("smpte170m")]
        smpte170m = 6,
        /// <summary>
        /// smpte240m       7            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("smpte240m")]
        smpte240m = 7,
        /// <summary>
        /// film            8            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("film")]
        film = 8,
        /// <summary>
        /// bt2020          9            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt2020")]
        bt2020 = 9,
        /// <summary>
        /// smpte428        10           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("smpte428")]
        smpte428 = 10,
        /// <summary>
        /// smpte431        11           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("smpte431")]
        smpte431 = 11,
        /// <summary>
        /// smpte432        12           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("smpte432")]
        smpte432 = 12,
        /// <summary>
        /// jedec-p22       22           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("jedec-p22")]
        jedec_p22 = 22,
        /// <summary>
        /// ebu3213         22           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("ebu3213")]
        ebu3213 = 22
    }

    /// <summary>
    ///  set output primaries (from -1 to 22) (default auto)
    /// </summary>
    public enum Scale2refFilterGenOut_primaries
    {
        /// <summary>
        /// auto            -1           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("auto")]
        auto = -1,
        /// <summary>
        /// bt709           1            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt709")]
        bt709 = 1,
        /// <summary>
        /// bt470m          4            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt470m")]
        bt470m = 4,
        /// <summary>
        /// bt470bg         5            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt470bg")]
        bt470bg = 5,
        /// <summary>
        /// smpte170m       6            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("smpte170m")]
        smpte170m = 6,
        /// <summary>
        /// smpte240m       7            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("smpte240m")]
        smpte240m = 7,
        /// <summary>
        /// film            8            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("film")]
        film = 8,
        /// <summary>
        /// bt2020          9            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt2020")]
        bt2020 = 9,
        /// <summary>
        /// smpte428        10           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("smpte428")]
        smpte428 = 10,
        /// <summary>
        /// smpte431        11           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("smpte431")]
        smpte431 = 11,
        /// <summary>
        /// smpte432        12           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("smpte432")]
        smpte432 = 12,
        /// <summary>
        /// jedec-p22       22           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("jedec-p22")]
        jedec_p22 = 22,
        /// <summary>
        /// ebu3213         22           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("ebu3213")]
        ebu3213 = 22
    }

    /// <summary>
    ///  set output color transfer (from -1 to 18) (default auto)
    /// </summary>
    public enum Scale2refFilterGenIn_transfer
    {
        /// <summary>
        /// auto            -1           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("auto")]
        auto = -1,
        /// <summary>
        /// bt709           1            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt709")]
        bt709 = 1,
        /// <summary>
        /// bt470m          4            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt470m")]
        bt470m = 4,
        /// <summary>
        /// gamma22         4            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("gamma22")]
        gamma22 = 4,
        /// <summary>
        /// bt470bg         5            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt470bg")]
        bt470bg = 5,
        /// <summary>
        /// gamma28         5            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("gamma28")]
        gamma28 = 5,
        /// <summary>
        /// smpte170m       6            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("smpte170m")]
        smpte170m = 6,
        /// <summary>
        /// smpte240m       7            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("smpte240m")]
        smpte240m = 7,
        /// <summary>
        /// linear          8            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("linear")]
        linear = 8,
        /// <summary>
        /// iec61966-2-1    13           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("iec61966-2-1")]
        iec61966_2_1 = 13,
        /// <summary>
        /// srgb            13           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("srgb")]
        srgb = 13,
        /// <summary>
        /// iec61966-2-4    11           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("iec61966-2-4")]
        iec61966_2_4 = 11,
        /// <summary>
        /// xvycc           11           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("xvycc")]
        xvycc = 11,
        /// <summary>
        /// bt1361e         12           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt1361e")]
        bt1361e = 12,
        /// <summary>
        /// bt2020-10       14           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt2020-10")]
        bt2020_10 = 14,
        /// <summary>
        /// bt2020-12       15           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt2020-12")]
        bt2020_12 = 15,
        /// <summary>
        /// smpte2084       16           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("smpte2084")]
        smpte2084 = 16,
        /// <summary>
        /// smpte428        17           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("smpte428")]
        smpte428 = 17,
        /// <summary>
        /// arib-std-b67    18           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("arib-std-b67")]
        arib_std_b67 = 18
    }

    /// <summary>
    ///  set output color transfer (from -1 to 18) (default auto)
    /// </summary>
    public enum Scale2refFilterGenOut_transfer
    {
        /// <summary>
        /// auto            -1           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("auto")]
        auto = -1,
        /// <summary>
        /// bt709           1            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt709")]
        bt709 = 1,
        /// <summary>
        /// bt470m          4            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt470m")]
        bt470m = 4,
        /// <summary>
        /// gamma22         4            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("gamma22")]
        gamma22 = 4,
        /// <summary>
        /// bt470bg         5            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt470bg")]
        bt470bg = 5,
        /// <summary>
        /// gamma28         5            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("gamma28")]
        gamma28 = 5,
        /// <summary>
        /// smpte170m       6            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("smpte170m")]
        smpte170m = 6,
        /// <summary>
        /// smpte240m       7            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("smpte240m")]
        smpte240m = 7,
        /// <summary>
        /// linear          8            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("linear")]
        linear = 8,
        /// <summary>
        /// iec61966-2-1    13           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("iec61966-2-1")]
        iec61966_2_1 = 13,
        /// <summary>
        /// srgb            13           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("srgb")]
        srgb = 13,
        /// <summary>
        /// iec61966-2-4    11           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("iec61966-2-4")]
        iec61966_2_4 = 11,
        /// <summary>
        /// xvycc           11           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("xvycc")]
        xvycc = 11,
        /// <summary>
        /// bt1361e         12           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt1361e")]
        bt1361e = 12,
        /// <summary>
        /// bt2020-10       14           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt2020-10")]
        bt2020_10 = 14,
        /// <summary>
        /// bt2020-12       15           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bt2020-12")]
        bt2020_12 = 15,
        /// <summary>
        /// smpte2084       16           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("smpte2084")]
        smpte2084 = 16,
        /// <summary>
        /// smpte428        17           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("smpte428")]
        smpte428 = 17,
        /// <summary>
        /// arib-std-b67    18           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("arib-std-b67")]
        arib_std_b67 = 18
    }

    /// <summary>
    ///  decrease or increase w/h if necessary to keep the original AR (from 0 to 2) (default disable)
    /// </summary>
    public enum Scale2refFilterGenForce_original_aspect_ratio
    {
        /// <summary>
        /// disable         0            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("disable")]
        disable = 0,
        /// <summary>
        /// decrease        1            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("decrease")]
        decrease = 1,
        /// <summary>
        /// increase        2            ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("increase")]
        increase = 2
    }

    /// <summary>
    ///  specify when to evaluate expressions (from 0 to 1) (default init)
    /// </summary>
    public enum Scale2refFilterGenEval
    {
        /// <summary>
        /// init            0            ..FV....... eval expressions once during initialization
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("init")]
        init = 0,
        /// <summary>
        /// frame           1            ..FV....... eval expressions during initialization and per-frame
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("frame")]
        frame = 1
    }

    /// <summary>
    ///  swscale flags (default bicubic)
    /// </summary>
    [Flags]
    public enum Scale2refFilterGenSws_flags
    {
        /// <summary>
        /// fast_bilinear                E..V....... fast bilinear
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("fast_bilinear")]
        fast_bilinear = 1,
        /// <summary>
        /// bilinear                     E..V....... bilinear
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bilinear")]
        bilinear = 2,
        /// <summary>
        /// bicubic                      E..V....... bicubic
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bicubic")]
        bicubic = 4,
        /// <summary>
        /// experimental                 E..V....... experimental
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("experimental")]
        experimental = 8,
        /// <summary>
        /// neighbor                     E..V....... nearest neighbor
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("neighbor")]
        neighbor = 16,
        /// <summary>
        /// area                         E..V....... averaging area
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("area")]
        area = 32,
        /// <summary>
        /// bicublin                     E..V....... luma bicubic, chroma bilinear
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bicublin")]
        bicublin = 64,
        /// <summary>
        /// gauss                        E..V....... gaussian approximation
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("gauss")]
        gauss = 128,
        /// <summary>
        /// sinc                         E..V....... sinc
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("sinc")]
        sinc = 256,
        /// <summary>
        /// lanczos                      E..V....... lanczos (sinc/sinc)
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("lanczos")]
        lanczos = 512,
        /// <summary>
        /// spline                       E..V....... natural bicubic spline
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("spline")]
        spline = 1024,
        /// <summary>
        /// print_info                   E..V....... print info
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("print_info")]
        print_info = 2048,
        /// <summary>
        /// accurate_rnd                 E..V....... accurate rounding
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("accurate_rnd")]
        accurate_rnd = 4096,
        /// <summary>
        /// full_chroma_int              E..V....... full chroma interpolation
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("full_chroma_int")]
        full_chroma_int = 8192,
        /// <summary>
        /// full_chroma_inp              E..V....... full chroma input
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("full_chroma_inp")]
        full_chroma_inp = 16384,
        /// <summary>
        /// bitexact                     E..V....... bit-exact mode
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bitexact")]
        bitexact = 32768,
        /// <summary>
        /// error_diffusion              E..V....... error diffusion dither
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("error_diffusion")]
        error_diffusion = 65536,
        /// <summary>
        /// unstable                     E..V....... allow experimental new code
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("unstable")]
        unstable = 131072,
        /// <summary>
        /// strict                       E..V....... require all metadata to be set
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("strict")]
        strict = 262144
    }

    /// <summary>
    ///  set scaling algorithm (from 0 to 8) (default auto)
    /// </summary>
    public enum Scale2refFilterGenScaler
    {
        /// <summary>
        /// auto            0            E..V....... automatic selection
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("auto")]
        auto = 0,
        /// <summary>
        /// bilinear        1            E..V....... bilinear filtering
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bilinear")]
        bilinear = 1,
        /// <summary>
        /// bicubic         2            E..V....... 2-tap cubic B-spline
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bicubic")]
        bicubic = 2,
        /// <summary>
        /// point           3            E..V....... point sampling
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("point")]
        point = 3,
        /// <summary>
        /// neighbor        3            E..V....... nearest neighbor
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("neighbor")]
        neighbor = 3,
        /// <summary>
        /// area            4            E..V....... area averaging
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("area")]
        area = 4,
        /// <summary>
        /// gaussian        5            E..V....... 2-tap gaussian approximation
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("gaussian")]
        gaussian = 5,
        /// <summary>
        /// sinc            6            E..V....... unwindowed sinc
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("sinc")]
        sinc = 6,
        /// <summary>
        /// lanczos         7            E..V....... 3-tap sinc/sinc
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("lanczos")]
        lanczos = 7,
        /// <summary>
        /// spline          8            E..V....... 2-tap cubic BC spline
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("spline")]
        spline = 8
    }

    /// <summary>
    ///  set subsampling algorithm (from 0 to 8) (default auto)
    /// </summary>
    public enum Scale2refFilterGenScaler_sub
    {
        /// <summary>
        /// auto            0            E..V....... automatic selection
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("auto")]
        auto = 0,
        /// <summary>
        /// bilinear        1            E..V....... bilinear filtering
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bilinear")]
        bilinear = 1,
        /// <summary>
        /// bicubic         2            E..V....... 2-tap cubic B-spline
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bicubic")]
        bicubic = 2,
        /// <summary>
        /// point           3            E..V....... point sampling
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("point")]
        point = 3,
        /// <summary>
        /// neighbor        3            E..V....... nearest neighbor
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("neighbor")]
        neighbor = 3,
        /// <summary>
        /// area            4            E..V....... area averaging
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("area")]
        area = 4,
        /// <summary>
        /// gaussian        5            E..V....... 2-tap gaussian approximation
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("gaussian")]
        gaussian = 5,
        /// <summary>
        /// sinc            6            E..V....... unwindowed sinc
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("sinc")]
        sinc = 6,
        /// <summary>
        /// lanczos         7            E..V....... 3-tap sinc/sinc
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("lanczos")]
        lanczos = 7,
        /// <summary>
        /// spline          8            E..V....... 2-tap cubic BC spline
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("spline")]
        spline = 8
    }

    /// <summary>
    ///  set dithering algorithm (from 0 to 5) (default auto)
    /// </summary>
    public enum Scale2refFilterGenSws_dither
    {
        /// <summary>
        /// auto            1            E..V....... automatic selection
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("auto")]
        auto = 1,
        /// <summary>
        /// none            0            E..V....... no dithering
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("none")]
        none = 0,
        /// <summary>
        /// bayer           2            E..V....... ordered matrix dither
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("bayer")]
        bayer = 2,
        /// <summary>
        /// ed              3            E..V....... full error diffusion
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("ed")]
        ed = 3,
        /// <summary>
        /// a_dither        4            E..V....... arithmetic addition dither
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("a_dither")]
        a_dither = 4,
        /// <summary>
        /// x_dither        5            E..V....... arithmetic xor dither
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("x_dither")]
        x_dither = 5
    }

    /// <summary>
    ///  mode for alpha -&gt; non alpha (from 0 to 2) (default none)
    /// </summary>
    public enum Scale2refFilterGenAlphablend
    {
        /// <summary>
        /// none            0            E..V....... ignore alpha
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("none")]
        none = 0,
        /// <summary>
        /// uniform_color   1            E..V....... blend onto a uniform color
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("uniform_color")]
        uniform_color = 1,
        /// <summary>
        /// checkerboard    2            E..V....... blend onto a checkerboard
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("checkerboard")]
        checkerboard = 2
    }

    /// <summary>
    ///  number of threads (from 0 to INT_MAX) (default 1)
    /// </summary>
    public enum Scale2refFilterGenThreads
    {
        /// <summary>
        /// auto            0            E..V....... automatic selection
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("auto")]
        auto = 0
    }

    /// <summary>
    ///  color mapping intent (from 0 to 3) (default relative_colorimetric)
    /// </summary>
    public enum Scale2refFilterGenIntent
    {
        /// <summary>
        /// perceptual      0            E..V....... perceptual tone mapping
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("perceptual")]
        perceptual = 0,
        /// <summary>
        /// relative_colorimetric 1            E..V....... relative colorimetric clipping
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("relative_colorimetric")]
        relative_colorimetric = 1,
        /// <summary>
        /// saturation      2            E..V....... saturation mapping
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("saturation")]
        saturation = 2,
        /// <summary>
        /// absolute_colorimetric 3            E..V....... absolute colorimetric clipping
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("absolute_colorimetric")]
        absolute_colorimetric = 3
    }

    /// <summary>
    ///  set allowed swscale backends (default 0)
    /// </summary>
    [Flags]
    public enum Scale2refFilterGenSws_backends
    {
        /// <summary>
        /// auto                         E..V....... automatic selection
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("auto")]
        auto = 1,
        /// <summary>
        /// stable                       E..V....... All stable backends
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("stable")]
        stable = 2,
        /// <summary>
        /// unstable                     E..V....... All unstable backends
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("unstable")]
        unstable = 4,
        /// <summary>
        /// all                          E..V....... All available backends
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("all")]
        all = 8,
        /// <summary>
        /// legacy                       E..V....... legacy swscale code
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("legacy")]
        legacy = 16,
        /// <summary>
        /// c                            E..V....... template-based reference code
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("c")]
        c = 32,
        /// <summary>
        /// memcpy                       E..V....... fast path using libc memcpy
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("memcpy")]
        memcpy = 64,
        /// <summary>
        /// x86                          E..V....... x86 SIMD kernels
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("x86")]
        x86 = 128,
        /// <summary>
        /// aarch64                      E..V....... AArch64 NEON kernels
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("aarch64")]
        aarch64 = 256,
        /// <summary>
        /// spirv                        E..V....... Vulkan SPIR-V backend
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("spirv")]
        spirv = 512
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Scale the input video size and/or convert the image format to the given reference.
        /// </summary>
        public static Scale2refFilterGen Scale2refFilterGen(this ImageMap input0, ImageMap input1) => new Scale2refFilterGen(input0, input1);
    }
}