using DeadlockSoundRecorder.Helpers;
using DeadlockSoundRecorder.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace DeadlockSoundRecorder.Services
{
    public class SoundpackService
    {
        private string SOUNDPACK_FOLDER_PATH = Path.Combine(ConfigManager.Instance.Config.CSDKFolderPath, "content", "citadel_addons");

        public List<Soundpack> GetSoundpacks(string basePath)
        {
            if (Directory.Exists(basePath))
            {
                List<Soundpack> soundpacks = Directory
                    .EnumerateDirectories(basePath)
                    .Where(dir => !Path.GetFileName(dir).EndsWith("_processed", StringComparison.OrdinalIgnoreCase))
                    .Select(dir => new Soundpack(Path.GetFileName(dir), new List<SoundpackFile>(), dir))
                    .ToList();

                return soundpacks;
            }
            else
            {
                return new List<Soundpack>();
            }
        }

        public Soundpack CreateSoundpack(string basePath, string packName)
        {
            string packPath = Path.Combine(basePath, packName);

            Soundpack newSoundpack = new Soundpack(packName, new List<SoundpackFile>(), packPath);

            if(Directory.Exists(packPath))
            {
                throw new InvalidOperationException($"Soundpack '{packName}' already exists.");
            }

            Directory.CreateDirectory(packPath);

            newSoundpack.GenerateEncodingFile();

            return newSoundpack;
        }

        public SoundpackFile UpdateLoopedState(Soundpack soundpack, SoundpackFile soundpackFile, string packName, bool isLooped, float duration)
        {
            string fullPath = Path.GetFullPath(Path.Combine(SOUNDPACK_FOLDER_PATH, packName, $"{soundpackFile.FilePath}.wav"));

            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException($"File not found: {fullPath}");
            }

            soundpackFile.IsLooped = isLooped;

            string packPath = Path.Combine(SOUNDPACK_FOLDER_PATH, packName);

            Kv3Value files = soundpack.Encoding["files"];

            if (files == null)
            {
                files = new Kv3Value(Kv3Type.Array, new Kv3Array());
            }

            Kv3Object file = files.ArrayValue.FirstOrDefault(item => item.ObjectValue["fileName"].StringValue == Path.GetFileName(soundpackFile.FilePath + ".wav"))?.ObjectValue;

            if (file != null)
            {
                if(isLooped)
                {
                    Kv3Object fileLoop = file["loop"].ObjectValue;

                    fileLoop["loop_start_time"] = new Kv3Value(Kv3Type.Integer, 0);
                    fileLoop["loop_end_time"] = new Kv3Value(Kv3Type.Float, duration);
                } else
                {
                    files.ArrayValue.RemoveAll(x =>
                        x.Type == Kv3Type.Object &&
                        x.ObjectValue["fileName"].AsString() == file["fileName"].AsString()
                    );
                }
            } else
            {
                Kv3Object newFile = new Kv3Object();
                Kv3Object newLoopObject = new Kv3Object();

                newLoopObject["loop_start_time"] = new Kv3Value(Kv3Type.Integer, 0);
                newLoopObject["loop_end_time"] = new Kv3Value(Kv3Type.Float, duration);

                newFile["fileName"] = new Kv3Value(Kv3Type.String, Path.GetFileName(soundpackFile.FilePath + ".wav"));
                newFile["loop"] = new Kv3Value(Kv3Type.Object, newLoopObject);

                files.ArrayValue.Add(new Kv3Value(Kv3Type.Object, newFile));
            }

            if(files.ArrayValue.Count > 0)
            {
                soundpack.Encoding["files"] = files;
            }
            else
            {
                soundpack.Encoding.Remove("files");
            }

            KV3Parser.Save(soundpack.EncodingFilePath, soundpack.Encoding);

            return soundpackFile;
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
