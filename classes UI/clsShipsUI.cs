using A_Game_Arcade;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static A_Game_Arcade.clsPLayer;
using System.Security.Cryptography;

namespace A_Game_Arcade
{ 
    internal class clsShipsUI
    {
        public class clsShipGraphicsInfo
        {
            public Graphics GraphicsLeft { get; set; }
            public Graphics GraphicsMid { get; set; }
            public Graphics GraphicsRight { get; set; }

            private ProgressBar _ProgressHealthBar = new ProgressBar();

            public ProgressBar ProgressHealthBar
            {
                get { return _ProgressHealthBar; }
                set { _ProgressHealthBar = value; }
            }

            public string Text { get; set; }
            public string FontStyle { get; set; }
            public short FontSize { get; set; }

            public Brush BrushType { get; set; }
            public Pen PenColor { get; set; }

            public float LeftX { get; set; }
            public float LeftY { get; set; }
            public float MidX { get; set; }
            public float MidY { get; set; }
            public float RightX { get; set; }
            public float RightY { get; set; }

            public float WingWidth { get; set; }
            public float WingHeight { get; set; }

            public float BodyWidth { get; set; }
            public float BodyHeight { get; set; }

            public LineCap CapStyleStart { get; set; }
            public LineCap CapStyleEnd { get; set; }
            public Color ColorOfShip { get; set; }
        }

        public class clsDrawHit
        {
            public float X { get; set; }
            public float Y { get; set; }
        }

        static public clsDrawHit UnDrawHitTemp = new clsDrawHit();

        static public List<clsDrawHit> ListDrawedHits = new List<clsDrawHit>();

        public clsShipGraphicsInfo ShipGraphicsInfoShip1 = new clsShipGraphicsInfo();
        public clsShipGraphicsInfo ShipGraphicsInfoShip2 = new clsShipGraphicsInfo();
        public clsShipGraphicsInfo ShipGraphicsInfoShip3 = new clsShipGraphicsInfo();
        public clsShipGraphicsInfo ShipGraphicsInfoShipBoss = new clsShipGraphicsInfo();

        public clsShipsUI()
        {
        // 1
            ShipGraphicsInfoShip1.ProgressHealthBar.Maximum = 100;
            ShipGraphicsInfoShip1.ProgressHealthBar.Minimum = 0;
            ShipGraphicsInfoShip1.ProgressHealthBar.Value = 100;

            ShipGraphicsInfoShip1.LeftX = 70f;
            ShipGraphicsInfoShip1.LeftY = -75f;

            ShipGraphicsInfoShip1.MidX = 200f;
            ShipGraphicsInfoShip1.MidY = -90f;

            ShipGraphicsInfoShip1.RightX = 225f;
            ShipGraphicsInfoShip1.RightY = -75f;

            ShipGraphicsInfoShip1.Text = "";
            ShipGraphicsInfoShip1.FontStyle = "Arial";
            ShipGraphicsInfoShip1.FontSize = 16;
            ShipGraphicsInfoShip1.BrushType = Brushes.White;
            ShipGraphicsInfoShip1.PenColor = Pens.White;
            ShipGraphicsInfoShip1.CapStyleStart = LineCap.Square;
            ShipGraphicsInfoShip1.CapStyleEnd = LineCap.Triangle;
            ShipGraphicsInfoShip1.ColorOfShip = Color.White;
            ShipGraphicsInfoShip1.WingWidth = 106f;
            ShipGraphicsInfoShip1.WingHeight = 30f;
            ShipGraphicsInfoShip1.BodyHeight = 60f;
            ShipGraphicsInfoShip1.BodyWidth = 50f;

            // 2

            ShipGraphicsInfoShip2.ProgressHealthBar.Maximum = 100;
            ShipGraphicsInfoShip2.ProgressHealthBar.Minimum = 0;
            ShipGraphicsInfoShip2.ProgressHealthBar.Value = 100;

            ShipGraphicsInfoShip2.LeftX = 430f;
            ShipGraphicsInfoShip2.LeftY = -75f;

            ShipGraphicsInfoShip2.MidX = 561f;
            ShipGraphicsInfoShip2.MidY = -90f;

            ShipGraphicsInfoShip2.RightX = 585f;
            ShipGraphicsInfoShip2.RightY = -75f;

            ShipGraphicsInfoShip2.Text = "";
            ShipGraphicsInfoShip2.FontStyle = "Arial";
            ShipGraphicsInfoShip2.FontSize = 16;
            ShipGraphicsInfoShip2.BrushType = Brushes.White;
            ShipGraphicsInfoShip2.PenColor = Pens.White;
            ShipGraphicsInfoShip2.CapStyleStart = LineCap.Square;
            ShipGraphicsInfoShip2.CapStyleEnd = LineCap.Triangle;
            ShipGraphicsInfoShip2.ColorOfShip = Color.White;
            ShipGraphicsInfoShip2.WingWidth = 106f;
            ShipGraphicsInfoShip2.WingHeight = 30f;
            ShipGraphicsInfoShip2.BodyHeight = 60f;
            ShipGraphicsInfoShip2.BodyWidth = 50f;
            // 3

            ShipGraphicsInfoShip3.ProgressHealthBar.Maximum = 100;
            ShipGraphicsInfoShip3.ProgressHealthBar.Minimum = 0;
            ShipGraphicsInfoShip3.ProgressHealthBar.Value = 100;
            
            ShipGraphicsInfoShip3.LeftX = 830f;
            ShipGraphicsInfoShip3.LeftY = -75f;
            
            ShipGraphicsInfoShip3.MidX = 961f;
            ShipGraphicsInfoShip3.MidY = -90f;
            
            ShipGraphicsInfoShip3.RightX = 985f;
            ShipGraphicsInfoShip3.RightY = -75f;

            ShipGraphicsInfoShip3.Text = "";
            ShipGraphicsInfoShip3.FontStyle = "Arial";
            ShipGraphicsInfoShip3.FontSize = 16;
            ShipGraphicsInfoShip3.BrushType = Brushes.White;
            ShipGraphicsInfoShip3.PenColor = Pens.White;
            ShipGraphicsInfoShip3.CapStyleStart = LineCap.Square;
            ShipGraphicsInfoShip3.CapStyleEnd = LineCap.Triangle;
            ShipGraphicsInfoShip3.ColorOfShip = Color.White;
            ShipGraphicsInfoShip3.WingWidth = 106f;
            ShipGraphicsInfoShip3.WingHeight = 30f;
            ShipGraphicsInfoShip3.BodyHeight = 60f;
            ShipGraphicsInfoShip3.BodyWidth = 50f;
            // Boss Ship
            ShipGraphicsInfoShipBoss.ProgressHealthBar.Maximum = 200;
            ShipGraphicsInfoShipBoss.ProgressHealthBar.Minimum = 0;
            ShipGraphicsInfoShipBoss.ProgressHealthBar.Value = 200;

            ShipGraphicsInfoShipBoss.LeftX = 480f;
            ShipGraphicsInfoShipBoss.LeftY = 50f;

            ShipGraphicsInfoShipBoss.MidX = 460f;
            ShipGraphicsInfoShipBoss.MidY = 50f;

            ShipGraphicsInfoShipBoss.RightX = 240f;
            ShipGraphicsInfoShipBoss.RightY = 50f;

            ShipGraphicsInfoShipBoss.Text = "";
            ShipGraphicsInfoShipBoss.FontStyle = "Arial";
            ShipGraphicsInfoShipBoss.FontSize = 16;
            ShipGraphicsInfoShipBoss.BrushType = Brushes.White;
            ShipGraphicsInfoShipBoss.PenColor = Pens.White;
            ShipGraphicsInfoShipBoss.CapStyleStart = LineCap.Square;
            ShipGraphicsInfoShipBoss.CapStyleEnd = LineCap.Triangle;
            ShipGraphicsInfoShipBoss.ColorOfShip = Color.White;
            ShipGraphicsInfoShipBoss.WingWidth = 212f;
            ShipGraphicsInfoShipBoss.WingHeight = 60f;
            ShipGraphicsInfoShipBoss.BodyHeight = 120f;
            ShipGraphicsInfoShipBoss.BodyWidth = 100f;
        }

        private void UpdateHealthBarPosition(clsShipGraphicsInfo ShipGraphicsInfo)
        {
            ShipGraphicsInfo.ProgressHealthBar.Location = new Point((short)ShipGraphicsInfo.MidX - 50, (short)ShipGraphicsInfo.MidY - 45);
        }

        private void InitializeEnemyShipGraphics(clsShips EnemyShip, PaintEventArgs e)
        {
            ShipGraphicsInfoShip1.GraphicsLeft = e.Graphics;
            ShipGraphicsInfoShip1.GraphicsMid = e.Graphics;
            ShipGraphicsInfoShip1.GraphicsRight = e.Graphics;
  
            ShipGraphicsInfoShip2.GraphicsLeft = e.Graphics;
            ShipGraphicsInfoShip2.GraphicsMid = e.Graphics;
            ShipGraphicsInfoShip2.GraphicsRight = e.Graphics;

            ShipGraphicsInfoShip3.GraphicsLeft = e.Graphics;
            ShipGraphicsInfoShip3.GraphicsMid = e.Graphics;
            ShipGraphicsInfoShip3.GraphicsRight = e.Graphics;

            EnemyShip.Ship1.UpdatePosition((int)ShipGraphicsInfoShip1.LeftX, (int)ShipGraphicsInfoShip1.LeftY, (int)ShipGraphicsInfoShip1.MidX, (int)ShipGraphicsInfoShip1.MidY, (int)ShipGraphicsInfoShip1.RightX, (int)ShipGraphicsInfoShip1.RightY);
            EnemyShip.Ship2.UpdatePosition((int)ShipGraphicsInfoShip2.LeftX, (int)ShipGraphicsInfoShip2.LeftY, (int)ShipGraphicsInfoShip2.MidX, (int)ShipGraphicsInfoShip2.MidY, (int)ShipGraphicsInfoShip2.RightX, (int)ShipGraphicsInfoShip2.RightY);
            EnemyShip.Ship3.UpdatePosition((int)ShipGraphicsInfoShip3.LeftX, (int)ShipGraphicsInfoShip3.LeftY, (int)ShipGraphicsInfoShip3.MidX, (int)ShipGraphicsInfoShip3.MidY, (int)ShipGraphicsInfoShip3.RightX, (int)ShipGraphicsInfoShip3.RightY);

        }

        private void HandleShipRespawnHealthReset(clsShips.clsShip EnemyShip, ProgressBar ProgressHealthBar)
        {
            if (EnemyShip.IsKilled && EnemyShip.IsRespawnShipCalled)
            {
                ResetProgressBarHealth(EnemyShip, ProgressHealthBar);
            }
        }

        public void ResetProgressBarHealth(clsShips.clsShip EnemyShip, ProgressBar progressBar)
        {
            progressBar.Value = EnemyShip.Health();
        }

        private void HandleShipBossRespawnHealthReset(clsShips.clsShip EnemyShip, ProgressBar ProgressHealthBar)
        {
            if (EnemyShip.IsKilled)
            {
                ResetProgressBarHealth(EnemyShip, ProgressHealthBar);
            }
        }

        public void UpdateBossShipUI(clsShips EnemyShips, PaintEventArgs e)
        {

            UpdateHealthBarPosition(ShipGraphicsInfoShipBoss);

            EnemyShips.ShipBoss.UpdatePosition((int)ShipGraphicsInfoShipBoss.LeftX, (int)ShipGraphicsInfoShipBoss.LeftY, (int)ShipGraphicsInfoShipBoss.MidX, (int)ShipGraphicsInfoShipBoss.MidY, (int)ShipGraphicsInfoShipBoss.RightX, (int)ShipGraphicsInfoShipBoss.RightY);

            ShipGraphicsInfoShipBoss.GraphicsLeft = e.Graphics;
            ShipGraphicsInfoShipBoss.GraphicsMid = e.Graphics;
            ShipGraphicsInfoShipBoss.GraphicsRight = e.Graphics;
             
            GenerateAllShapes(ref ShipGraphicsInfoShipBoss);
        }

        public void UpdateShipsUI(clsShips EnemyShip, PaintEventArgs e)
        {


            InitializeEnemyShipGraphics(EnemyShip, e);

            UpdateHealthBarPosition(ShipGraphicsInfoShip1);
            UpdateHealthBarPosition(ShipGraphicsInfoShip2);
            UpdateHealthBarPosition(ShipGraphicsInfoShip3);

            GenerateAllShapes(ref ShipGraphicsInfoShip1);
            GenerateAllShapes(ref ShipGraphicsInfoShip2);
            GenerateAllShapes(ref ShipGraphicsInfoShip3);
        }

        static protected void DrawHit(PaintEventArgs e, float x, float y, float Scores, Brush ScoresColor, Pen FrameColor)
        {
            Graphics a = e.Graphics;
            //clsShaps.GenerateAShape(System.Drawing.Drawing2D.LineCap.Round,
            //System.Drawing.Drawing2D.LineCap.Round, 5
            //, a, Color.Blue, 10, ref x, ref y);

            clsShaps.GenerateARectangleShape(a, Scores.ToString(), "Arial", 16, ScoresColor, ref x, ref y, FrameColor, 106, 30);
        }

        static public void DrawHits(PaintEventArgs e, ref List<clsDrawHit> ListDrawHit, float Scores, Brush ScoresColor, Pen FrameColor)
        {
            if (ListDrawHit.Count() > 0)
            {
                for (int hitShape = 0; hitShape < ListDrawHit.Count(); hitShape++)
                {
                    bool WithinMapBounds = (ListDrawHit[hitShape].Y > 0);

                    if (WithinMapBounds)
                    {
                        DrawHit(e, ListDrawHit[hitShape].X, ListDrawHit[hitShape].Y, Scores, ScoresColor, FrameColor);
                    }
                }
            }
        }

        public void GenerateAllShapes(ref clsShipGraphicsInfo ShipGraphicsInfo)
        {
            float LeftX = ShipGraphicsInfo.LeftX;
            float LeftY = ShipGraphicsInfo.LeftY;
            float MidX = ShipGraphicsInfo.MidX;
            float MidY = ShipGraphicsInfo.MidY;
            float RightX = ShipGraphicsInfo.RightX;
            float RightY = ShipGraphicsInfo.RightY;

            clsShaps.GenerateARectangleShape(ShipGraphicsInfo.GraphicsLeft, ShipGraphicsInfo.Text, ShipGraphicsInfo.FontStyle, ShipGraphicsInfo.FontSize, ShipGraphicsInfo.BrushType, ref LeftX, ref LeftY, ShipGraphicsInfo.PenColor, (short)ShipGraphicsInfo.WingWidth, (short)ShipGraphicsInfo.WingHeight);
            ShipGraphicsInfo.LeftX = LeftX;
            ShipGraphicsInfo.LeftY = LeftY;

            clsShaps.GenerateAShape(LineCap.Square, LineCap.Triangle, ShipGraphicsInfo.BodyHeight, ShipGraphicsInfo.GraphicsMid, ShipGraphicsInfo.ColorOfShip, ShipGraphicsInfo.BodyWidth, ref MidX, ref MidY);
            ShipGraphicsInfo.MidX= MidX;
            ShipGraphicsInfo.MidY = MidY;

            clsShaps.GenerateARectangleShape(ShipGraphicsInfo.GraphicsRight, ShipGraphicsInfo.Text, ShipGraphicsInfo.FontStyle, ShipGraphicsInfo.FontSize, ShipGraphicsInfo.BrushType, ref RightX, ref RightY, ShipGraphicsInfo.PenColor, (short)ShipGraphicsInfo.WingWidth, (short)ShipGraphicsInfo.WingHeight);
            ShipGraphicsInfo.RightX = RightX;
            ShipGraphicsInfo.RightY = RightY;
        }

    }
}
