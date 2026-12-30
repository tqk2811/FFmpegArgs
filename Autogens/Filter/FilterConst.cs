namespace Autogens.Filter
{
    /// <summary>
    /// A named value of an option.
    /// </summary>
    /// <param name="Name"></param>
    /// <param name="Value">Null for the values of a &lt;flags&gt; option: ffmpeg does not print them</param>
    /// <param name="Line">The line of ffmpeg, trimmed</param>
    internal record FilterConst(string Name, int? Value, string Line);
}
