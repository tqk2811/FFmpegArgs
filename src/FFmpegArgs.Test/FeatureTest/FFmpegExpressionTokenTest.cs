using FFmpegArgs.Filters.AudioSources;
using FFmpegArgs.Filters.OpenCLVideoFilters;

namespace FFmpegArgs.Test.FeatureTest
{
    /// <summary>
    /// Names accepted here were checked with "ffmpeg -filter_complex" of ffmpeg 9.0.
    /// </summary>
    [TestClass]
    public class FFmpegExpressionTokenTest
    {
        private static readonly FFmpegExpression _expression = new FFmpegExpression(new[] { "t", "x1", "e" });

        [DataTestMethod]
        [DataRow("atan2(t,3)", "t 3 atan2_2")]
        [DataRow("atan(t)", "t atan_1")]
        [DataRow("randomi(0,1,x1)", "0 1 x1 randomi_3")]
        [DataRow("1.5e-3*t", "1.5e-3 t *")]
        [DataRow(".5+2.", ".5 2. +")]
        [DataRow("2k+0x1F+3dB", "2k 0x1F + 3dB +")]
        [DataRow("st(0,t);ld(0)", "0 t st_2 0 ld_1")]
        [DataRow("e*QP2LAMBDA", "e QP2LAMBDA *")]
        [DataRow("nan", "nan")]
        public void Check_AcceptsWhatFFmpegAccepts(string expression, string expected)
        {
            Assert.AreEqual(expression, _expression.Check(expression, out string shuntingYard));
            Assert.AreEqual(expected, shuntingYard);
        }

        [DataTestMethod]
        [DataRow("tt", "tt")]
        [DataRow("t*in_x", "in_x")]
        [DataRow("atn2(t,3)", "atn2")]
        [DataRow("sin", "sin")]
        [DataRow("t<3", "<")]
        [DataRow("2x", "2x")]
        [DataRow("0.5|t", "|")]
        [DataRow("1..2", "1..2")]
        [DataRow("INT_MAX", "INT_MAX")]
        public void Check_NamesTheUnknownToken(string expression, string token)
        {
            ExpressionException ex = Assert.ThrowsException<InvalidTokenExpressionException>(() => _expression.Check(expression));
            StringAssert.Contains(ex.Message, token);
        }

        [DataTestMethod]
        [DataRow("1,2")]
        [DataRow("t+1,2")]
        [DataRow("(1,2)")]
        [DataRow("sin(t))")]
        public void Check_RejectsMisplacedCommaOrBracket(string expression)
        {
            Assert.ThrowsException<InvalidInputExpressionException>(() => _expression.Check(expression));
        }

        [TestMethod]
        public void Filters_AcceptTheVariablesOfFFmpeg()
        {
            FilterGraph graph = new FilterGraph();
            ImageMap Image() => graph.ColorFilter().MapOut;
            AudioMap Audio() => graph.AnullsrcFilter().MapOut;

            Image().DrawTextFilter().X("ascent+descent+max_glyph_a+max_glyph_d+font_a+rand(0,10)");
            Audio().ASelectFilter("gte(consumed_samples_n,10)*not(prev_t)", 1);
            Image().SelectFilter("eq(pict_type,I)+eq(interlace_type,PROGRESSIVE)+eq(pict_type,PICT_TYPE_I)");
            Image().PadOpenclFilter().Width("iw*2").Height("ow/dar");
            Image().DctdnoizFilter().Expr("gte(c,1)");
            Image().ZoompanFilter().Zoom("1+frame*hsub");
            Image().DrawBoxFilter().Thickness("fill");
            Audio().AevalFilter().Exprs("val(0)*0.5|val(1)", "val(ch)");
            Audio().AfftfiltFilter().Real("re*real(b,ch)|im");
            Audio().AsetptsFilter("PTS-T_CHANGE");
        }

        [TestMethod]
        public void DrawText_FontColorExpr_IsATextExpansion()
        {
            DrawTextFilter filter = new FilterGraph().ColorFilter().MapOut.DrawTextFilter().FontColorExpr("%{eif:255*t:x:6}");

            Assert.AreEqual("%{eif:255*t:x:6}", filter.Options["fontcolor_expr"]);
        }
    }
}
