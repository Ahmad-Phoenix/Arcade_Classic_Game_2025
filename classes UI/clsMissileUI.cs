using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A_Game_Arcade.classes_UI
{
    internal class clsMissileUI
    {
        static private Graphics Player_Jet_Missile { get; set; }

        static private Rectangle MissileRect { get; set; }

        static public void Move(ref LinkedList<clsMissile.clsMissileCoordinates> Missile, System.Drawing.Drawing2D.LineCap LineCap1, System.Drawing.Drawing2D.LineCap LineCap2, PaintEventArgs e)
        {
            Player_Jet_Missile = e.Graphics;

            var current = Missile.First;
            while (current != null)
            {
                clsMissile.clsMissileCoordinates value = current.Value;
                float StartMissileX = value.X, StartMissileY = value.Y;

                clsShaps.GenerateAShape(LineCap1, LineCap2, 5, Player_Jet_Missile, Color.Red, 10, ref StartMissileX, ref StartMissileY);

                MissileRect = new Rectangle((int)StartMissileX, (int)StartMissileY, 10, 10);

                value.X = StartMissileX;
                value.Y = StartMissileY;

                current.Value = value;

                current = current.Next;

            }
        }
    }
}
