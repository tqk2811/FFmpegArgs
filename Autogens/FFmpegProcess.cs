using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Autogens
{
    /// <summary>
    /// Runs the ffmpeg of the NuGet package and reads what it prints.
    /// </summary>
    internal class FFmpegProcess
    {
        readonly string _fileName = Path.Combine(AppContext.BaseDirectory, "ffmpeg.exe");// from the NuGet package

        /// <summary>
        /// Lines of stdout. Throws when ffmpeg fails, so that a broken run never generates partial code.
        /// </summary>
        internal List<string> ReadLines(params string[] args)
        {
            (int exitCode, string stdout, string stderr) = Run(args);
            if (exitCode != 0)
                throw new InvalidOperationException($"ffmpeg {string.Join(" ", args)} exited with code {exitCode}: {stderr}");
            return SplitLines(stdout);
        }

        /// <summary>
        /// Lines of stderr, whatever the exit code is.
        /// </summary>
        internal List<string> ReadErrorLines(params string[] args)
            => SplitLines(Run(args).StdErr);

        (int ExitCode, string StdOut, string StdErr) Run(string[] args)
        {
            ProcessStartInfo processStart = new ProcessStartInfo
            {
                FileName = _fileName,
                UseShellExecute = false,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                // ffmpeg prints UTF-8; the default is the code page of the console.
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8,
                CreateNoWindow = true,
            };
            processStart.ArgumentList.Add("-hide_banner");
            foreach (string arg in args) processStart.ArgumentList.Add(arg);

            using Process process = Process.Start(processStart) ?? throw new InvalidOperationException($"Can't start {_fileName}");
            process.StandardInput.Close();
            Task<string> stderr = process.StandardError.ReadToEndAsync();// both pipes at once, or a full one blocks ffmpeg
            string stdout = process.StandardOutput.ReadToEnd();
            process.WaitForExit();
            return (process.ExitCode, stdout, stderr.GetAwaiter().GetResult());
        }

        static List<string> SplitLines(string text)
        {
            List<string> lines = new List<string>();
            using StringReader reader = new StringReader(text);
            while (reader.ReadLine() is string line) lines.Add(line);
            return lines;
        }
    }
}
