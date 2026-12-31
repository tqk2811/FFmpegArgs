using FFmpegArgs.Filters.Generated;

namespace FFmpegArgs.Test.FiltersTest
{
    [TestClass]
    public class FilterEscapingRenderTest
    {
        [DataTestMethod]
        [DataRow(@"\\server\share")]
        [DataRow(@"a\b\\c")]
        [DataRow(@"it's [a], b; c:\d ""e"" \' \: \,")]
        [DataRow("  ab  ")]
        [DataRow(" ")]
        [DataRow("\t a \t")]
        [DataRow(@" a\ ")]
        [DataRow(@" ' ")]
        public void OptionValue_ReachesTheFilterUnchanged(string value)
        {
            string file = Path.GetFullPath($"FilterEscaping_{Guid.NewGuid():N}.txt");
            try
            {
                Render(image => image
                    .MetadataFilterGen().mode(MetadataFilterGenMode.add).key("k").value(value).MapOut
                    .MetadataFilterGen().mode(MetadataFilterGenMode.print).key("k").file(file).MapOut);

                Assert.AreEqual("k=" + value, File.ReadAllLines(file)[1]);
            }
            finally
            {
                File.Delete(file);
            }
        }

        /// <summary>
        /// The frame drawn from an escaped text option is the one drawn from a text file, which needs no escaping.
        /// </summary>
        [DataTestMethod]
        [DataRow(DrawTextExpansion.normal)]
        [DataRow(DrawTextExpansion.none)]
        public void DrawText_Backslash_IsDrawnOnce(DrawTextExpansion expansion)
        {
            const string text = @"a\b \\ it's: [c]";
            string textFile = Path.GetFullPath($"FilterEscaping_{Guid.NewGuid():N}.txt");
            File.WriteAllText(textFile, text);
            try
            {
                byte[] expected = Render(image => Style(image.DrawTextFilter().TextFile(textFile).Expansion(DrawTextExpansion.none)));
                byte[] empty = Render(image => image);
                byte[] actual = Render(image => Style(image.DrawTextFilter().Text(text).Expansion(expansion)));

                CollectionAssert.AreNotEqual(empty, expected);
                CollectionAssert.AreEqual(expected, actual);
            }
            finally
            {
                File.Delete(textFile);
            }
        }

        static ImageMap Style(DrawTextFilter filter)
            => filter.FontFile(@"C:\Windows\Fonts\arial.ttf").FontSize("30").FontColor(Color.White).MapOut;

        static byte[] Render(Func<ImageMap, ImageMap> build)
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            ImageMap image = ffmpegArg.AddImagesInput(new ImageFilterGraphInput(x => x.ColorFilter().Color(Color.Black).Size(new Size(320, 64)))).First();
            using MemoryStream stream = new MemoryStream();
            ImagePipeOutput output = new ImagePipeOutput(stream, MuxingFileFormat.rawvideo, build(image));
            output.ImageStream.SetOption("-frames", 1).PixFmt(PixFmt.gray);
            ffmpegArg.AddOutput(output);
            FFmpegRenderResult result = ffmpegArg.Render().Execute();
            Assert.AreEqual(0, result.ExitCode, string.Join(Environment.NewLine, result.ErrorDatas));
            return stream.ToArray();
        }
    }
}
