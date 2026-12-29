using System.Text;

namespace FFmpegArgs.Executes.Helpers
{
    /// <summary>
    /// Joins arguments into one command line that CommandLineToArgvW (and the .NET runtimes on other systems)
    /// splits back into the same arguments. Needed where ProcessStartInfo.ArgumentList does not exist.
    /// </summary>
    internal static class CommandLineEscaper
    {
        internal static string Join(IEnumerable<string> arguments)
        {
            StringBuilder builder = new StringBuilder();
            foreach (string argument in arguments)
            {
                if (builder.Length > 0) builder.Append(' ');
                AppendArgument(builder, argument);
            }
            return builder.ToString();
        }

        private static void AppendArgument(StringBuilder builder, string argument)
        {
            if (argument.Length > 0 && !argument.Any(x => x == '"' || char.IsWhiteSpace(x)))
            {
                builder.Append(argument);
                return;
            }

            builder.Append('"');
            int backslashes = 0;
            foreach (char c in argument)
            {
                if (c == '\\')
                {
                    backslashes++;
                    continue;
                }
                // Backslashes are literal, except the ones right before a quote: those must be doubled.
                builder.Append('\\', c == '"' ? backslashes * 2 + 1 : backslashes);
                backslashes = 0;
                builder.Append(c);
            }
            builder.Append('\\', backslashes * 2);// before the closing quote
            builder.Append('"');
        }
    }
}
