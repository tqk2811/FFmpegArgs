namespace FFmpegArgs.Cores
{
    /// <summary>
    /// Gives the repeated options to <see cref="BaseArgsOptionExtension"/> only: a file type is not visible in other files,
    /// so keep the two classes in this file.
    /// </summary>
    file interface IRepeatedOptionStore
    {
        List<KeyValuePair<string, string>> RepeatedOptions { get; }
    }

    /// <summary>
    /// 
    /// </summary>
    public abstract class BaseArgsOption : BaseOption, IRepeatedOptionStore
    {
        /// <summary>
        /// 
        /// </summary>
        public BaseArgsOption()
        {
            this._repeatedOptions = new List<KeyValuePair<string, string>>();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="baseArgsOption"></param>
        public BaseArgsOption(BaseArgsOption baseArgsOption) : base(baseArgsOption)
        {
            this._repeatedOptions = baseArgsOption._repeatedOptions;
        }

        private readonly List<KeyValuePair<string, string>> _repeatedOptions;

        List<KeyValuePair<string, string>> IRepeatedOptionStore.RepeatedOptions => _repeatedOptions;

        /// <summary>
        /// Options added by <see cref="BaseArgsOptionExtension.AddOption{T}(T, string, string)"/>, in order. The same key may appear many times.
        /// </summary>
        public virtual IReadOnlyList<KeyValuePair<string, string>> RepeatedOptions => _repeatedOptions;
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public virtual IEnumerable<string> GetOptionArgs()
        {
            foreach (var item in Options.Concat(RepeatedOptions))
            {
                yield return item.Key;
                yield return item.Value;
            }
        }
    }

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
            ((IRepeatedOptionStore)baseArgsOption).RepeatedOptions.Add(new KeyValuePair<string, string>(key, val));
            return baseArgsOption;
        }
    }
}
