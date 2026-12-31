using FFmpegArgs.Test.ProcessTest;

namespace FFmpegArgs.Test.FeatureTest
{
    /// <summary>
    /// A directory for the files of one test, with ffprobe to read them
    /// </summary>
    internal sealed class RenderDirectory : IDisposable
    {
        readonly string _path;

        internal RenderDirectory(string name) => _path = Directory.CreateDirectory(Path.GetFullPath($"{name} {Guid.NewGuid():N}")).FullName;

        public void Dispose() => Directory.Delete(_path, true);

        internal string GetPath(string name) => Path.Combine(_path, name);

        internal static FFmpegRenderResult Run(FFmpegArg ffmpegArg) => HardTimeout.Execute(ffmpegArg.Render(), false);

        /// <summary>
        /// The values that ffprobe prints, one line for each section, ex: <c>mpeg4,64</c>
        /// </summary>
        internal string[] Probe(string name, string entries, params string[] options)
        {
            ProcessStartInfo info = new ProcessStartInfo(Path.Combine(AppContext.BaseDirectory, "ffprobe.exe"))
            {
                RedirectStandardOutput = true,
                StandardOutputEncoding = System.Text.Encoding.UTF8,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            foreach (string arg in new[] { "-v", "error" }.Concat(options).Concat(new[] { "-show_entries", entries, "-of", "csv=p=0", GetPath(name) }))
                info.ArgumentList.Add(arg);
            using Process process = Process.Start(info)!;
            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();
            Assert.AreEqual(0, process.ExitCode);
            return output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        }
    }
}
