using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace A_Game_Arcade
{
    internal class clsSounds
    {
        static public bool PlaySoundWav(String SourseFile)
        {
            SoundPlayer player = new SoundPlayer(@SourseFile);

            if (player != null)
            {
                player.Play();
                return true;
            }
            else
            {
                player.Stop();
                return false;
            }
        }
    }

}
