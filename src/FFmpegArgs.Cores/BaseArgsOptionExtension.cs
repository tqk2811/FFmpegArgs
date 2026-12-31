namespace FFmpegArgs.Cores
{
    /// <summary>
    /// 
    /// </summary>
    public static class BaseArgsOptionExtension
    {
        /// <summary>
        /// Add an option which ffmpeg accepts many times, such as <c>-metadata</c>, <c>-map</c>, <c>-attach</c> or <c>-init_hw_device</c>.<br></br>
        /// Every call adds one more <paramref name="key"/> <paramref name="val"/> pair, in call order, after the options of
        /// <see cref="BaseOptionExtension.SetOption{T}(T, string, string, bool)"/>, which keeps only the last value of a key.
        /// The two do not see each other: use only one of them for a key.<br></br>
        /// On an output they come after its streams, so that an added <c>-map</c> does not shift the stream indexes.<br></br>
        /// On a stream the specifier is appended to the key: use <c>-metadata:s</c> there, not <c>-metadata</c>.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="baseArgsOption"></param>
        /// <param name="key"></param>
        /// <param name="val"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static T AddOption<T>(this T baseArgsOption, string key, string val) where T : BaseArgsOption
        {
            if (string.IsNullOrEmpty(key)) throw new ArgumentNullException(nameof(key));
            if (string.IsNullOrEmpty(val)) throw new ArgumentNullException(nameof(val));
            baseArgsOption._repeatedOptions.Add(new KeyValuePair<string, string>(key, val));
            return baseArgsOption;
        }
    }
}
