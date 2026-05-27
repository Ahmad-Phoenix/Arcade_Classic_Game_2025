using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static A_Game_Arcade.clsWorld;

namespace A_Game_Arcade.classes_UI
{
    internal class clsWorldUI
    {

        static private Graphics SpaceStars { get; set; }

        static private Rectangle MissileRect { get; set; }

        static public void Move(ref LinkedList<clsWorld.clsStarsCoordinates> Stars, int FormHight, System.Drawing.Drawing2D.LineCap LineCap1, System.Drawing.Drawing2D.LineCap LineCap2, PaintEventArgs e)
        {
            SpaceStars = e.Graphics;

            var current = Stars.First;
            while (current != null)
            {
                clsStarsCoordinates value = current.Value;
                float StarX = value.X, StarY = value.Y;

                clsShaps.GenerateAShape(LineCap1, LineCap2, 5, SpaceStars, Color.White, 5, ref StarX, ref StarY);

                value.X = StarX;
                value.Y = StarY;

                current.Value = value;

                var toRemove = current;
                current = current.Next;

                if (toRemove.Value.Y >= FormHight)
                {
                    Stars.Remove(toRemove);
                }

            }
        }

    }
}
