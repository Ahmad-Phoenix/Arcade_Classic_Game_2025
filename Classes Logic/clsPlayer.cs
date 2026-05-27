using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A_Game_Arcade
{
    internal class clsPLayer
    {
        public bool IsKilled { get; set; }

        public float PlayerShip_X { get; set; }

        public float PlayerShip_Y { get; set; }

        public float HealthBar { get; set; }

        public short Lives { get; set; }

        private Rectangle _PlayerRect = new Rectangle();

        public Rectangle PlayerRect
        {
            get { return _PlayerRect; }
            set { _PlayerRect = value; }
        }

        public void UpdatePosition(int PlayerShip_X, int PlayerShip_Y, int ShapeLength, int Width)
        {
            PlayerRect = new Rectangle(PlayerShip_X, PlayerShip_Y, ShapeLength, Width);
        }

        public clsPLayer()
        {
            HealthBar = 100f;
        }

        public void Hit(float DamageRate)
        {
            HealthBar -= DamageRate;

            HealthBar = Math.Max(0, (int)HealthBar);

            if (HealthBar <= 0)
            {
                IsKilled = true;
            }
        }

        public void RespawnShip(ref float PlayerShip_X, ref float PlayerShip_Y)
        {
            if (IsKilled)
            {
                HealthBar = 100f;
            }

            PlayerShip_X = 460;
            PlayerShip_Y = 460;
        }

    }

}
