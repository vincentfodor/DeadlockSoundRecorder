using DeadlockSoundRecorder.Models;
using DeadlockSoundRecorder.Services.AudioEffects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeadlockSoundRecorder.Helpers
{
    public static class SortHelper
    {
        public static int SortAudioEffects(AudioEffectConfig a, AudioEffectConfig b)
        {
            return a.Order.CompareTo(b.Order);
        }
    }
}
