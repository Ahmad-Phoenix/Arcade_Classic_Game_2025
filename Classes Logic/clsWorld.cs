using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static A_Game_Arcade.clsMissile;
using System.Windows.Forms;
using static A_Game_Arcade.clsWorld;
using System.Reflection;

namespace A_Game_Arcade
{
    internal class clsWorld
    {
        public class clsStarsCoordinates
        {
            public float X { get; set; }
            public float Y { get; set; }
        }

        public LinkedList<clsStarsCoordinates> Stars = new LinkedList<clsStarsCoordinates>();

        public clsStarsCoordinates StarsCoordinates = new clsStarsCoordinates();

        public float Speed { get; set; }
        public float FPS { get; set; }
        public float DeltaTime { get; set; }

        public List<Color> colors = new List<Color>();

        static public int RndWorldColor(int FirstElement = 0, int MaxElements = 6)
        {
            Random rnd = new Random();

            int ShipIndex = rnd.Next(FirstElement, MaxElements);

            return ShipIndex;
        }

        public clsWorld()
        {
            Speed = 720f;
            FPS = 16f / 1000f;
            DeltaTime = FPS;

            colors.Add(Color.Yellow);
            colors.Add(Color.Purple);
            colors.Add(Color.Black);
            colors.Add(Color.Brown);
            colors.Add(Color.Green);
            colors.Add(Color.HotPink);
        }

        public void Update()
        {
            var current = Stars.First;

            while (current != null)
            {
                clsStarsCoordinates value = current.Value;
                value.Y += (Speed * DeltaTime);

                current.Value = value;
                current = current.Next;
            }
        }

        public void AddAStar(int FormWidth = 1400, int FormHight = 900)
        {
            Random rnd = new Random();
            int randX = rnd.Next(0, FormWidth);
            int randY = rnd.Next(0, FormHight);

            bool IsSpaceEmpty = (Stars.Count == 0);

            if (!IsSpaceEmpty)
            {
                StarsCoordinates.X = randX;
                StarsCoordinates.Y = randY;
                Stars.AddLast(new clsStarsCoordinates { X = StarsCoordinates.X, Y = StarsCoordinates.Y });
                return;
            }
            else
            {
                StarsCoordinates.X = randX;
                StarsCoordinates.Y = randY;
                Stars.AddFirst(new clsStarsCoordinates { X = StarsCoordinates.X, Y = StarsCoordinates.Y });
                return;
            }
            
        }

    }
}
