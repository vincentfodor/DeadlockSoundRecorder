using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeadlockSoundRecorder.Services
{
    public class SoundpackService
    {
        private String SOUNDPACK_FOLDER_PATH = Path.Combine(ConfigManager.Instance.Config.CSDKFolderPath, "content", "citadel_addons");

        public List<string> GetSoundpackFiles(string packPath)
        {
            if (Directory.Exists(packPath))
            {
                return Directory
                    .EnumerateFiles(packPath, "*mp3", SearchOption.AllDirectories)
                    .Select(file => file.Substring(packPath.Length)
                        .TrimStart(Path.DirectorySeparatorChar))
                    .Select(file => Path.ChangeExtension(file, null))
                    .Select(file => file.Replace(Path.DirectorySeparatorChar, '\\'))
                    .ToList();
            }
            else
            {
                return new List<string>();
            }
        }

        public List<string> GetSoundpacks(string basePath)
        {
            if (Directory.Exists(basePath))
            {
                return Directory
                    .EnumerateDirectories(basePath)
                    .Select(dir => Path.GetFileName(dir))
                    .ToList();
            }
            else
            {
                return new List<string>();
            }
        }

        public bool CreateSoundpack(string basePath, string packName)
        {
            string packPath = Path.Combine(basePath, packName);

            if(Directory.Exists(packPath))
            {
                return false;
            }

            Directory.CreateDirectory(packPath);

            return true;
        }

        public bool DeleteSoundpack(string basePath, string packName)
        {
            string packPath = Path.Combine(basePath, packName);
            if (!Directory.Exists(packPath))
            {
                return false;
            }
            Directory.Delete(packPath, true);
            return true;
        }

        public bool DeleteSoundpackFile(string packName, string filePath)
        {
            string fullPath = Path.GetFullPath(Path.Combine(SOUNDPACK_FOLDER_PATH, packName, filePath));

            if (!File.Exists(fullPath))
            {
                return false;
            }

            File.Delete(fullPath);

            return true;
        }
    }
}
