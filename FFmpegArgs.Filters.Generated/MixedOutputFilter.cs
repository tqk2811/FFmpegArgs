namespace FFmpegArgs.Filters.Generated
{
    /// <summary>
    /// Base of the generated filters with both an audio and a video output.
    /// </summary>
    /// <typeparam name="TIn"></typeparam>
    public abstract class MixedOutputFilter<TIn> : BaseFilter<TIn, BaseMap>
        where TIn : BaseMap
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="filterName"></param>
        /// <param name="mapsIn"></param>
        protected MixedOutputFilter(string filterName, params TIn[] mapsIn) : base(filterName, mapsIn)
        {
        }

        /// <summary>
        /// The audio output
        /// </summary>
        public AudioMap AudioMapOut => _mapsOut.OfType<AudioMap>().First();

        /// <summary>
        /// The video output
        /// </summary>
        /// <exception cref="InvalidOperationException">The filter was created without its video output</exception>
        public ImageMap ImageMapOut => _mapsOut.OfType<ImageMap>().FirstOrDefault()
            ?? throw new InvalidOperationException($"{FilterName} was created without its video output");

        /// <summary>
        /// Outputs must be added in the order of ffmpeg.
        /// </summary>
        protected void AddAudioMapOut()
            => _mapsOut.Add(new AudioMap(FilterGraph, FormattableString.Invariant($"f_{FilterIndex}_a")));

        /// <inheritdoc cref="AddAudioMapOut"/>
        protected void AddImageMapOut()
            => _mapsOut.Add(new ImageMap(FilterGraph, FormattableString.Invariant($"f_{FilterIndex}_v")));

        /// <summary>
        /// The type of the output is needed: <see cref="AddAudioMapOut"/> or <see cref="AddImageMapOut"/>
        /// </summary>
        /// <exception cref="NotSupportedException"></exception>
        protected override void AddMapOut()
            => throw new NotSupportedException();

        /// <inheritdoc cref="AddMapOut()"/>
        protected override void AddMapOut(int index)
            => throw new NotSupportedException();
    }
}
