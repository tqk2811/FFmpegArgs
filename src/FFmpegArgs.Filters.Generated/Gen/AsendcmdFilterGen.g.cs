namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// .. asendcmd          A-&gt;A       Send commands to filters.
    /// </summary>
    public class AsendcmdFilterGen : AudioToAudioFilter
    {
        internal AsendcmdFilterGen(AudioMap input) : base("asendcmd", input)
        {
            AddMapOut();
        }

        /// <summary>
        ///  set commands
        /// </summary>
        public AsendcmdFilterGen commands(String commands) => this.SetOption("commands", commands.ToString());
        /// <summary>
        ///  set commands file
        /// </summary>
        public AsendcmdFilterGen filename(String filename) => this.SetOption("filename", filename.ToString());
    }

    public static partial class FilterGeneratedExtensions
    {
        /// <summary>
        /// Send commands to filters.
        /// </summary>
        public static AsendcmdFilterGen AsendcmdFilterGen(this AudioMap input0) => new AsendcmdFilterGen(input0);
    }
}