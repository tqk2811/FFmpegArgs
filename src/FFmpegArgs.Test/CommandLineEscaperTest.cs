using System.Runtime.InteropServices;
using FFmpegArgs.Executes.Helpers;

namespace FFmpegArgs.Test
{
    /// <summary>
    /// CommandLineEscaper.cs is linked into this project: it is internal and only the netstandard2.0
    /// build of FFmpegArgs.Executes uses it.
    /// </summary>
    [TestClass]
    public class CommandLineEscaperTest
    {
        [DataTestMethod]
        [DataRow("", "\"\"", DisplayName = "empty")]
        [DataRow("-i", "-i", DisplayName = "plain")]
        [DataRow("a b", "\"a b\"", DisplayName = "space")]
        [DataRow("a\tb", "\"a\tb\"", DisplayName = "tab")]
        [DataRow("a\nb", "\"a\nb\"", DisplayName = "newline")]
        [DataRow("a\"b", "\"a\\\"b\"", DisplayName = "quote")]
        [DataRow("a\\\"b", "\"a\\\\\\\"b\"", DisplayName = "backslash before quote")]
        [DataRow("C:\\dir\\file", "C:\\dir\\file", DisplayName = "backslashes without quoting")]
        [DataRow("C:\\dir\\", "C:\\dir\\", DisplayName = "trailing backslash without quoting")]
        [DataRow("C:\\my dir\\", "\"C:\\my dir\\\\\"", DisplayName = "trailing backslash with quoting")]
        [DataRow("C:\\my dir\\\\", "\"C:\\my dir\\\\\\\\\"", DisplayName = "two trailing backslashes with quoting")]
        public void Join_EscapesSingleArgument(string argument, string expected)
        {
            Assert.AreEqual(expected, CommandLineEscaper.Join(new[] { argument }));
        }

        [TestMethod]
        public void Join_SeparatesArgumentsWithOneSpace()
        {
            Assert.AreEqual("-i \"a b\" \"\" out", CommandLineEscaper.Join(new[] { "-i", "a b", "", "out" }));
        }

        [TestMethod]
        public void Join_RoundTripsThroughCommandLineToArgvW()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                Assert.Inconclusive("CommandLineToArgvW exists only on Windows");

            string[] pieces = { "", "a", " ", "\t", "\"", "\\", "\\\\", "\\\"" };
            List<string> arguments = (
                from a in pieces
                from b in pieces
                from c in pieces
                select a + b + c).ToList();

            CollectionAssert.AreEqual(arguments, Split(CommandLineEscaper.Join(arguments)));
        }

        static List<string> Split(string arguments)
        {
            // The first token is the program name and has its own parsing rules.
            IntPtr argv = CommandLineToArgvW("program " + arguments, out int count);
            Assert.AreNotEqual(IntPtr.Zero, argv);
            try
            {
                return Enumerable.Range(1, count - 1)
                    .Select(i => Marshal.PtrToStringUni(Marshal.ReadIntPtr(argv, i * IntPtr.Size))!)
                    .ToList();
            }
            finally
            {
                LocalFree(argv);
            }
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern IntPtr CommandLineToArgvW(string commandLine, out int count);

        [DllImport("kernel32.dll")]
        static extern IntPtr LocalFree(IntPtr memory);
    }
}
