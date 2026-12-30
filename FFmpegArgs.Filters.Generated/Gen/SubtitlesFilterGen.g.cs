namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. subtitles         V-&gt;V       Render text subtitles onto input video using the libass library.
    /// </summary>
    public class SubtitlesFilterGen : ImageToImageFilter
    {
        internal SubtitlesFilterGen(ImageMap input) : base("subtitles", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set the filename of file to read
        /// </summary>
        public SubtitlesFilterGen filename(String filename) => this.SetOption("filename", filename.ToString());
        /// <summary>
        ///  set the size of the original video (used to scale fonts)
        /// </summary>
        public SubtitlesFilterGen original_size(Size original_size) => this.SetOption("original_size", $"{original_size.Width}x{original_size.Height}");
        /// <summary>
        ///  set the directory containing the fonts to read
        /// </summary>
        public SubtitlesFilterGen fontsdir(String fontsdir) => this.SetOption("fontsdir", fontsdir.ToString());
        /// <summary>
        ///  enable processing of alpha channel (default false)
        /// </summary>
        public SubtitlesFilterGen alpha(bool alpha) => this.SetOption("alpha", alpha.ToFFmpegFlag());
        /// <summary>
        ///  set input character encoding
        /// </summary>
        public SubtitlesFilterGen charenc(String charenc) => this.SetOption("charenc", charenc.ToString());
        /// <summary>
        ///  set stream index (from -1 to INT_MAX) (default -1)
        /// </summary>
        public SubtitlesFilterGen stream_index(int stream_index) => this.SetOptionRange("stream_index", stream_index, -1, INT_MAX);
        /// <summary>
        ///  set stream index (from -1 to INT_MAX) (default -1)
        /// </summary>
        public SubtitlesFilterGen si(int si) => this.SetOptionRange("si", si, -1, INT_MAX);
        /// <summary>
        ///  force subtitle style
        /// </summary>
        public SubtitlesFilterGen force_style(String force_style) => this.SetOption("force_style", force_style.ToString());
        /// <summary>
        ///  break lines according to the Unicode Line Breaking Algorithm (default auto)
        /// </summary>
        public SubtitlesFilterGen wrap_unicode(bool wrap_unicode) => this.SetOption("wrap_unicode", wrap_unicode.ToFFmpegFlag());
        /// <summary>
        ///  set shaping engine (from -1 to 1) (default auto)
        /// </summary>
        public SubtitlesFilterGen shaping(SubtitlesFilterGenShaping shaping) => this.SetOption("shaping", shaping.GetEnumAttribute<NameAttribute>().Name);
        /// <summary>
        ///  set shaping engine (from -1 to 1) (default auto)
        /// </summary>
        public SubtitlesFilterGen shaping(int shaping) => this.SetOptionRange("shaping", shaping, -1, 1);
    }

    /// <summary>
    ///  set shaping engine (from -1 to 1) (default auto)
    /// </summary>
    public enum SubtitlesFilterGenShaping
    {
        /// <summary>
        /// auto            -1           ..FV.......
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("auto")]
        auto = -1,
        /// <summary>
        /// simple          0            ..FV....... simple shaping
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("simple")]
        simple = 0,
        /// <summary>
        /// complex         1            ..FV....... complex shaping
        /// </summary>
        [FFmpegArgs.Cores.Attributes.NameAttribute("complex")]
        complex = 1
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Render text subtitles onto input video using the libass library.
        /// </summary>
        public static SubtitlesFilterGen SubtitlesFilterGen(this ImageMap input0) => new SubtitlesFilterGen(input0);
    }
}