using FFmpegArgs.Filters.Generated;

namespace FFmpegArgs.Test.CoreTest
{
    /// <summary>
    /// https://ffmpeg.org/ffmpeg-filters.html#Notes-on-filtergraph-escaping
    /// </summary>
    [TestClass]
    public class FilterEscapingTest
    {
        /// <summary>
        /// The example of the ffmpeg documentation, without its third (text expansion) level.
        /// </summary>
        [DataTestMethod]
        [DataRow(@"this is a 'string': may contain one, or more, special characters",
            @"this is a \\\'string\\\'\\: may contain one\, or more\, special characters", DisplayName = "documentation")]
        [DataRow(@"\", @"\\\\", DisplayName = "backslash")]
        [DataRow(@"\\server\share", @"\\\\\\\\server\\\\share", DisplayName = "UNC path")]
        [DataRow(@"C:\a.txt", @"C\\:\\\\a.txt", DisplayName = "drive path")]
        [DataRow(@"\'", @"\\\\\\\'", DisplayName = "backslash before quote")]
        [DataRow(@"\:", @"\\\\\\:", DisplayName = "backslash before colon")]
        [DataRow(@"\,", @"\\\\\,", DisplayName = "backslash before comma")]
        [DataRow(@"[a];", @"\[a\]\;", DisplayName = "graph separators")]
        public void Value_HasTwoEscapingLevels(string value, string expected)
        {
            DrawTextFilter filter = CreateDrawText().TextFile(value);

            Assert.AreEqual("textfile=" + expected, filter.GetFilterOptions());
            Assert.AreEqual(value, UnescapeLevel(UnescapeLevel(expected)));
        }

        /// <summary>
        /// Both levels remove the whitespace around a value, unless it is escaped.
        /// </summary>
        [DataTestMethod]
        [DataRow("  ab  ", @"\\  ab \\\ ", DisplayName = "both sides")]
        [DataRow(" ", @"\\\ ", DisplayName = "one space")]
        [DataRow("  ", @"\\ \\\ ", DisplayName = "two spaces")]
        [DataRow("\tab\r\n", "\\\\\tab\r\\\\\\\n", DisplayName = "tab and new line")]
        [DataRow(@"ab\ ", @"ab\\\\\\\ ", DisplayName = "after a backslash")]
        [DataRow("a b", "a b", DisplayName = "inside, not escaped")]
        [DataRow("\u00A0ab\u00A0", "\u00A0ab\u00A0", DisplayName = "no-break space, not trimmed by ffmpeg")]
        public void Value_KeepsOuterWhitespace(string value, string expected)
        {
            DrawTextFilter filter = CreateDrawText().TextFile(value);

            Assert.AreEqual("textfile=" + expected, filter.GetFilterOptions());
            string options = GetToken("textfile=" + expected);
            Assert.AreEqual(value, GetToken(options.Substring("textfile=".Length)));
        }

        [TestMethod]
        public void OuterWhitespace_BeforeAnotherOption_IsEscapedOnce()
        {
            DrawTextFilter filter = CreateDrawText().TextFile(" a ").Expansion(DrawTextExpansion.none);

            Assert.AreEqual(@"textfile=\\ a\\ :expansion=none", filter.GetFilterOptions());
        }

        [DataTestMethod]
        [DataRow(null)]
        [DataRow(DrawTextExpansion.normal)]
        public void DrawText_Text_HasExpansionLevel(DrawTextExpansion? expansion)
        {
            DrawTextFilter filter = CreateDrawText().Text(@"a\b");
            if (expansion.HasValue) filter.Expansion(expansion.Value);

            StringAssert.StartsWith(filter.GetFilterOptions(), @"text=a\\\\\\\\b");
            Assert.AreEqual(@"a\b", filter.Options["text"]);
        }

        [TestMethod]
        public void DrawText_Text_WithoutExpansion_HasTwoLevels()
        {
            DrawTextFilter filter = CreateDrawText().Text(@"a\b").Expansion(DrawTextExpansion.none);

            Assert.AreEqual(@"text=a\\\\b:expansion=none", filter.GetFilterOptions());
        }

        [TestMethod]
        public void DrawtextGen_Text_HasExpansionLevel()
        {
            DrawtextFilterGen filter = new FilterGraph().NullsrcFilter().MapOut.DrawtextFilterGen().text(@"a\b");

            Assert.AreEqual(@"text=a\\\\\\\\b", filter.GetFilterOptions());
        }

        static DrawTextFilter CreateDrawText() => new FilterGraph().NullsrcFilter().MapOut.DrawTextFilter();

        /// <summary>av_get_token without terminators: also removes the outer whitespace which is not escaped</summary>
        static string GetToken(string value)
        {
            char[] whitespaces = { ' ', '\n', '\t', '\r' };
            value = value.TrimStart(whitespaces);
            string trimmed = value.TrimEnd(whitespaces);
            int backslashes = trimmed.Length - trimmed.TrimEnd('\\').Length;
            if (backslashes % 2 == 1 && trimmed.Length < value.Length) trimmed = value.Substring(0, trimmed.Length + 1);
            return UnescapeLevel(trimmed);
        }

        /// <summary>av_get_token: a backslash keeps the next character</summary>
        static string UnescapeLevel(string value)
        {
            System.Text.StringBuilder result = new System.Text.StringBuilder();
            for (int i = 0; i < value.Length; i++)
            {
                if (value[i] == '\\' && i + 1 < value.Length) i++;
                result.Append(value[i]);
            }
            return result.ToString();
        }
    }
}
