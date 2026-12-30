using FFmpegArgs.Filters.AudioSources;

namespace FFmpegArgs.Test
{
    /// <summary>
    /// Everything that ends up in an ffmpeg command line must not depend on the machine culture:
    /// tr-TR breaks lowercase 'I' (dotless 'ı'), vi-VN uses ',' as decimal separator (',' also separates
    /// filters in a filtergraph), th-TH uses the Buddhist calendar.
    /// </summary>
    [TestClass]
    public class CultureIndependenceTest
    {
        static void RunUnderCulture(string cultureName, Action action)
        {
            CultureInfo culture = CultureInfo.CurrentCulture;
            CultureInfo uiCulture = CultureInfo.CurrentUICulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo(cultureName);
                CultureInfo.CurrentUICulture = new CultureInfo(cultureName);
                action();
            }
            finally
            {
                CultureInfo.CurrentCulture = culture;
                CultureInfo.CurrentUICulture = uiCulture;
            }
        }

        static AudioMap NewAudioMap() => new FilterGraph().AnullsrcFilter().MapOut;

        [DataTestMethod]
        [DataRow("tr-TR")]
        [DataRow("vi-VN")]
        public void EnumOption_UsesInvariantKeyword(string cultureName) => RunUnderCulture(cultureName, () =>
        {
            FadeFilter fade = new FilterGraph().NullsrcFilter().Size(new Size(640, 480)).MapOut
                .FadeFilter().Type(FadeType.In);
            Assert.AreEqual("t=in", fade.GetFilterOptions());
        });

        [DataTestMethod]
        [DataRow("tr-TR")]
        [DataRow("vi-VN")]
        public void ExpressionValue_FromFloatingPoint_UsesDot(string cultureName) => RunUnderCulture(cultureName, () =>
        {
            Assert.AreEqual("0.5", new ExpressionValue(0.5).Value);
            Assert.AreEqual("1.25", new ExpressionValue(1.25f).Value);
            Assert.AreEqual("2.75", new ExpressionValue(2.75m).Value);
        });

        [DataTestMethod]
        [DataRow("vi-VN")]
        [DataRow("de-DE")]
        public void ExpressionValue_FromInterpolatedString_UsesDot(string cultureName) => RunUnderCulture(cultureName, () =>
        {
            double number = 0.5;
            string text = "iw";
            ExpressionValue simple = $"if(gt(t,1),{number})";
            ExpressionValue formatted = $"{number:0.00}*{text}+{1.25f}+{2.75m}+{-3}";
            ExpressionValue joined = $"{number}+" + $"{number}";
            ExpressionValue nested = $"{simple}+1";
            ExpressionValue aligned = $"{number,5}|{number,-5:0.0}|{(string?)null}|{{}}";
            ExpressionValue formattable = (FormattableString)$"{number}";

            Assert.AreEqual("if(gt(t,1),0.5)", simple.Value);
            Assert.AreEqual("0.50*iw+1.25+2.75+-3", formatted.Value);
            Assert.AreEqual("0.5+0.5", joined.Value);
            Assert.AreEqual("if(gt(t,1),0.5)+1", nested.ToString());
            Assert.AreEqual("  0.5|0.5  ||{}", aligned.Value);
            Assert.AreEqual("0.5", formattable.Value);
        });

        [DataTestMethod]
        [DataRow("vi-VN")]
        public void FilterExpression_FromInterpolatedString_UsesDot(string cultureName) => RunUnderCulture(cultureName, () =>
        {
            double number = 0.5;
            FFmpegArg ffmpegArg = new FFmpegArg();
            ImageMap image = ffmpegArg.AddImagesInput(new ImageFileInput("in.png")).First();
            CropFilter crop = image.CropFilter().X($"if(gt(t,1),{number},0)");

            Assert.AreEqual("if(gt(t,1),0.5,0)", crop.Options["x"]);
        });

        [TestMethod]
        public void ExpressionValue_FromBlankInterpolatedString_Throws()
        {
            string empty = "";
            Assert.ThrowsException<ArgumentNullException>(() =>
            {
                ExpressionValue value = $"{empty} ";
                return value.Value;
            });
        }

        [DataTestMethod]
        [DataRow("tr-TR")]
        [DataRow("vi-VN")]
        public void Rational_FormatAndParse_UseDot(string cultureName) => RunUnderCulture(cultureName, () =>
        {
            Rational rational = new Rational(29.97, 1);
            Assert.AreEqual("29.97/1", rational.ToString());
            Assert.AreEqual("29.97:1", rational.ToStringColon());
            Assert.AreEqual(29.97, Rational.Parse("29.97/1").Value, 1e-9);

            SetDarFilter setDar = new FilterGraph().NullsrcFilter().MapOut.SetDarFilter().Ratio(new Rational(1.5, 1));
            Assert.AreEqual(@"r=1.5\\:1", setDar.GetFilterOptions());
        });

        [DataTestMethod]
        [DataRow("tr-TR")]
        [DataRow("vi-VN")]
        public void FloatingPointLists_UseDot(string cultureName) => RunUnderCulture(cultureName, () =>
        {
            AechoFilter aecho = NewAudioMap().AechoFilter().Delays(0.5, 1.5).Decays(0.25);
            Assert.AreEqual("delays=0.5|1.5:decays=0.25", aecho.GetFilterOptions());

            AdelayFilter adelay = NewAudioMap().AdelayFilter().Delays(TimeSpan.FromTicks(15_000));//1.5ms
            Assert.AreEqual("delays=1.5", adelay.GetFilterOptions());
        });

        [DataTestMethod]
        [DataRow("tr-TR")]
        [DataRow("vi-VN")]
        public void SubtitleStyle_UsesDot(string cultureName) => RunUnderCulture(cultureName, () =>
        {
            SubtitleStyleConfig style = new SubtitleStyleConfig() { Spacing = 1.5f, ScaleX = 0.5 };
            Assert.AreEqual("ScaleX=0.5,Spacing=1.5", style.ToString());
        });

        [DataTestMethod]
        [DataRow("tr-TR")]
        [DataRow("vi-VN")]
        public void RenderProgress_ParsesDot(string cultureName) => RunUnderCulture(cultureName, () =>
        {
            RenderProgress? progress = RenderProgress.FromProgressString(
                "frame= 1500 fps=53.5 q=-1.0 Lsize=    3584.5kB time=00:00:59.97 bitrate= 489.5kbits/s speed=21.5x    ");
            Assert.IsNotNull(progress);
            Assert.AreEqual(1500, progress.Frame);
            Assert.AreEqual(53.5, progress.Fps!.Value, 1e-9);
            Assert.AreEqual(3584.5, progress.Size, 1e-9);
            Assert.AreEqual(489.5, progress.Bitrate, 1e-9);
            Assert.AreEqual(21.5f, progress.Speed, 1e-6f);
        });

        [DataTestMethod]
        [DataRow("th-TH")]
        [DataRow("vi-VN")]
        public void FFmpegDate_UsesGregorianInvariant(string cultureName) => RunUnderCulture(cultureName, () =>
        {
            Assert.AreEqual("2026-01-02 03:04:05", new DateTime(2026, 1, 2, 3, 4, 5).ToFFmpegDate());
        });
    }
}
