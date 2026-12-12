using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace DeadlockSoundRecorder
{
    internal class Compiler
    {
        private static Compiler instance = null;

        private Compiler() { }

        public static Compiler Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new Compiler();
                }

                return instance;
            }
        }

        public static async Task Compile(string packName, ProcessOutputDialog dialog)
        {
            string resourceCompilerPath = Path.GetFullPath(Path.Combine(ConfigManager.Instance.Config.CSDKFolderPath, "game", "bin_cs2", "win64", "resourcecompiler.exe"));

            string outputPath = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "compiled"));

            string packPath = Path.GetFullPath(
                Path.Combine(ConfigManager.Instance.Config.CSDKFolderPath, "content", "citadel_addons", $"{packName}_processed"));

            Directory.CreateDirectory(outputPath);

            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = resourceCompilerPath,
                Arguments = $"-f -r -i \"{packPath}\\*.wav\" -o \"{outputPath}\"",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true,
                RedirectStandardOutput = true
            };

            using (Process process = new Process())
            {
                process.StartInfo = startInfo;

                var stdoutFinished = new TaskCompletionSource<bool>();
                var stderrFinished = new TaskCompletionSource<bool>();

                process.OutputDataReceived += (s, e) =>
                {
                    if (e.Data == null)
                        stdoutFinished.TrySetResult(true);
                    else
                        dialog.AppendOutput(e.Data);
                };

                process.ErrorDataReceived += (s, e) =>
                {
                    if (e.Data == null)
                        stderrFinished.TrySetResult(true);
                    else
                        dialog.AppendOutput("[ERROR] " + e.Data);
                };

                try
                {
                    process.Start();

                    process.BeginOutputReadLine();
                    process.BeginErrorReadLine();

                    await Task.Run(() => process.WaitForExit());

                    await Task.WhenAll(
                        stdoutFinished.Task,
                        stderrFinished.Task
                    );

                    if (process.ExitCode != 0)
                        dialog.AppendOutput("Process stopped with exit code: " + process.ExitCode);
                    else
                        dialog.AppendOutput("Process completed successfully.");
                }
                catch (Exception ex)
                {
                    dialog.AppendOutput("ERROR: " + ex.Message);
                }
            }
        }
    }
}
