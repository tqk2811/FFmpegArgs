using System.Text;

namespace FFmpegArgs.Codec
{
    /// <summary>
    /// Joins key/value pairs into one option value.
    /// </summary>
    internal static class CodecParams
    {
        /// <summary>
        /// Text of a <c>&lt;dictionary&gt;</c> option such as <c>-x264-params</c>. ffmpeg splits it with
        /// <c>av_dict_parse_string(value, "=", ":")</c>, where <c>\</c> escapes a character, <c>'</c> starts a quoted
        /// part and outer white space is dropped.
        /// </summary>
        /// <exception cref="ArgumentException">A key or a value is empty, ffmpeg rejects those</exception>
        public static string ToDictionaryText(IReadOnlyDictionary<string, string> parameters)
        {
            if (parameters is null) throw new ArgumentNullException(nameof(parameters));
            return string.Join(":", parameters.Select(x =>
            {
                if (string.IsNullOrEmpty(x.Key))
                    throw new ArgumentException("Parameter name must not be empty", nameof(parameters));
                if (string.IsNullOrEmpty(x.Value))
                    throw new ArgumentException($"Value of parameter '{x.Key}' must not be empty, use \"1\" to turn a flag on", nameof(parameters));
                return $"{Escape(x.Key, @"\':=")}={Escape(x.Value, @"\':")}";
            }));
        }

        /// <summary>
        /// Text of <c>-x264opts</c>. libx264 splits it itself at <c>:</c> and has no way to escape one.
        /// </summary>
        /// <exception cref="ArgumentException">A key or a value contains a separator</exception>
        public static string ToX264OptsText(IReadOnlyDictionary<string, string> parameters)
        {
            if (parameters is null) throw new ArgumentNullException(nameof(parameters));
            return string.Join(":", parameters.Select(x =>
            {
                if (string.IsNullOrEmpty(x.Key) || x.Key.IndexOfAny(new[] { ':', '=' }) >= 0)
                    throw new ArgumentException($"'{x.Key}' is not a valid x264 parameter name", nameof(parameters));
                if (x.Value?.IndexOfAny(new[] { ':' }) >= 0)
                    throw new ArgumentException($"-x264opts cannot carry ':' in the value of '{x.Key}', use X264Params instead", nameof(parameters));
                return $"{x.Key}={x.Value}";
            }));
        }

        private static string Escape(string text, string specialChars)
        {
            StringBuilder builder = new StringBuilder(text.Length);
            for (int i = 0; i < text.Length; i++)
            {
                bool isOuterSpace = (i == 0 || i == text.Length - 1) && char.IsWhiteSpace(text[i]);
                if (isOuterSpace || specialChars.IndexOfAny(new[] { text[i] }) >= 0)
                    builder.Append('\\');
                builder.Append(text[i]);
            }
            return builder.ToString();
        }
    }
}
