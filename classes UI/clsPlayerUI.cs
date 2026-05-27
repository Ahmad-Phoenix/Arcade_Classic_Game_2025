using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static A_Game_Arcade.clsShipsUI;

namespace A_Game_Arcade.classes_UI
{
    internal class clsPlayerUI 
    {
        Graphics Player_Jet_Fighter { get; set; }

        private ProgressBar _ProgressHealthBar = new ProgressBar();

        public ProgressBar ProgressHealthBar
        {
            get { return _ProgressHealthBar; }
            set { _ProgressHealthBar = value; }
        }

        public clsPlayerUI()
        {
            ProgressHealthBar.Value = 100;
            ProgressHealthBar.Maximum = 100;
            ProgressHealthBar.Minimum = 0;

        }

        private void UpdateHealthBarPosition(float PlayerShip_X, float PlayerShip_Y)
        {
           ProgressHealthBar.Location = new Point((short)PlayerShip_Y - 50, (short)PlayerShip_X + 70);
        }

        public void UpdateProgressBarHealth(int PlayerShipHealthBar, ProgressBar progressBar)
        {
            progressBar.Value = PlayerShipHealthBar;
        }

        private void Generate(clsPLayer PLayer, PaintEventArgs e, LineCap CapStyleStart, LineCap CapStyleEnd, float ShapeLength, Color Color, float Width)
        {
            if (!PLayer.IsKilled)
            {
                Player_Jet_Fighter = e.Graphics;

                float TempPlayerShip_X = PLayer.PlayerShip_X;
                float TempPlayerShip_Y = PLayer.PlayerShip_Y;

                PLayer.UpdatePosition((int)TempPlayerShip_X, (int)TempPlayerShip_Y, (int)ShapeLength, (int)Width);

                A_Game_Arcade.clsShaps.GenerateAShape(CapStyleStart, CapStyleEnd, ShapeLength, Player_Jet_Fighter, Color, Width, ref TempPlayerShip_Y, ref TempPlayerShip_X);

                PLayer.PlayerShip_X = TempPlayerShip_X;
                PLayer.PlayerShip_Y = TempPlayerShip_Y;

                UpdateHealthBarPosition(PLayer.PlayerShip_X, PLayer.PlayerShip_Y);
            }
            else
            {
                float TempPlayerShip_X = PLayer.PlayerShip_X;
                float TempPlayerShip_Y = PLayer.PlayerShip_Y;
                PLayer.RespawnShip(ref TempPlayerShip_X, ref TempPlayerShip_Y);
                PLayer.PlayerShip_X = TempPlayerShip_X;
                PLayer.PlayerShip_Y = TempPlayerShip_Y;
            }


        }
        
        public void Update(clsPLayer PLayer, PaintEventArgs e, LineCap CapStyleStart, LineCap CapStyleEnd, float ShapeLength, Color Color, float Width)
        {
            Generate(PLayer, e, CapStyleStart, CapStyleEnd, ShapeLength, Color, Width);
        }

    }
}
