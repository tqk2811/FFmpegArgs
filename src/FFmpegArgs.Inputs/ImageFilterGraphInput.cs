namespace FFmpegArgs.Inputs
{
    /// <summary>
    /// 
    /// </summary>
    public class ImageFilterGraphInput : ImageInput
    {
        /// <summary>
        /// 
        /// </summary>
        public IImageFilterGraph FilterGraph { get; } = new FilterGraph();
        /// <summary>
        /// 
        /// </summary>
        public ImageFilterGraphInput() : base(1)
        {
            this.Format(DemuxingFileFormat.lavfi);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="filterGraph"></param>
        public ImageFilterGraphInput(Action<IImageFilterGraph> filterGraph) : this()
        {
            AddFilter(filterGraph);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="filterGraph"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public ImageFilterGraphInput AddFilter(Action<IImageFilterGraph> filterGraph)
        {
            if (filterGraph == null)
                throw new ArgumentNullException(nameof(filterGraph));
            filterGraph.Invoke(FilterGraph);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public override IEnumerable<string> GetAllArgs()
        {
            if (!FilterGraph.Filters.Any()) throw new InvalidOperationException($"{nameof(ImageFilterGraphInput)}.{nameof(FilterGraph)} is empty");
            string filter = FilterGraph.GetFiltersInputArgs();
            List<string> args =
            [
                .. GetFlagArgs(),
                .. GetOptionArgs(),
                .. GetAVStreamArgs(),
                "-i",
                filter
            ];
            return args;
        }
    }
}
