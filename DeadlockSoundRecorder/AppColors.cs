using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeadlockSoundRecorder
{
    public class AppColors
    {
        public static readonly Color Primary = Color.FromArgb(38, 235, 139);

        public static readonly Color Background = Color.FromArgb(30, 30, 30);

        public static readonly Color BackgroundCard = Color.FromArgb(40, 40, 40);

        public static readonly Color BackgroundSecondary = Color.FromArgb(75, 75, 75);

        public static readonly Color BackgroundTertiary = Color.FromArgb(100, 100, 100);

        public static readonly Color BackgroundCardDisabled = BackgroundCard;

        public static readonly Color TextPrimary = Color.White;

        public static readonly Color TextSecondary = Color.FromArgb(200, 200, 200);

        public static readonly Color TextTertiary = Color.FromArgb(150, 150, 150);

        public static readonly Color Destructive = Color.FromArgb(235, 61, 38);
    }
}
