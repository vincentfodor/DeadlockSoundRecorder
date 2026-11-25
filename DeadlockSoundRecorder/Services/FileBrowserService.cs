using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeadlockSoundRecorder.Services
{
    public class FileBrowserService
    {
        public List<string> GetDirectories(string path)
        {
            if (!Directory.Exists(path)) {
                return new List<string>();
            }

           return Directory.GetDirectories(path).ToList();
        }

        public List<string> GetFiles(string path, string searchPattern)
        {
            if (!Directory.Exists(path))
            {
                return new List<string>();
            }

            return Directory.GetFiles(path, searchPattern).ToList();
        }
    }
}
