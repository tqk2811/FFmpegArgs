namespace FFmpegArgs
{
    /// <summary>
    /// Options of one output stream<br></br>
    /// https://ffmpeg.org/ffmpeg.html#Main-options
    /// </summary>
    public static class OutputStreamOptionsExtension
    {
        /// <summary>
        /// -frames<br></br>
        /// Set the number of frames to write of the stream, ex: <c>-frames:v:0 1</c><br></br>
        /// The whole output ends when one of its streams has its number of frames.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="stream">The output stream</param>
        /// <param name="count">The number of frames</param>
        /// <returns></returns>
        /// <exception cref="InvalidRangeException"></exception>
        public static T Frames<T>(this T stream, long count) where T : OutputAVStream // (output,per-stream)
            => stream.SetOptionRange("-frames", count, 0, OutputOptionsExtension.MaxFrames);

        /// <summary>
        /// -tag<br></br>
        /// Force the tag (fourcc) of the stream, ex: <c>-tag:v:0 hvc1</c> for HEVC in mp4 on Apple devices
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="stream">The output stream</param>
        /// <param name="tag">Four characters such as <c>hvc1</c>, or a number such as <c>0x31637668</c>. ffmpeg ignores what follows the fourth character.</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static T Tag<T>(this T stream, string tag) where T : OutputAVStream // (output,per-stream)
            => stream.SetOption("-tag", tag);

        /// <summary>
        /// -metadata:s<br></br>
        /// Set a metadata entry of the stream, such as language or title. May be called many times; the last value of a key wins.<br></br>
        /// Which keys are kept depends on the format of the output.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="stream">The output stream</param>
        /// <param name="key">The name of the entry, without =</param>
        /// <param name="value">The value. An empty value deletes the entry.</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        public static T Metadata<T>(this T stream, string key, string value) where T : OutputAVStream // (output,per-stream)
            => stream.AddOption("-metadata:s", MetadataEntry.Create(key, value));

        /// <summary>
        /// -map_metadata:s<br></br>
        /// Copy the metadata of an input stream to the stream, ex: <c>-map_metadata:s:a:0 1:s:a:0</c>.<br></br>
        /// ffmpeg then no longer copies the metadata of the other streams of the output by itself: call it for each stream that needs it.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="stream">The output stream</param>
        /// <param name="source">The map of the input stream. Not an optional one: ffmpeg fails when the stream is missing.</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public static T MapMetadata<T>(this T stream, BaseMap source) where T : OutputAVStream // (output,per-stream)
        {
            if (stream is null) throw new ArgumentNullException(nameof(stream));
            if (source is null) throw new ArgumentNullException(nameof(source));
            if (!source.IsInput || source.IndexOfInput < 0) throw new ArgumentException("The map must come from an input, not from a filter", nameof(source));
            if (source.IsOptional) throw new ArgumentException("The map must not be optional, ffmpeg fails when the stream of -map_metadata is missing", nameof(source));
            if (source.FilterGraph != stream.BaseMap.FilterGraph) throw new InvalidOperationException("The stream and the map are not of the same FFmpegArg");
            string name = source.MapName;// 0:a:0
            int separator = name.IndexOf(":", StringComparison.Ordinal);
            return stream.SetOption("-map_metadata:s", $"{name.Substring(0, separator)}:s{name.Substring(separator)}");
        }

        /// <summary>
        /// -map_metadata:s<br></br>
        /// Copy metadata to the stream from any place of an input, or nothing.<br></br>
        /// ffmpeg then no longer copies the metadata of the other streams of the output by itself: call it for each stream that needs it.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="stream">The output stream</param>
        /// <param name="source">The input and the place in it: <c>0:g</c> file (the file of the output then gets no metadata by itself either), <c>0:s:a:0</c> first audio stream, <c>0:c:0</c> first chapter, or <c>-1</c> for no metadata</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static T MapMetadata<T>(this T stream, string source) where T : OutputAVStream // (output,per-stream)
            => stream.SetOption("-map_metadata:s", source);

        /// <summary>
        /// -disposition<br></br>
        /// Set the role of the stream, ex: <c>-disposition:s:0 default+forced</c>. It replaces the one that ffmpeg copies from the input.<br></br>
        /// Without it on any stream, ffmpeg marks the first of several streams of a type as default if no input stream is.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="stream">The output stream</param>
        /// <param name="disposition">One or more values, or none</param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static T Disposition<T>(this T stream, Disposition disposition) where T : OutputAVStream // (output,per-stream)
            => stream.SetOption("-disposition", disposition == Cores.Enums.Disposition.none ? "0" : disposition.ToFlagNames());

        /// <summary>
        /// -bsf<br></br>
        /// Set the bitstream filters of the stream, ex: <c>-bsf:v:0 h264_mp4toannexb,h264_metadata=aud=insert</c><br></br>
        /// They change the encoded packets, so they work with stream copy too. <c>ffmpeg -bsfs</c> lists them.<br></br>
        /// A call replaces the filters of the call before it.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="stream">The output stream</param>
        /// <param name="filters">The filters in order, each as <c>name</c> or <c>name=option=value:option=value</c>. Escape a comma inside a value with a backslash.</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        public static T Bsf<T>(this T stream, params string[] filters) where T : OutputAVStream // (output,per-stream)
        {
            if (filters is null) throw new ArgumentNullException(nameof(filters));
            if (filters.Length == 0 || filters.Any(string.IsNullOrWhiteSpace)) throw new ArgumentException("Set one or more bitstream filters", nameof(filters));
            return stream.SetOption("-bsf", string.Join(",", filters));
        }

        /// <summary>
        /// -force_key_frames<br></br>
        /// Force key frames at the given times, ex: <c>-force_key_frames:v:0 0,2.5,5</c>. Each time gives a key frame at the first frame from then on.<br></br>
        /// Needs an encoder, it does nothing with stream copy.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="stream">The output stream</param>
        /// <param name="times">The times in the output</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="InvalidRangeException"></exception>
        public static T ForceKeyFrames<T>(this T stream, params TimeSpan[] times) where T : ImageOutputAVStream // (output,per-stream)
        {
            if (times is null) throw new ArgumentNullException(nameof(times));
            if (times.Length == 0) throw new ArgumentException("Set one or more times", nameof(times));
            if (times.Any(x => x < TimeSpan.Zero)) throw new InvalidRangeException("Range Required: 0 <= -force_key_frames");
            return stream.SetOption("-force_key_frames", string.Join(",", times.Select(
                x => ((decimal)x.Ticks / TimeSpan.TicksPerSecond).ToString("0.######", CultureInfo.InvariantCulture))));
        }

        /// <summary>
        /// -force_key_frames expr:<br></br>
        /// Force a key frame at each frame where the expression is not 0, ex: <c>gte(t,n_forced*2)</c> for one every 2 seconds.<br></br>
        /// Constants: n (frame number), n_forced (number of forced key frames), prev_forced_n, prev_forced_t (NAN before the first one), t (time of the frame).<br></br>
        /// Needs an encoder, it does nothing with stream copy.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="stream">The output stream</param>
        /// <param name="expression">The expression, without <c>expr:</c> and without escaping</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static T ForceKeyFramesExpr<T>(this T stream, string expression) where T : ImageOutputAVStream // (output,per-stream)
        {
            if (string.IsNullOrEmpty(expression)) throw new ArgumentNullException(nameof(expression));
            return stream.SetOption("-force_key_frames", $"expr:{expression}");
        }

        /// <summary>
        /// ffmpeg multiplies the quality by 118 (FF_QP2LAMBDA) and keeps it as int, a larger one overflows without an error
        /// </summary>
        internal const double MaxQscale = int.MaxValue / 118;
    }
}
