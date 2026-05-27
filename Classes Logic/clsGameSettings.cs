using A_Game_Arcade.classes_UI;
using SharpDX.XInput;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A_Game_Arcade.Classes_Logic
{
    internal class clsGameSettings
    {
        public clsMissile PlayerMissiles = new clsMissile();
        public clsPLayer Player = new clsPLayer();
        public clsPlayerUI PlayerUI = new clsPlayerUI();
        public clsGameLevels GameLevels = new clsGameLevels();
        public clsMissile EnemyMissiles = new clsMissile();
        public clsShips Enemy = new clsShips();
        public clsShipsUI EnemyUI = new clsShipsUI();
        public clsItemUI ItemUI = new clsItemUI();

        public clsWorld WorldStars = new clsWorld();
        public clsGameStatistics GameStatistics = new clsGameStatistics();

        public Controller controller;

        public stPlayerBtns PlayerBtns = new stPlayerBtns();
        public struct stPlayerBtns
        {
            public bool PlayerShipUp;
            public bool PlayerShipRight;
            public bool PlayerShipDown;
            public bool PlayerShipLeft;
            public bool PlayerShipShoot;
        }

        public struct stBounds
        {
            public bool Up, Down, Left, Right;
        }

        public stBounds Bounds = new stBounds();

        public float FormWidth;
        public float FormHeight;

        public float Player_TimeTillMissileHitDrawFade;
        public float Enemy_TimeTillMissileHitDrawFade;
        public short IncrementsScore;
        public short DecrementScore;
        public short MaxMagazineSize;
        public bool IsBossLevel = false;

        public string SoundShotMissilePath;

        public clsGameSettings(Form GameForm)
        {
        string AssemblyDirectory = AppDomain.CurrentDomain.BaseDirectory;

        string ProjectRoot = Path.GetFullPath(Path.Combine(AssemblyDirectory, @"..\..\"));

        SoundShotMissilePath = Path.Combine(ProjectRoot, "Game_Audio", "Enemy_Shot_Sonud.wav");

            controller = new Controller(UserIndex.One);

            const byte MaxGameLevels = 5;
            GameLevels.TotalGameLevels = MaxGameLevels;
            GameLevels.TotalTargetsPerLevel = 1;

            GameForm.Controls.Add(PlayerUI.ProgressHealthBar);
            PlayerUI.ProgressHealthBar.Visible = true;

            Player.Lives = 3;


            GameForm.Controls.Add(EnemyUI.ShipGraphicsInfoShip1.ProgressHealthBar);
            EnemyUI.ShipGraphicsInfoShip1.ProgressHealthBar.Visible = true;

            GameForm.Controls.Add(EnemyUI.ShipGraphicsInfoShip2.ProgressHealthBar);
            EnemyUI.ShipGraphicsInfoShip2.ProgressHealthBar.Visible = true;

            GameForm.Controls.Add(EnemyUI.ShipGraphicsInfoShip3.ProgressHealthBar);
            EnemyUI.ShipGraphicsInfoShip3.ProgressHealthBar.Visible = true;

            GameForm.Controls.Add(EnemyUI.ShipGraphicsInfoShipBoss.ProgressHealthBar);
            EnemyUI.ShipGraphicsInfoShipBoss.ProgressHealthBar.Visible = true;

            GameForm.MaximumSize = new System.Drawing.Size((int)FormWidth, (int)FormHeight);

            const float Damage = 3.35f;
            PlayerMissiles.IsMissileActivated = false;
            PlayerMissiles.MissileDamage = Damage;

            const float FPS60 = 16f / 1000f;
            const float MissileSpeed = 840f;
            PlayerMissiles.FPS = FPS60;
            PlayerMissiles.Speed = MissileSpeed;
            PlayerMissiles.DeltaTime = PlayerMissiles.FPS;

            MaxMagazineSize = 50;
            PlayerMissiles.MagazineSize = MaxMagazineSize;

            PlayerBtns.PlayerShipUp = false;
            PlayerBtns.PlayerShipRight = false;
            PlayerBtns.PlayerShipDown = false;
            PlayerBtns.PlayerShipLeft = false;
            PlayerBtns.PlayerShipShoot = false;

            const short MaxPlayerLivesPerRound = 3;
            Player.Lives = MaxPlayerLivesPerRound;

            Player.PlayerShip_X = 460;
            Player.PlayerShip_Y = 460;

            EnemyMissiles.IsMissileActivated = false;
            EnemyMissiles.MissileDamage = Damage;

            Enemy.Ship1.LeftX = EnemyUI.ShipGraphicsInfoShip1.LeftX;
            Enemy.Ship1.LeftY = EnemyUI.ShipGraphicsInfoShip1.LeftY;
            Enemy.Ship1.MidX = EnemyUI.ShipGraphicsInfoShip1.MidX;
            Enemy.Ship1.MidY = EnemyUI.ShipGraphicsInfoShip1.MidY;
            Enemy.Ship1.RightX = EnemyUI.ShipGraphicsInfoShip1.RightX;
            Enemy.Ship1.RightY = EnemyUI.ShipGraphicsInfoShip1.RightY;

            Enemy.Ship2.LeftX = EnemyUI.ShipGraphicsInfoShip2.LeftX;
            Enemy.Ship2.LeftY = EnemyUI.ShipGraphicsInfoShip2.LeftY;
            Enemy.Ship2.MidX = EnemyUI.ShipGraphicsInfoShip2.MidX;
            Enemy.Ship2.MidY = EnemyUI.ShipGraphicsInfoShip2.MidY;
            Enemy.Ship2.RightX = EnemyUI.ShipGraphicsInfoShip2.RightX;
            Enemy.Ship2.RightY = EnemyUI.ShipGraphicsInfoShip2.RightY;

            Enemy.Ship3.LeftX = EnemyUI.ShipGraphicsInfoShip3.LeftX;
            Enemy.Ship3.LeftY = EnemyUI.ShipGraphicsInfoShip3.LeftY;
            Enemy.Ship3.MidX = EnemyUI.ShipGraphicsInfoShip3.MidX;
            Enemy.Ship3.MidY = EnemyUI.ShipGraphicsInfoShip3.MidY;
            Enemy.Ship3.RightX = EnemyUI.ShipGraphicsInfoShip3.RightX;
            Enemy.Ship3.RightY = EnemyUI.ShipGraphicsInfoShip3.RightY;

            Enemy.ShipBoss.LeftX = EnemyUI.ShipGraphicsInfoShipBoss.LeftX;
            Enemy.ShipBoss.LeftY = EnemyUI.ShipGraphicsInfoShipBoss.LeftY;
            Enemy.ShipBoss.MidX = EnemyUI.ShipGraphicsInfoShipBoss.MidX;
            Enemy.ShipBoss.MidY = EnemyUI.ShipGraphicsInfoShipBoss.MidY;
            Enemy.ShipBoss.RightX = EnemyUI.ShipGraphicsInfoShipBoss.RightX;
            Enemy.ShipBoss.RightY = EnemyUI.ShipGraphicsInfoShipBoss.RightY;

            Bounds.Up = false;
            Bounds.Left = false;
            Bounds.Down = false;
            Bounds.Right = false;

            EnemyMissiles.FPS = FPS60;
            EnemyMissiles.Speed = MissileSpeed;
            EnemyMissiles.DeltaTime = PlayerMissiles.FPS;

            WorldStars.Speed = 720f;
            WorldStars.FPS = FPS60;
            WorldStars.DeltaTime = WorldStars.FPS;

            clsItem.Interval_SuperSpeedRocket_TimeItemLast = 10;
            clsItem.Interval_SuperShield_TimeItemLast = 10;

            FormWidth = 1400;
            FormHeight = 900;

            Player_TimeTillMissileHitDrawFade = 0;
            Enemy_TimeTillMissileHitDrawFade = 0;
            IncrementsScore = 15;
            DecrementScore = -15;
            MaxMagazineSize = 50;
            IsBossLevel = false;
        }

    }
}
