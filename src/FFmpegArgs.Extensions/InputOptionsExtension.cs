using System.Text.RegularExpressions;

namespace FFmpegArgs
{
    /// <summary>
    /// Options for reading an input: probing, demuxer and network<br></br>
    /// https://ffmpeg.org/ffmpeg-formats.html#Format-Options<br></br>
    /// https://ffmpeg.org/ffmpeg-protocols.html#http
    /// </summary>
    public static class InputOptionsExtension
    {
        /// <summary>
        /// -thread_queue_size<br></br>
        /// Set how many packets are read ahead from the input. Raise it for live sources (devices, pipes, streams) when ffmpeg warns that the thread message queue blocks.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="input">The input</param>
        /// <param name="size">The number of packets</param>
        /// <returns></returns>
        /// <exception cref="InvalidRangeException"></exception>
        public static T ThreadQueueSize<T>(this T input, int size) where T : BaseInput
            => input.SetOptionRange("-thread_queue_size", size, 1, int.MaxValue);

        /// <summary>
        /// -probesize<br></br>
        /// Set how many bytes ffmpeg reads to find the streams of the input. Raise it when streams are missing, lower it to start faster. The default is 5000000.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="input">The input</param>
        /// <param name="bytes">The number of bytes, at least 32</param>
        /// <returns></returns>
        /// <exception cref="InvalidRangeException"></exception>
        public static T Probesize<T>(this T input, long bytes) where T : BaseInput
            => input.SetOptionRange("-probesize", bytes, 32, long.MaxValue);

        /// <summary>
        /// -analyzeduration<br></br>
        /// Set how much of the input ffmpeg reads to find its streams, written in microseconds. 0 is the default of ffmpeg: it depends on the format.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="input">The input</param>
        /// <param name="duration">The duration</param>
        /// <returns></returns>
        /// <exception cref="InvalidRangeException"></exception>
        public static T AnalyzeDuration<T>(this T input, TimeSpan duration) where T : BaseInput
            => input.SetOptionRange("-analyzeduration", duration.Ticks / (TimeSpan.TicksPerMillisecond / 1000), 0, long.MaxValue);

        /// <summary>
        /// -fflags<br></br>
        /// Turn on flags of the demuxer, ex: <c>-fflags +genpts+igndts</c>. The other flags keep the default of ffmpeg.<br></br>
        /// A call replaces the flags of the call before it: combine them with |.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="input">The input</param>
        /// <param name="flags">One or more flags</param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static T Fflags<T>(this T input, Fflags flags) where T : BaseInput
            => input.SetOption("-fflags", $"+{flags.ToFlagNames()}");

        /// <summary>
        /// -user_agent<br></br>
        /// Set the User-Agent that ffmpeg sends. Only for http, https and rtsp: ffmpeg fails with "Option not found" on other inputs.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="input">The input</param>
        /// <param name="userAgent">The user agent</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        public static T UserAgent<T>(this T input, string userAgent) where T : BaseInput
        {
            if (userAgent is not null && HasLineBreak(userAgent)) throw new ArgumentException("The user agent cannot contain a line break", nameof(userAgent));
            return input.SetOption("-user_agent", userAgent!);
        }

        /// <summary>
        /// -headers<br></br>
        /// Send more HTTP headers. A call replaces the headers of the call before it.<br></br>
        /// Only for http and https: ffmpeg fails with "Option not found" on other inputs.<br></br>
        /// The headers are visible in the command line of the process, also secrets such as Authorization.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="input">The input</param>
        /// <param name="headers">The headers, each as <c>Name: value</c> without a line break</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        public static T Headers<T>(this T input, params string[] headers) where T : BaseInput
        {
            if (headers is null) throw new ArgumentNullException(nameof(headers));
            if (headers.Length == 0) throw new ArgumentException("Set one or more headers", nameof(headers));
            foreach (string header in headers)
            {
                if (header is null) throw new ArgumentNullException(nameof(headers));
                // the values may be secret, do not write them in the messages
                if (HasLineBreak(header)) throw new ArgumentException("A header cannot contain a line break", nameof(headers));
                if (header.IndexOf(":", StringComparison.Ordinal) <= 0) throw new ArgumentException("A header is written as \"Name: value\"", nameof(headers));
            }
            return input.SetOption("-headers", string.Concat(headers.Select(x => x + "\r\n")));
        }

        /// <summary>
        /// -reconnect<br></br>
        /// Connect again when the connection is lost before the end of the file.<br></br>
        /// Only for http and https: ffmpeg fails with "Option not found" on other inputs.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="input">The input</param>
        /// <param name="enable">true: on</param>
        /// <returns></returns>
        public static T Reconnect<T>(this T input, bool enable = true) where T : BaseInput
            => input.SetOption("-reconnect", enable ? "1" : "0");

        /// <summary>
        /// -reconnect_at_eof<br></br>
        /// Connect again at the end of the file too, for endless live streams. A normal file is then read again and again.<br></br>
        /// Only for http and https: ffmpeg fails with "Option not found" on other inputs.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="input">The input</param>
        /// <param name="enable">true: on</param>
        /// <returns></returns>
        public static T ReconnectAtEof<T>(this T input, bool enable = true) where T : BaseInput
            => input.SetOption("-reconnect_at_eof", enable ? "1" : "0");

        /// <summary>
        /// -reconnect_streamed<br></br>
        /// Let <see cref="Reconnect{T}(T, bool)"/> work on streams that cannot seek too, such as live streams.<br></br>
        /// Only for http and https: ffmpeg fails with "Option not found" on other inputs.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="input">The input</param>
        /// <param name="enable">true: on</param>
        /// <returns></returns>
        public static T ReconnectStreamed<T>(this T input, bool enable = true) where T : BaseInput
            => input.SetOption("-reconnect_streamed", enable ? "1" : "0");

        /// <summary>
        /// -reconnect_on_network_error<br></br>
        /// Connect again when the connection fails with a tcp or tls error.<br></br>
        /// Only for http and https: ffmpeg fails with "Option not found" on other inputs.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="input">The input</param>
        /// <param name="enable">true: on</param>
        /// <returns></returns>
        public static T ReconnectOnNetworkError<T>(this T input, bool enable = true) where T : BaseInput
            => input.SetOption("-reconnect_on_network_error", enable ? "1" : "0");

        /// <summary>
        /// -reconnect_on_http_error<br></br>
        /// Connect again when the server answers with one of these errors, ex: <c>-reconnect_on_http_error 429,5xx</c><br></br>
        /// Only for http and https: ffmpeg fails with "Option not found" on other inputs.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="input">The input</param>
        /// <param name="statusCodes">Numbers from 400 to 599, <c>4xx</c> or <c>5xx</c></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        public static T ReconnectOnHttpError<T>(this T input, params string[] statusCodes) where T : BaseInput
        {
            if (statusCodes is null) throw new ArgumentNullException(nameof(statusCodes));
            if (statusCodes.Length == 0 || statusCodes.Any(x => x is null || !_httpError.IsMatch(x)))
                throw new ArgumentException("A status code is a number from 400 to 599, 4xx or 5xx", nameof(statusCodes));
            return input.SetOption("-reconnect_on_http_error", string.Join(",", statusCodes));
        }

        /// <summary>
        /// -reconnect_delay_max<br></br>
        /// Give up when the wait before the next try would be longer. The wait doubles with each try. The default is 120 seconds.<br></br>
        /// Only for http and https: ffmpeg fails with "Option not found" on other inputs.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="input">The input</param>
        /// <param name="seconds">The seconds, 0 to 4294</param>
        /// <returns></returns>
        /// <exception cref="InvalidRangeException"></exception>
        public static T ReconnectDelayMax<T>(this T input, int seconds) where T : BaseInput
            => input.SetOptionRange("-reconnect_delay_max", seconds, 0, MaxReconnectDelay);

        /// <summary>
        /// -reconnect_max_retries<br></br>
        /// Set how many times ffmpeg tries to connect again.<br></br>
        /// Only for http and https: ffmpeg fails with "Option not found" on other inputs.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="input">The input</param>
        /// <param name="retries">The number of tries, -1 (the default) for no limit</param>
        /// <returns></returns>
        /// <exception cref="InvalidRangeException"></exception>
        public static T ReconnectMaxRetries<T>(this T input, int retries) where T : BaseInput
            => input.SetOptionRange("-reconnect_max_retries", retries, -1, int.MaxValue);

        /// <summary>
        /// -reconnect_delay_total_max<br></br>
        /// Give up when all waits together would be longer. The default is 256 seconds.<br></br>
        /// Only for http and https: ffmpeg fails with "Option not found" on other inputs.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="input">The input</param>
        /// <param name="seconds">The seconds, 0 to 4294</param>
        /// <returns></returns>
        /// <exception cref="InvalidRangeException"></exception>
        public static T ReconnectDelayTotalMax<T>(this T input, int seconds) where T : BaseInput
            => input.SetOptionRange("-reconnect_delay_total_max", seconds, 0, MaxReconnectDelay);

        /// <summary>
        /// -rtsp_transport<br></br>
        /// Set the transport protocols of the rtsp input, ex: <c>-rtsp_transport tcp</c> when udp loses packets.<br></br>
        /// Only for rtsp: ffmpeg fails with "Option not found" on other inputs.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="input">The input</param>
        /// <param name="transport">One or more protocols</param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static T RtspTransport<T>(this T input, RtspTransport transport) where T : BaseInput
            => input.SetOption("-rtsp_transport", transport.ToFlagNames());

        const int MaxReconnectDelay = 4294;

        // \z: $ also matches before a line break at the end
        static readonly Regex _httpError = new Regex(@"^[45]([0-9]{2}|xx)\z");

        static bool HasLineBreak(string value) => value.IndexOfAny(new[] { '\r', '\n' }) >= 0;
    }
}
