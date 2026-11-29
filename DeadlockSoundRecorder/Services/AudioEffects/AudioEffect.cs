using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeadlockSoundRecorder.Services.AudioEffects
{
    public class AudioEffect
    {
        public virtual float Process(float input) {
            return input;
        }
    }
}
