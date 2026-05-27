using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static A_Game_Arcade.clsShipsUI;
using System.Security.Cryptography;

namespace A_Game_Arcade
{
    internal class clsShips
    {
        public clsShip Ship1 = new clsShip();
        public clsShip Ship2 = new clsShip();
        public clsShip Ship3 = new clsShip();
        public clsShip ShipBoss = new clsShip();

        public class clsEnemyShipsCoordinates
        {
            public float X { get; set; }
            public float Y { get; set; }
        }

        public List<clsEnemyShipsCoordinates> EnemyShipsCoordinates = new List<clsEnemyShipsCoordinates>();

        public class clsShip
        {

            public bool IsKilled { get; set; }
            public bool IsRespawnShipCalled { get; set; }
            public float HealthBar { get; set; }
            public float Speed { get; set; }
            public float FPS { get; set; }
            public float DeltaTime { get; set; }
            public float LeftX { get; set; }
            public float LeftY { get; set; }
            public float MidX { get; set; }
            public float MidY { get; set; }
            public float RightX { get; set; }
            public float RightY { get; set; }

            public Rectangle RectLeft { get; set; }

            public Rectangle RectMid { get; set; }

            public Rectangle RectRight { get; set; }

            private bool GoRight = true;
            public void MoveRight(float Width)
            {
                if (!IsKilled)
                {
                    float Move = (Speed * DeltaTime);

                    if (RightX < 1) 
                        GoRight = true;

                    if (LeftX < Width - 230 && GoRight)
                    {
                        LeftX += Move;
                        MidX += Move;
                        RightX += Move;
                    }
                    else if (RightX > 0)
                    {
                        GoRight = false;

                        LeftX -= Move;
                        MidX -= Move;
                        RightX -= Move;
                    }
                }
                else
                {
                    IsKilled = false;
                }
            }

            public void RespawnShip(bool IsBossLevel = false)
            {
                UpdatePosition(0, 0, 0, 0, 0, 0);

                if (!IsBossLevel)
                {
                    LeftY = -75f;

                    MidY = -90;

                    RightY = -75f;

                    if (IsKilled)
                    {
                        HealthBar = 100;
                    }

                }
                else
                {
                    LeftY = 50f;

                    MidY = 50f;

                    RightY = 50f;

                    HealthBar = 200;
                }
            }

            public short Health()
            {
                return (short)HealthBar;
            }

            public void Move(float FormHight)
            {
                if (!IsKilled)
                {
                    float Move = (Speed * DeltaTime);

                     LeftY += Move;
                     MidY += Move;
                     RightY += Move;

                    if ( MidY >= FormHight)
                    {
                        RespawnShip();
                    }
                }
                else
                {

                    RespawnShip();

                    IsKilled = false;
                    IsRespawnShipCalled = true;
                }
            }

            public void Hit(float DamageRate)
            {
                HealthBar -= DamageRate;

                HealthBar = Math.Max(0, (int)HealthBar);

                if (HealthBar <= 0)
                {
                    IsKilled = true;
                    IsRespawnShipCalled = true;
                }
            }

            public void UpdatePosition(int LeftX, int LeftY, int MidX, int MidY, int RightX, int RightY)
            {
                const int Width = 50, Height = 50;
                RectLeft = new Rectangle(LeftX, LeftY, Width, Height);
                RectMid = new Rectangle(MidX, MidY, Width * 2, Height * 2);
                RectRight = new Rectangle(RightX, RightY, Width, Height);
            }

        }

        public int AddRndMissile(ref List<clsEnemyShipsCoordinates> EnemyShipsCoordinates, bool IsBossShip = false)
        {
            EnemyShipsCoordinates.Clear();

            // varibles problem

            clsEnemyShipsCoordinates EnemyShipsCoordinates1 = new clsEnemyShipsCoordinates();
            clsEnemyShipsCoordinates EnemyShipsCoordinates2 = new clsEnemyShipsCoordinates();
            clsEnemyShipsCoordinates EnemyShipsCoordinates3 = new clsEnemyShipsCoordinates();

            if (!IsBossShip)
            {
                EnemyShipsCoordinates1.X = Ship1.MidX;
                EnemyShipsCoordinates1.Y = Ship1.MidY;

                EnemyShipsCoordinates2.X = Ship2.MidX;
                EnemyShipsCoordinates2.Y = Ship2.MidY;

                EnemyShipsCoordinates3.X = Ship3.MidX;
                EnemyShipsCoordinates3.Y = Ship3.MidY;
            }
            else
            {
                EnemyShipsCoordinates1.X = ShipBoss.LeftX;
                EnemyShipsCoordinates1.Y = ShipBoss.LeftY;

                EnemyShipsCoordinates2.X = ShipBoss.MidX;
                EnemyShipsCoordinates2.Y = ShipBoss.MidY;

                EnemyShipsCoordinates3.X = ShipBoss.RightX;
                EnemyShipsCoordinates3.Y = ShipBoss.RightY;
            }

            EnemyShipsCoordinates.Add(EnemyShipsCoordinates1);
            EnemyShipsCoordinates.Add(EnemyShipsCoordinates2);
            EnemyShipsCoordinates.Add(EnemyShipsCoordinates3);

            Random rnd = new Random();

            const byte FirstElement = 0;
            const byte MaxElements = 3;
            int ShipIndex = rnd.Next(FirstElement, MaxElements);

            return ShipIndex;
        }

        public clsShips()
        {
            Ship1.Speed = 720f;
            Ship1.FPS = 16f / 1000f;
            Ship1.DeltaTime = Ship1.FPS;

            Ship2.Speed = Ship1.Speed;
            Ship2.FPS = Ship1.FPS;
            Ship2.DeltaTime = Ship1.FPS;

            Ship3.Speed = Ship2.Speed;
            Ship3.FPS = Ship1.FPS;
            Ship3.DeltaTime = Ship1.FPS;

            ShipBoss.Speed = Ship2.Speed;
            ShipBoss.FPS = Ship1.FPS;
            ShipBoss.DeltaTime = Ship1.FPS;

            Ship1.HealthBar = 100f;
            Ship2.HealthBar = Ship1.HealthBar;
            Ship3.HealthBar = Ship1.HealthBar;

            ShipBoss.HealthBar = 200;

        }
    }
}
