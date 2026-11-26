using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeadlockSoundRecorder.Models
{
    public class SoundpackFile
    {
        public string FilePath { get; set; }
        public bool IsLooped { get; set; }

        public SoundpackFile(string filePath, bool isLooped)
        {
            FilePath = filePath;
            IsLooped = isLooped;
        }
    }
}
