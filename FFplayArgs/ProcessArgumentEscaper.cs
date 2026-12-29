namespace FFplayArgs
{
    /// <summary>
    /// Joins arguments into one command line, following the rules of CommandLineToArgvW
    /// (same as ProcessStartInfo.ArgumentList, which netstandard2.0 does not have).
    /// </summary>
    internal static class ProcessArgumentEscaper
    {
        internal static string Join(IEnumerable<string> args)
        {
            StringBuilder builder = new StringBuilder();
            foreach (string arg in args)
            {
                if (builder.Length > 0) builder.Append(' ');
                Append(builder, arg);
            }
            return builder.ToString();
        }

        static void Append(StringBuilder builder, string arg)
        {
            if (arg.Length > 0 && !arg.Any(x => char.IsWhiteSpace(x) || x == '"'))
            {
                builder.Append(arg);
                return;
            }

            builder.Append('"');
            int backslashes = 0;
            foreach (char c in arg)
            {
                if (c == '\\')
                {
                    backslashes++;
                    continue;
                }
                // backslashes are only special in front of a quote
                if (c == '"') builder.Append('\\', backslashes * 2 + 1);
                else builder.Append('\\', backslashes);
                builder.Append(c);
                backslashes = 0;
            }
            builder.Append('\\', backslashes * 2);// followed by the closing quote
            builder.Append('"');
        }
    }
}
