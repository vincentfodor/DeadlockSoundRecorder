using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeadlockSoundRecorder.Helpers
{
    public static class PromptHelper
    {
        public static string BrowseForFolder(string currentPath)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.SelectedPath = currentPath;

                if (dialog.ShowDialog() == DialogResult.OK)
                    return dialog.SelectedPath;
            }

            return currentPath;
        }

        public static string BrowseForFile(string currentPath, string filter, string title = "Select file")
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.InitialDirectory = currentPath;
                dialog.Filter = filter;
                dialog.Title = title;

                if (dialog.ShowDialog() == DialogResult.OK)
                    return dialog.FileName;
            }

            return currentPath;
        }
    }
}
