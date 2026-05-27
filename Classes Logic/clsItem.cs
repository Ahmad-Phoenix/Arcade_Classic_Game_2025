using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace A_Game_Arcade
{
    static internal class clsItem
    {

        public enum enItemsList { eHealth = 0, eSuperSpeedRocket = 1, eAmmo = 2, eSuperShield = 3 };

        static private List<int> _Items = new List<int>();

        static public bool IsHealthItemActive {  get; set; }
        static public bool IsSuperSpeedRocketItemActive {  get; set; }
        static public bool IsAmmoItemActive {  get; set; }
        static public bool IsSuperShield {  get; set; }
        static public short Interval_SuperShield_TimeItemLast {  get; set; }
        static public short Interval_SuperSpeedRocket_TimeItemLast {  get; set; }

        static public float HealthIncreaseBy(float HealthRate)
        {
            return HealthRate;
        }

        static public float SuperSpeedRocketIncreaseBy(float SpeedRate)
        {
            return SpeedRate;
        }

        static public short AmmoIncreaseBy(short AmmoRate)
        {
            return AmmoRate;
        }

        static private float _Speed { get; set; }
        static private float _DeltaTime { get; set; }

        static public void Initialize(float Speed, float DeltaTime)
        {
            _Speed = Speed;
            _DeltaTime = DeltaTime;

            _Items.Clear();
            _Items.Add((short)enItemsList.eHealth);
            _Items.Add((short)enItemsList.eSuperSpeedRocket);
            _Items.Add((short)enItemsList.eAmmo);
            _Items.Add((short)enItemsList.eSuperShield);
        }

        static private bool _IsItemOutOfRange(int ItemY, float FormHeight)
        {
            return (ItemY >= FormHeight);
        }

        static public int GetRandomItem()
        {
            int RandomItem = clsWorld.RndWorldColor(0, 4);
            return RandomItem;
        }

        static public bool UpdateCoordinates(ref PictureBox Item, float FormHeight)
        {
            if (_IsItemOutOfRange(Item.Location.Y, FormHeight))
            {
                return false;
            }
            else
            {
                float Y = Item.Location.Y;
                float X = Item.Location.X;
                Y += _Speed * _DeltaTime;
                Item.Location = new Point((int)X,  (int)Y);
                return true;
            }
        }



    }
}
