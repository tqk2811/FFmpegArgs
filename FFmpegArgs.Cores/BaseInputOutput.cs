namespace FFmpegArgs.Cores
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class BaseInputOutput : BaseArgsOptionFlag
    {
        /// <summary>
        /// Pipe for input/output
        /// </summary>
        public virtual Stream? PipeStream { get; }

        public abstract IEnumerable<string> GetAVStreamArgs();

        /// <summary>
        /// The text of <paramref name="url"/> for ffmpeg. <see cref="Uri.ToString"/> must not be used, it undoes percent escapes.<br></br>
        /// A file url is written as a path, because the file protocol of ffmpeg does not decode percent escapes.
        /// </summary>
        protected static string GetUrlArg(Uri url)
        {
            if (url is null) throw new ArgumentNullException(nameof(url));
            if (!url.IsAbsoluteUri) return url.OriginalString;
            return url.IsFile ? url.LocalPath : url.AbsoluteUri;
        }
    }
}
