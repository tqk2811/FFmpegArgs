using FFmpegArgs.Cores;

namespace FFmpegArgs
{
    /// <summary>
    /// Subtitle options.<br></br>
    /// https://ffmpeg.org/ffmpeg.html#Subtitle-options<br></br>
    /// https://ffmpeg.org/ffmpeg.html#Advanced-Subtitle-options<br></br>
    /// These methods set an option for all subtitle streams of an input or output. For one stream, use the methods of
    /// <see cref="SubtitleOutputAVStream"/> or <see cref="SubtitleInputAVStream"/>,
    /// such as <c>output.SubtitleStreams.First().Codec("mov_text")</c>.<br></br>
    /// Burn-in (rendering subtitles onto video) is handled by the <c>subtitles</c> / <c>ass</c> video filters.
    /// </summary>
    public static class SubtitleAVStreamOptionsExtension
    {
        /// <summary>
        /// -map 0:s?<br></br>
        /// Map all subtitle streams of the input of <paramref name="video"/>, without knowing how many it has.
        /// An input without subtitles is not an error.<br></br>
        /// They come after the streams given to the constructor of the output and are not in <see cref="ISubtitleOutput.SubtitleStreams"/>:
        /// set their codec with <see cref="Scodec{T}(T, string)"/> or <see cref="CopySubtitle{T}(T)"/>.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="output"></param>
        /// <param name="video">The maps of the input, as returned when it was added</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"><paramref name="video"/> is not made of the maps of one input</exception>
        /// <exception cref="InvalidOperationException">The output belongs to another FFmpegArg, or already has subtitles of this input</exception>
        public static T MapAllSubtitles<T>(this T output, VideoMap video) where T : BaseOutput, ISubtitleOutput
        {
            if (output == null) throw new ArgumentNullException(nameof(output));
            if (video == null) throw new ArgumentNullException(nameof(video));
            List<int> indexes = video.ImageMaps.Concat<BaseMap>(video.AudioMaps).Concat(video.SubtitleMaps)
                .Select(x => x.IndexOfInput).Distinct().ToList();
            // -1: the map comes from a filter
            if (indexes.Count != 1 || indexes[0] < 0) throw new ArgumentException("The maps must come from one input", nameof(video));
            if (video.ImageMaps.Concat<BaseMap>(video.AudioMaps).Concat(video.SubtitleMaps).First().FilterGraph != output.FilterGraph)
                throw new InvalidOperationException("The output and the input are not of the same FFmpegArg");

            string map = FormattableString.Invariant($"{indexes[0]}:s?");
            if (output.SubtitleMaps.Any(x => x.IndexOfInput == indexes[0]) || output.RepeatedOptions.Any(x => x.Key == "-map" && x.Value == map))
                throw new InvalidOperationException("The output already has subtitles of this input, they would be written twice");
            return output.AddOption("-map", map);
        }

        /// <summary>
        /// -c:s &lt;codec&gt;<br></br>
        /// Select the subtitle encoder for the output (e.g. <c>mov_text</c>, <c>srt</c>, <c>ass</c>,
        /// <c>webvtt</c>, <c>dvdsub</c>). Applies to all subtitle streams of the output, except those with their own
        /// <see cref="CodecOptionsExtension.Codec{T}(T, string)"/>.<br></br>
        /// Does not add any subtitle stream: give the subtitle maps to the constructor of the output, or use
        /// <see cref="MapAllSubtitles{T}(T, VideoMap)"/>. Subtitles which are not mapped
        /// are dropped without an error, because the maps of the other streams turn off the automatic stream selection of ffmpeg.
        /// </summary>
        public static T Scodec<T>(this T t, string codec) where T : BaseOutput
            => t.SetOption("-c:s", codec);

        /// <summary>
        /// -c:s copy<br></br>
        /// Copy subtitle streams to the output without re-encoding.<br></br>
        /// The subtitle streams must be mapped, see <see cref="Scodec{T}(T, string)"/>.
        /// </summary>
        public static T CopySubtitle<T>(this T t) where T : BaseOutput
            => t.SetOption("-c:s", "copy");

        /// <summary>
        /// -sub_charenc &lt;encoding&gt;<br></br>
        /// Set the character encoding of all text subtitles of the input (only useful when it is not UTF-8,
        /// e.g. <c>CP1252</c>, <c>Windows-1256</c>). It is used when the subtitles are decoded, not when they are copied.
        /// </summary>
        public static T SubCharenc<T>(this T t, string charenc) where T : BaseInput
            => t.SetOption("-sub_charenc", charenc);
    }
}
