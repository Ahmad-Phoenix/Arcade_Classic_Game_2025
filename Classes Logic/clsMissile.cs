using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A_Game_Arcade
{
    internal class clsMissile
    {
        public float Speed { get; set; }
        public float FPS { get; set; }
        public float DeltaTime { get; set; }
        public bool IsMissileActivated { get; set; }

        public float MissileDamage { get; set; }
        public short MagazineSize { get; set; }

        public clsMissile()
        {
            Speed = 725.0f;
            FPS = 16f / 1000f; // 60 FPS
            DeltaTime = FPS;
            MagazineSize = 50;
        }

        // was class make the error of 1 bulled painted its has been fixed changed to struct or class new
        public class clsMissileCoordinates
        {
            public float X { get; set; }
            public float Y { get; set; }
        }

        public LinkedList<clsMissileCoordinates> Missile = new LinkedList<clsMissileCoordinates>();

        public clsMissileCoordinates MissileCoordinates = new clsMissileCoordinates();

        public void Update(char UpdateType = '-')
        {


            var current = Missile.First;

            while (current != null)
            {
                clsMissileCoordinates value = current.Value;
                if (UpdateType == '-')
                {
                    value.Y -= (Speed * DeltaTime);
                }
                else if (UpdateType == '+')
                {
                    value.Y += (Speed * DeltaTime);
                }

                current.Value = value;
                current = current.Next;
            }
        }

        public void AddAMissile(float x, float y)
        {
            bool IsMagazineEmpty = (Missile.Count == 0);

            if (!IsMagazineEmpty)
            {

                MissileCoordinates.X = x;
                MissileCoordinates.Y = y;
                Missile.AddLast(new clsMissileCoordinates { X = MissileCoordinates.X, Y = MissileCoordinates.Y });
                return;
            }
            else
            {
                MissileCoordinates.X = x;
                MissileCoordinates.Y = y;
                Missile.AddFirst(new clsMissileCoordinates { X = MissileCoordinates.X, Y = MissileCoordinates.Y });
                return;
            }
        }

        public void FlushRocketCache()
        {
            var current = Missile.First;
            while (current != null)
            {
                var ToRemove = current;
                current = current.Next;
                Missile.Remove(ToRemove);
            }
        }

        private void _GetMissileReady(string SoundPath, float X, float Y)
        {
            IsMissileActivated = true;
            AddAMissile(X, Y);
            clsSounds.PlaySoundWav(@SoundPath);
        }

        public bool ShotAMissile(string SoundPath, float X, float Y, bool IsInfinityAmmo = false)
        {
            if (IsInfinityAmmo)
            {
                _GetMissileReady(SoundPath, X, Y);
                return true;
            }
            else if (!IsInfinityAmmo && MagazineSize > 0)
            {
                _GetMissileReady(SoundPath, X, Y);
                MagazineSize--;
                return true;
            }
            else
            {
                return false;
            }
        }

    }

}
