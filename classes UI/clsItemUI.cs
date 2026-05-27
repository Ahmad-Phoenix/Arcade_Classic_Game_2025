using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A_Game_Arcade.classes_UI
{
    internal class clsItemUI
    {
        private static readonly string AssemblyDirectory = AppDomain.CurrentDomain.BaseDirectory;

        private static readonly string ProjectRoot = Path.GetFullPath(Path.Combine(AssemblyDirectory, @"..\..\"));

        public static readonly string HealthPicPath = Path.Combine(ProjectRoot, "Game_Fighters_Imgs", "Health_Kit.png");
        public static readonly string SuperSpeedAmmoPicPath = Path.Combine(ProjectRoot, "Game_Fighters_Imgs", "Ammo_Kit.png");
        public static readonly string AmmoPicPath = Path.Combine(ProjectRoot, "Game_Fighters_Imgs", "Ammo.png");
        public static readonly string SuperShieldPicPath = Path.Combine(ProjectRoot, "Game_Fighters_Imgs", "Super_Shield.png");

        private Rectangle _ItemRect = new Rectangle();

        public Rectangle ItemRect
        {
            get { return _ItemRect; }
            set { _ItemRect = value; }
        }

        public bool IsTakeByPlayer { get; set; }
        public int CurrentItemType { get; set; }

        public void UpdatePosition(int Item_X, int Item_Y, int Length, int Width)
        {
            ItemRect = new Rectangle(Item_X, Item_Y, Length, Width);
        }

        private void MakeItem(ref PictureBox Item)
        {
            int GetRandomItem = clsItem.GetRandomItem();

            CurrentItemType = GetRandomItem;

            if (GetRandomItem == (int)clsItem.enItemsList.eHealth)
            {
                Item.Image = Image.FromFile(HealthPicPath);
                Item.Tag = "Health";
            }
            else if (GetRandomItem == (int)clsItem.enItemsList.eSuperSpeedRocket)
            {
                Item.Image = Image.FromFile(SuperSpeedAmmoPicPath);
                Item.Tag = "SuperSpeedRocket";
            }
            else if (GetRandomItem == (int)clsItem.enItemsList.eAmmo)
            {
                Item.Image = Image.FromFile(AmmoPicPath);
                Item.Tag = "Ammo";
            }
            else if (GetRandomItem == (int)clsItem.enItemsList.eSuperShield)
            {
                Item.Image = Image.FromFile(SuperShieldPicPath);
                Item.Tag = "SuperShield";
            }

        }

        public void Update(ref PictureBox Item, float FormWidth, float FormHeight)
        {
            clsItem.Initialize(20f, 0.4f);
            if (clsItem.UpdateCoordinates(ref Item, FormHeight) && !IsTakeByPlayer)
            {
                UpdatePosition(Item.Location.X, Item.Location.Y, (int)FormWidth, 0);
            }
            else
            {
                IsTakeByPlayer = false;
                Item.Location = new Point(clsWorld.RndWorldColor(0, (int)FormWidth), 0);
                MakeItem(ref Item);
                UpdatePosition(Item.Location.X, Item.Location.Y, (int)FormWidth, 0);
            }
        }

    }
}
