using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace DeadlockSoundRecorder.Services
{
    public class InstallationService
    {
        public async Task<bool> InstallVPK(string packName, ProcessOutputDialog dialog)
        {
            try
            {
                await Compiler.Compile(packName, dialog);
                await Packer.Pack(packName, dialog);

                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }

        public async Task<bool> Decompile(ProcessOutputDialog dialog)
        {
            try
            {
                await Decompiler.Decompile(dialog);

                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }
    }
}
