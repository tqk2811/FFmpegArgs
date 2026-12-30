namespace FFmpegArgs.Test.FilterOptions
{
    /// <summary>
    /// What "ffmpeg -h filter=name" says about one filter.
    /// </summary>
    internal sealed class FilterHelp
    {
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

        public FilterHelpOption? Find(string optionName) => _options.FirstOrDefault(x => x.Names.Contains(optionName));
    }
}
