using FFmpegArgs.Cores.Attributes;

namespace FFmpegArgs.Test.CoreTest
{
    [TestClass]
    public class ErrorMessageTest
    {
        [TestMethod]
        public void EmptyFilterGraphInput_NamesTheRightClass()
        {
            StringAssert.Contains(
                Assert.ThrowsException<InvalidOperationException>(() => new AudioFilterGraphInput().GetAllArgs()).Message,
                nameof(AudioFilterGraphInput));
            StringAssert.Contains(
                Assert.ThrowsException<InvalidOperationException>(() => new ImageFilterGraphInput().GetAllArgs()).Message,
                nameof(ImageFilterGraphInput));
        }

        [TestMethod]
        public void GetEnumAttribute_UndefinedValue_NamesTheValue()
        {
            ArgumentOutOfRangeException exception = Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => ((MuxingFileFormat)(-123)).GetEnumAttribute<NameAttribute>());

            StringAssert.Contains(exception.Message, "-123");
            StringAssert.Contains(exception.Message, nameof(MuxingFileFormat));
        }

        [TestMethod]
        public void GetEnumAttribute_MissingAttribute_NamesTheAttribute()
        {
            InvalidOperationException exception = Assert.ThrowsException<InvalidOperationException>(
                () => LogLevel.info.GetEnumAttribute<NameAttribute>());

            StringAssert.Contains(exception.Message, nameof(NameAttribute));
        }
    }
}
