namespace Autogens.Filter
{
    /// <summary>
    /// A boolean option which adds a video output to an audio filter.
    /// </summary>
    /// <param name="Option"></param>
    /// <param name="Default">Default of the option in ffmpeg</param>
    /// <param name="IsVideoFirst">The video output comes before the audio output</param>
    internal record OptionalVideoOutput(string Option, bool Default, bool IsVideoFirst);
}
