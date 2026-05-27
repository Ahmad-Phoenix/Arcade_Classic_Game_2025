using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A_Game_Arcade.Classes_Logic
{
    internal class clsPlayerCollision
    {
        static public bool DetectShipCollision(Rectangle MissileRect, clsShips.clsShip EnemyShip)
        {
            bool IsHit =
                    MissileRect.IntersectsWith(EnemyShip.RectLeft) ||
                    MissileRect.IntersectsWith(EnemyShip.RectMid) ||
                    MissileRect.IntersectsWith(EnemyShip.RectRight);

            return IsHit;
        }
    }
}
