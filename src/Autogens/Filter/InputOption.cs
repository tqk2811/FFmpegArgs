namespace Autogens.Filter
{
    /// <summary>
    /// The option which tells a filter with a dynamic number of inputs (N->) how many it has. The constructor sets it.
    /// </summary>
    /// <param name="Name"></param>
    /// <param name="Value">C# expression</param>
    /// <param name="Condition">C# expression, null to always write the option</param>
    /// <param name="Limits">The number of inputs that the filter can have, null when the range of the option already checks it</param>
    internal record InputOption(string Name, string Value, string? Condition = null, (int Min, int Max)? Limits = null)
    {
        /// <summary>
        /// The option is a number of inputs. It is written even if it is the default of ffmpeg, as the hand-written filters do.
        /// </summary>
        internal static InputOption Count(string name) => new InputOption(name, "inputs.Length");

        /// <summary>
        /// Same as <see cref="Count"/>, but the option is younger than the filter: the default is not written, so an older ffmpeg can run it.
        /// </summary>
        internal static InputOption YoungCount(string name, int defaultCount) => new InputOption(name, "inputs.Length", $"inputs.Length != {defaultCount}");

        /// <summary>
        /// The option turns on an input which comes after the <paramref name="requiredInputs"/> ones.
        /// </summary>
        internal static InputOption Switch(string name, int requiredInputs = 1, string value = "true.ToFFmpegFlag()")
            => new InputOption(name, value, $"inputs.Length > {requiredInputs}", (requiredInputs, requiredInputs + 1));

        /// <summary>
        /// The option makes the filter read the alpha from its only input, instead of a second one.
        /// </summary>
        internal static InputOption Inplace(string name) => new InputOption(name, "true.ToFFmpegFlag()", "inputs.Length == 1", (1, 2));
    }
}
