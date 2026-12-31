using System.Reflection;
using System.Text.RegularExpressions;
using FFmpegArgs.Cores.Attributes;
using FFmpegArgs.Filters.Generated;

namespace FFmpegArgs.Test.CoreTest
{
    /// <summary>
    /// Compares the enums of Cores with <c>CoreTest/Fixtures</c>: the unmodified output of ffmpeg n9.0-2-g03d9533176
    /// (package TqkLibrary.FFmpeg.Gpl3.Tools.Win.x64 9.0.2) for <c>ffmpeg -hide_banner -pix_fmts</c> and <c>-layouts</c>.
    /// </summary>
    [TestClass]
    public class CoreEnumTest
    {
        [TestMethod]
        public void PixFmt_HasEveryFormat()
        {
            string[] formats = ReadLines("pix_fmts").Select(x => Regex.Match(x, @"^[I.][O.][H.][P.][B.] (\w+)"))
                .Where(x => x.Success).Select(x => x.Groups[1].Value).ToArray();

            AssertSame(formats, Enum.GetValues<PixFmt>().Where(x => !IsObsolete(x)).Select(x => x.ToFFmpegName()));
        }

        [TestMethod]
        public void ChannelLayout_HasEveryChannelAndLayout()
        {
            string[] layouts = ReadLines("layouts").Select(x => Regex.Match(x, @"^(\S+)\s+\S"))
                .Where(x => x.Success).Select(x => x.Groups[1].Value)
                .Where(x => x is not ("NAME" or "Individual" or "Standard")).ToArray();

            AssertSame(layouts, Enum.GetValues<ChannelLayout>().Where(x => !IsObsolete(x)).Select(x => x.GetEnumAttribute<NameAttribute>().Name));
        }

        /// <summary>
        /// Old versions of ffmpeg are supported: a value that ffmpeg removed stays.
        /// </summary>
        [TestMethod]
        public void RemovedValues_AreObsolete()
        {
            Assert.IsTrue(IsObsolete(Enum.Parse<PixFmt>("xvmc")));
            Assert.IsTrue(IsObsolete(Enum.Parse<ScaleFilterGenOut_color_matrix>("auto")));
            Assert.IsTrue(IsObsolete(Enum.Parse<Scale2refFilterGenOut_color_matrix>("auto")));
            Assert.IsFalse(IsObsolete(Enum.Parse<ScaleFilterGenIn_color_matrix>("auto")));
        }

        [TestMethod]
        public void PixFmt_StartingWithDigit_IsWrittenWithoutUnderscore()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            ImageMap image = ffmpegArg.AddImagesInput(new ImageFileInput("a.png")).First();
            ImageFileOutput output = new ImageFileOutput("b.png", image);
            output.ImageStream.PixFmt(PixFmt._0rgb);

            Assert.AreEqual("0rgb", output.ImageStream.Options["-pix_fmt"]);
            Assert.AreEqual("0rgb|0bgr", image.FormatFilter(PixFmt._0rgb, PixFmt._0bgr).Options["pix_fmts"]);
            Assert.AreEqual("0rgb", image.ScaleFilterGen().dst_format(PixFmt._0rgb).Options["dst_format"]);
        }

        static bool IsObsolete<T>(T value) where T : struct, Enum
            => typeof(T).GetField(value.ToString())!.GetCustomAttribute<ObsoleteAttribute>() is not null;

        static IEnumerable<string> ReadLines(string name)
        {
            using Stream stream = typeof(CoreEnumTest).Assembly.GetManifestResourceStream($"CoreEnums/{name}")
                ?? throw new FileNotFoundException($"Missing fixture '{name}'");
            using StreamReader reader = new StreamReader(stream);
            while (reader.ReadLine() is string line) yield return line;
        }

        static void AssertSame(IEnumerable<string> ffmpeg, IEnumerable<string> members)
        {
            Assert.AreEqual(string.Empty, string.Join(", ", ffmpeg.Except(members)), "missing in the enum");
            Assert.AreEqual(string.Empty, string.Join(", ", members.Except(ffmpeg)), "not in ffmpeg and not obsolete");
        }
    }
}
