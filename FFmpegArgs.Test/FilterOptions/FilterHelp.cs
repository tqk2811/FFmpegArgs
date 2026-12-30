namespace FFmpegArgs.Test.FilterOptions
{
    /// <summary>
    /// What "ffmpeg -h filter=name" says about one filter.
    /// </summary>
    internal sealed class FilterHelp
    {
        /// <summary>
        /// "AVFilter AVOptions" of "ffmpeg -h full": every filter takes them.
        /// </summary>
        private static readonly FilterHelpOption _threads
            = new FilterHelpOption(new[] { "threads" }, "int", 0, int.MaxValue, new Dictionary<string, string>() { { "auto", "0" } });
        private static readonly FilterHelpOption _enable
            = new FilterHelpOption(new[] { "enable" }, "string", null, null, new Dictionary<string, string>());

        private readonly List<FilterHelpOption> _options = new List<FilterHelpOption>();

        public FilterHelp(string name, IReadOnlyList<string>? inputs, IReadOnlyList<string>? outputs, bool hasTimeline, bool hasSliceThreading)
        {
            Name = name;
            Inputs = inputs;
            Outputs = outputs;
            HasTimeline = hasTimeline;
            HasSliceThreading = hasSliceThreading;
        }

        public string Name { get; }
        /// <summary>
        /// "video" or "audio" for every input pad; null when the pads depend on the options.
        /// </summary>
        public IReadOnlyList<string>? Inputs { get; }
        /// <inheritdoc cref="Inputs"/>
        public IReadOnlyList<string>? Outputs { get; }
        public bool HasTimeline { get; }
        public bool HasSliceThreading { get; }
        public IReadOnlyList<FilterHelpOption> Options => _options;

        public void Add(FilterHelpOption option) => _options.Add(option);

        public FilterHelpOption? Find(string optionName)
            => _options.FirstOrDefault(x => x.Names.Contains(optionName))
            ?? (optionName == "threads" ? _threads : optionName == "enable" && HasTimeline ? _enable : null);
    }
}
