using FFmpegArgs.Executes.Exceptions;
using System.Threading.Tasks;

namespace FFmpegArgs.Test
{
    [TestClass]
    public class FFmpegRenderResultTest
    {
        static FFmpegRenderResult CreateResult(int exitCode, params string[] lines)
        {
            FFmpegRenderResult result = new FFmpegRenderResult();
            typeof(FFmpegRenderResult).GetProperty(nameof(FFmpegRenderResult.ExitCode)).SetValue(result, exitCode);
            ((List<string>)result.ErrorDatas).AddRange(lines);
            return result;
        }

        [DataTestMethod]
        [DataRow("File 'out.mp4' already exists. Exiting.", "out.mp4")]
        [DataRow("File 'D:\\my videos\\it's.mp4' already exists. Exiting.", "D:\\my videos\\it's.mp4")]
        [DataRow("File '' already exists. Exiting.' already exists. Exiting.", "' already exists. Exiting.")]
        [DataRow("[fatal] File 'out.mp4' already exists. Exiting.", "out.mp4")]
        public void OutputExists_Throws(string line, string filePath)
        {
            string[] lines = { "Input #0, lavfi, from 'color':", line, "Error opening output file.", "" };
            FFmpegRenderResult result = CreateResult(0, lines);

            FFmpegOutputExistsException exception = Assert.ThrowsException<FFmpegOutputExistsException>(() => result.EnsureSuccess());

            Assert.IsInstanceOfType(exception, typeof(FFmpegRenderException));
            Assert.AreEqual(filePath, exception.FilePath);
            Assert.AreEqual(0, exception.ExitCode);
            CollectionAssert.AreEqual(lines, exception.ErrorDatas.ToArray());
            StringAssert.Contains(exception.Message, $"'{filePath}' already exists");
            StringAssert.Contains(exception.Message, "OverWriteOutput()");
        }

        [TestMethod]
        public async Task OutputExists_Async_Throws()
            => await Assert.ThrowsExceptionAsync<FFmpegOutputExistsException>(
                () => Task.FromResult(CreateResult(0, "File 'a' already exists. Exiting.")).EnsureSuccessAsync());

        [DataTestMethod]
        [DataRow("")]
        [DataRow("    title           : File 'a' already exists. Exiting.")]
        [DataRow("File 'a' already exists. Exiting. ")]
        [DataRow("File 'a' already exists. Overwrite? [y/N]")]
        [DataRow("File 'a' ALREADY exists. Exiting.")]
        [DataRow("File ' already exists. Exiting.")]
        [DataRow("[fatal] ")]
        public void OtherLines_DoNotThrow(string line)
        {
            FFmpegRenderResult result = CreateResult(0, "first", line, "last");
            Assert.AreSame(result, result.EnsureSuccess());
        }

        [TestMethod]
        public void NoOutput_DoesNotThrow() => CreateResult(0).EnsureSuccess();

        [TestMethod]
        public void OtherExitCode_ThrowsTheGeneralException()
        {
            FFmpegRenderResult result = CreateResult(1, "File 'a' already exists. Exiting.");
            FFmpegRenderException exception = Assert.ThrowsException<FFmpegRenderException>(() => result.EnsureSuccess());
            Assert.AreEqual(1, exception.ExitCode);
        }
    }
}
