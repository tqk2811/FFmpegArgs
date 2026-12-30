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
        /// Only http(s) gets the escapes that <see cref="Uri"/> adds: other protocols of ffmpeg (concat, tee, async, rtmp...) do not decode them.<br></br>
        /// A file url is written as a path, because the file protocol of ffmpeg does not decode percent escapes.
        /// For a pattern such as img-%03d.png give the path itself, in a file:// url "%03" is an escape.
        /// </summary>
        protected static string GetUrlArg(Uri url)
        {
            if (url is null) throw new ArgumentNullException(nameof(url));
            if (!url.IsAbsoluteUri) return url.OriginalString;
            if (url.IsFile) return url.LocalPath;
            return url.Scheme == Uri.UriSchemeHttp || url.Scheme == Uri.UriSchemeHttps ? url.AbsoluteUri : url.OriginalString;
        }
    }
}
