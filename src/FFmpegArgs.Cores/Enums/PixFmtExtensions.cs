namespace FFmpegArgs.Cores.Enums
{
    /// <summary>
    /// Extensions for <see cref="PixFmt"/>
    /// </summary>
    public static class PixFmtExtensions
    {
        /// <summary>
        /// The name of the pixel format in ffmpeg. It is the name of the enum member, without the '_' that C# needs before a digit.
        /// </summary>
        /// <param name="pixFmt"></param>
        /// <returns></returns>
        public static string ToFFmpegName(this PixFmt pixFmt) => pixFmt.ToString().TrimStart('_');
    }
}
