namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. sendcmd           V-&gt;V       Send commands to filters.
    /// </summary>
    public class SendcmdFilterGen : ImageToImageFilter
    {
        internal SendcmdFilterGen(ImageMap input) : base("sendcmd", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set commands
        /// </summary>
        public SendcmdFilterGen commands(String commands) => this.SetOption("commands", commands.ToString());
        /// <summary>
        ///  set commands file
        /// </summary>
        public SendcmdFilterGen filename(String filename) => this.SetOption("filename", filename.ToString());
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Send commands to filters.
        /// </summary>
        public static SendcmdFilterGen SendcmdFilterGen(this ImageMap input0) => new SendcmdFilterGen(input0);
    }
}