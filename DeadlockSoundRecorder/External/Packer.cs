using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace DeadlockSoundRecorder
{
    internal class Packer
    {
        private static Packer instance = null;

        private Packer() { }

        public static Packer Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new Packer();
                }

                return instance;
            }
        }

        public static async Task Pack(string packName, ProcessOutputDialog dialog)
        {
            string vpkEditPath = Path.GetFullPath(
                ConfigManager.Instance.Config.VPKEditPath);

            string compiledPath = Path.GetFullPath(Path.Combine(ConfigManager.Instance.Config.CSDKFolderPath, "game", "citadel_addons", packName));

            string vpkName = AssignVpk(packName);

            string destination = Path.Combine(
                ConfigManager.Instance.Config.GameFolderPath,
                "game",
                "citadel",
                "addons",
                vpkName
            );

            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = vpkEditPath,
                Arguments = $"\"{compiledPath}\" --output \"{destination}\" --version 2",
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

        public static string GetVpkForPack(string packName)
        {
            var mapping = ConfigManager.Instance.Config.VpkMapping;

            if (mapping.TryGetValue(packName, out string vpkName))
                return vpkName;

            return null;
        }

        public static string AssignVpk(string packName)
        {
            var config = ConfigManager.Instance.Config;

            if (config.VpkMapping.TryGetValue(packName, out string existingVpk))
                return existingVpk;

            string addonsPath = Path.Combine(
                config.GameFolderPath,
                "game",
                "citadel",
                "addons"
            );

            Directory.CreateDirectory(addonsPath);

            List<string> addonFiles = Directory.GetFiles(addonsPath, "*.vpk")
                .Select(Path.GetFileName)
                .ToList();

            int number = 1;
            string vpkName;

            do
            {
                vpkName = $"pak{number:00}_dir.vpk";
                number++;
            }
            while (config.VpkMapping.Values.Contains(vpkName,
                StringComparer.OrdinalIgnoreCase) || addonFiles.Contains(vpkName));

            config.VpkMapping[packName] = vpkName;

            ConfigManager.Instance.Save();

            return vpkName;
        }
    }
}
