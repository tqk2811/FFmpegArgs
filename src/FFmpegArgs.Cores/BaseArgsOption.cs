namespace FFmpegArgs.Cores
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class BaseArgsOption : BaseOption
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

        internal readonly List<KeyValuePair<string, string>> _repeatedOptions;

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
}
