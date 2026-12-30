namespace FFmpegArgs.Test.CoreTest
{
    [TestClass]
    public class RationalOptionTest
    {
        [TestMethod]
        public void Rational_HasNoParameterlessConstructor()
        {
            Assert.IsNull(typeof(Rational).GetConstructor(Type.EmptyTypes));
        }

        [DataTestMethod]
        [DataRow(0.0, 0.0)]
        [DataRow(1.0, 0.0)]
        [DataRow(0.0, 1.0)]
        [DataRow(-5.0, 1.0)]
        public void RateAndAspect_RejectValuesFFmpegRefuses(double num, double den)
        {
            Rational rational = new Rational(num, den);
            var stream = new ImageFileOutput("a.mp4", new FilterGraph().NullsrcFilter().MapOut).ImageStream;

            Assert.ThrowsException<InvalidRangeException>(() => stream.R(rational));
            Assert.ThrowsException<InvalidRangeException>(() => stream.Fps(rational));
            Assert.ThrowsException<InvalidRangeException>(() => stream.FpsMax(rational));
            Assert.ThrowsException<InvalidRangeException>(() => stream.Aspect(rational));
        }

        [TestMethod]
        public void RateAndAspect_KeepFraction()
        {
            var stream = new ImageFileOutput("a.mp4", new FilterGraph().NullsrcFilter().MapOut).ImageStream;

            Assert.AreEqual("30000/1001", stream.R(new Rational(30000, 1001)).Options["-r"]);
            Assert.AreEqual("16:9", stream.Aspect(new Rational(16, 9)).Options["-aspect"]);
        }
    }
}
