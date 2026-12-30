using FFmpegArgs.Filters.Generated;
using System.Threading.Tasks;

namespace FFmpegArgs.Test
{
    /// <summary>
    /// Everything of <see cref="FFmpegRender"/> which does not need ffmpeg
    /// </summary>
    [TestClass]
    public class FFmpegRenderBuildTest
    {
        string _directory = string.Empty;

        [TestInitialize]
        public void CreateDirectory()
            => _directory = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), $"ffmpeg test {Guid.NewGuid():N}")).FullName;

        [TestCleanup]
        public void DeleteDirectory() => Directory.Delete(_directory, true);

        static FFmpegArg NewArg(string? text = null)
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            ImageMap image = ffmpegArg.AddImagesInput(new ImageFileInput("a.png")).First().HflipFilterGen().MapOut;
            image = text is null ? image.VflipFilterGen().MapOut : image.DrawTextFilter().Text(text).MapOut;
            ffmpegArg.AddOutput(new ImageFileOutput("b.png", image));
            return ffmpegArg;
        }

        static string GetScriptPath(FFmpegRender render)
        {
            List<string> args = render.ArgumentsList.ToList();
            CollectionAssert.DoesNotContain(args, "-filter_complex");
            return args[args.IndexOf("-/filter_complex") + 1];
        }

        #region Filter script
        [TestMethod]
        public void FilterScriptName_ValidatesTheNewValue()
        {
            FFmpegRenderConfig config = new FFmpegRenderConfig();
            Assert.ThrowsException<ArgumentException>(() => config.FilterScriptName = "");
            Assert.ThrowsException<ArgumentException>(() => config.FilterScriptName = " ");
            Assert.ThrowsException<ArgumentNullException>(() => config.WithFilterScriptName(null!));
            config.FilterScriptName = "a.txt";
            Assert.AreEqual("a.txt", config.FilterScriptName);
            config.FilterScriptName = null;// back to a temporary file
            Assert.IsNull(config.FilterScriptName);
        }

        [TestMethod]
        public void FilterScript_Default_IsUnique_AndNotWrittenBeforeExecute()
        {
            FFmpegArg ffmpegArg = NewArg();
            string first = GetScriptPath(ffmpegArg.Render(x => x.WithWorkingDirectory(_directory).IsForceUseScript = true));
            string second = GetScriptPath(ffmpegArg.Render(x => x.WithWorkingDirectory(_directory).IsForceUseScript = true));
            Assert.AreNotEqual(first, second);
            Assert.IsTrue(Path.IsPathRooted(first));
            Assert.IsFalse(File.Exists(first));
            Assert.AreEqual(0, Directory.GetFileSystemEntries(_directory).Length);
        }

        [DataTestMethod]
        [DataRow(false, DisplayName = "sync")]
        [DataRow(true, DisplayName = "async")]
        public async Task FilterScript_ProcessDoesNotStart_TemporaryFileIsDeleted_NamedFileIsKept(bool isAsync)
        {
            string binary = Path.Combine(_directory, "not a program.exe");
            File.WriteAllText(binary, string.Empty);

            async Task<string> Execute(Action<FFmpegRenderConfig> configure)
            {
                FFmpegRender render = NewArg().Render(x =>
                {
                    x.WithFFmpegBinaryPath(binary).WithWorkingDirectory(_directory).IsForceUseScript = true;
                    configure(x);
                });
                await Assert.ThrowsExceptionAsync<System.ComponentModel.Win32Exception>(
                    async () => _ = isAsync ? await render.ExecuteAsync() : render.Execute());
                return Path.Combine(_directory, GetScriptPath(render));
            }

            Assert.IsFalse(File.Exists(await Execute(x => { })));
            string named = await Execute(x => x.FilterScriptName = "named.txt");
            Assert.AreEqual(Path.Combine(_directory, "named.txt"), named);
            Assert.AreEqual("[0:v:0]hflip,vflip[f_1]", File.ReadAllText(named));
        }

        [TestMethod]
        public void FilterScript_RespectsUseFilterChain()
        {
            string binary = Path.Combine(_directory, "not a program.exe");
            File.WriteAllText(binary, string.Empty);
            FFmpegRender render = NewArg().Render(x => x.WithFFmpegBinaryPath(binary).WithWorkingDirectory(_directory)
                .WithFilterScriptName("fs.txt", true).UseFilterChain(false));
            Assert.ThrowsException<System.ComponentModel.Win32Exception>(() => render.Execute());
            Assert.AreEqual(
                $"[0:v:0]hflip[f_0];{Environment.NewLine}[f_0]vflip[f_1]",
                File.ReadAllText(Path.Combine(_directory, "fs.txt")));
        }

        [TestMethod]
        public void ForceUseScript_WithoutFilter_IsIgnored()
        {
            FFmpegArg ffmpegArg = new FFmpegArg();
            ffmpegArg.AddOutput(new ImageFileOutput("b.png", ffmpegArg.AddImagesInput(new ImageFileInput("a.png")).First()));
            FFmpegRender render = ffmpegArg.Render(x => x.IsForceUseScript = true);
            CollectionAssert.AreEqual(ffmpegArg.GetFullCommandline().ToArray(), render.ArgumentsList.ToArray());
            Assert.ThrowsException<FFmpegArgs.Executes.Exceptions.ProcessArgumentOutOfRangeException>(() => ffmpegArg.Render(x => x.ArgumentsMaxLength = 11));
        }
        #endregion
    }
}
