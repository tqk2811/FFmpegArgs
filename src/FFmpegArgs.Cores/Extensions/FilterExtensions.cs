namespace FFmpegArgs.Cores.Extensions
{
    internal static class FilterExtensions
    {
        /// <summary>
        /// Ordinal replace. <see cref="string.Replace(string, string)"/> is already ordinal, but netstandard2.0
        /// has no overload taking <see cref="StringComparison"/>, so the explicit form is used where available.
        /// </summary>
        internal static string ReplaceOrdinal(this string input, string oldValue, string newValue)
#if NETSTANDARD2_0
            => input.Replace(oldValue, newValue);
#else
            => input.Replace(oldValue, newValue, StringComparison.Ordinal);
#endif

        /// <summary>
        /// https://ffmpeg.org/ffmpeg-filters.html#Notes-on-filtergraph-escaping <br></br>
        /// https://ffmpeg.org/ffmpeg-utils.html#quoting_005fand_005fescaping <br></br>
        /// Option value level (<c>key=value:key=value</c>)
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        internal static string FiltergraphEscapingLv1(this string input)
        {
            return input
                .ReplaceOrdinal(@"\", @"\\")
                .ReplaceOrdinal(@"'", @"\'")
                .ReplaceOrdinal(@":", @"\:");
        }
        /// <summary>
        /// Filtergraph level: applied to all the options of a filter, after <see cref="FiltergraphEscapingLv1"/>
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        internal static string FiltergraphEscapingLv2(this string input)
        {
            return input
              .ReplaceOrdinal(@"\", @"\\")
              .ReplaceOrdinal(@"'", @"\'")
              .ReplaceOrdinal(@"[", @"\[")
              .ReplaceOrdinal(@"]", @"\]")
              .ReplaceOrdinal(@";", @"\;")
              .ReplaceOrdinal(@",", @"\,")
              .ReplaceOrdinal("\"", "\\\"");
        }
        // Lv3 (mức process arg / shell): hien chua can vi thuc thi qua ProcessStartInfo.ArgumentList
        // (UseShellExecute=false) nen khong co tang shell de escape. Giu lai stub cho truong hop
        // tuong lai can build chuoi command qua shell.
        ///// <summary>
        ///// process arg level
        ///// </summary>
        ///// <param name="input"></param>
        ///// <returns></returns>
        //internal static string FiltergraphEscapingLv3(this string input)
        //{
        //    return ;
        //}
    }
}
