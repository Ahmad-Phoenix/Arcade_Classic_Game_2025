using A_Game_Arcade.Classes_Logic;
using A_Game_Arcade.classes_UI;
using SharpDX.XInput;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Media;
using System.Net.Sockets;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static A_Game_Arcade.clsShipsUI;
using static System.Runtime.CompilerServices.RuntimeHelpers;
using static System.Windows.Forms.AxHost;

namespace A_Game_Arcade
{
    public partial class Game : Form
    {

        private clsGameSettings GameSettings;
        private short _MissileDamage = 0;
        private void RestoreGameSettings(short MissileDamage)
        {
            GameSettings = new clsGameSettings(this);
            PlayerMovment.Start();
            GameLoop.Start();
            EnemyShips.Start();
            GamePad.Start();
            World.Start();

            KeyPreview = true;
            this.KeyDown += Game_KeyDown;
            this.KeyUp += Game_KeyUp;

            lbGameOver.Hide();
            pb_CurrentActiveSuperAmmoItem.Image = null;

            lbCurrentActiveSuperAmmoItem.Hide();
            pb_CurrentActiveSuperAmmoItem.Hide();
            pb_CurrentActiveSuperAmmoItem.Image = Image.FromFile(clsItemUI.SuperSpeedAmmoPicPath);

            lbCurrentActiveSuperShieldItem.Hide();
            pb_CurrentActiveSuperShieldItem.Hide();
            pb_CurrentActiveSuperShieldItem.Image = Image.FromFile(clsItemUI.SuperShieldPicPath);

            GameSettings.PlayerMissiles.MissileDamage = MissileDamage;
        }

        private bool _Save()
        {
            return GameSettings.GameStatistics.Save();
        }

        private void StopTheGame()
        {
            PlayerMovment.Stop();
            GameLoop.Stop();
            EnemyShips.Stop();
            GamePad.Stop();
            World.Stop();
            EnemyMissileUpdater.Stop();
        }

        public Game(short MissileDamage)
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            _MissileDamage = MissileDamage;

            InitializeComponent();

            RestoreGameSettings(_MissileDamage);
            this.FormClosed += FrmGame_EndGameClosed;

        }

        private void ResetEnemyShips()
        {
            GameSettings.EnemyMissiles.FlushRocketCache();

            GameSettings.Enemy.Ship1.RespawnShip(false);
            GameSettings.Enemy.Ship2.RespawnShip(false);
            GameSettings.Enemy.Ship3.RespawnShip(false);
            GameSettings.Enemy.ShipBoss.RespawnShip(true);
        }

        private void GameOver()
        {
            RestoreGameSettings(_MissileDamage);

            GameSettings.PlayerMissiles.FlushRocketCache();

            ResetEnemyShips();

            float TempPlayerShip_X = GameSettings.Player.PlayerShip_X;
            float TempPlayerShip_Y = GameSettings.Player.PlayerShip_Y;

            GameSettings.Player.RespawnShip(ref TempPlayerShip_X, ref TempPlayerShip_Y);

            GameSettings.Player.PlayerShip_X = TempPlayerShip_X;
            GameSettings.Player.PlayerShip_Y = TempPlayerShip_Y;

            lbGameOver.Show();

            EnemyMissileUpdater.Stop();
            EnemyShips.Stop();
            GameLoop.Stop();
            GamePad.Stop();
            PlayerMissileUpdater.Stop();
            PlayerMovment.Stop();
            World.Stop();

            GameSettings.GameStatistics.FlushGameStatisticsCache();
        }

        private bool IsGameOver()
        {
            return (GameSettings.Player.Lives <= 0);
        }

        private void RenderEnemyShipPositions()
        {
            GameSettings.EnemyUI.ShipGraphicsInfoShip1.LeftX =  GameSettings.Enemy.Ship1.LeftX;
            GameSettings.EnemyUI.ShipGraphicsInfoShip1.LeftY =  GameSettings.Enemy.Ship1.LeftY;
            GameSettings.EnemyUI.ShipGraphicsInfoShip1.MidX =   GameSettings.Enemy.Ship1.MidX;
            GameSettings.EnemyUI.ShipGraphicsInfoShip1.MidY =   GameSettings.Enemy.Ship1.MidY;
            GameSettings.EnemyUI.ShipGraphicsInfoShip1.RightX = GameSettings.Enemy.Ship1.RightX;
            GameSettings.EnemyUI.ShipGraphicsInfoShip1.RightY = GameSettings.Enemy.Ship1.RightY;
  
            GameSettings.EnemyUI.ShipGraphicsInfoShip2.LeftX = GameSettings.Enemy.Ship2.LeftX;
            GameSettings.EnemyUI.ShipGraphicsInfoShip2.LeftY = GameSettings.Enemy.Ship2.LeftY;
            GameSettings.EnemyUI.ShipGraphicsInfoShip2.MidX = GameSettings.Enemy.Ship2.MidX;
            GameSettings.EnemyUI.ShipGraphicsInfoShip2.MidY = GameSettings.Enemy.Ship2.MidY;
            GameSettings.EnemyUI.ShipGraphicsInfoShip2.RightX = GameSettings.Enemy.Ship2.RightX;
            GameSettings.EnemyUI.ShipGraphicsInfoShip2.RightY = GameSettings.Enemy.Ship2.RightY;
        
            GameSettings.EnemyUI.ShipGraphicsInfoShip3.LeftX = GameSettings.Enemy.Ship3.LeftX;
            GameSettings.EnemyUI.ShipGraphicsInfoShip3.LeftY = GameSettings.Enemy.Ship3.LeftY;
            GameSettings.EnemyUI.ShipGraphicsInfoShip3.MidX = GameSettings.Enemy.Ship3.MidX;
            GameSettings.EnemyUI.ShipGraphicsInfoShip3.MidY = GameSettings.Enemy.Ship3.MidY;
            GameSettings.EnemyUI.ShipGraphicsInfoShip3.RightX = GameSettings.Enemy.Ship3.RightX;
            GameSettings.EnemyUI.ShipGraphicsInfoShip3.RightY = GameSettings.Enemy.Ship3.RightY;
       
            GameSettings.EnemyUI.ShipGraphicsInfoShipBoss.LeftX = GameSettings.Enemy.ShipBoss.LeftX;
            GameSettings.EnemyUI.ShipGraphicsInfoShipBoss.LeftY = GameSettings.Enemy.ShipBoss.LeftY;
            GameSettings.EnemyUI.ShipGraphicsInfoShipBoss.MidX = GameSettings.Enemy.ShipBoss.MidX;
            GameSettings.EnemyUI.ShipGraphicsInfoShipBoss.MidY = GameSettings.Enemy.ShipBoss.MidY;
            GameSettings.EnemyUI.ShipGraphicsInfoShipBoss.RightX = GameSettings.Enemy.ShipBoss.RightX;
            GameSettings.EnemyUI.ShipGraphicsInfoShipBoss.RightY = GameSettings.Enemy.ShipBoss.RightY;
        }

        private void Game_Paint(object sender, PaintEventArgs e)
        {
            //BufferedGraphicsContext context = BufferedGraphicsManager.Current;
            //BufferedGraphics buffer = context.Allocate(this.CreateGraphics(), this.DisplayRectangle);
            //Graphics g = buffer.Graphics;
            //g.SmoothingMode = SmoothingMode.HighQuality;
            //g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            GameSettings.Player_TimeTillMissileHitDrawFade -= .4f;
            GameSettings.Enemy_TimeTillMissileHitDrawFade -= .4f;

            RenderEnemyShipPositions();

            clsShipsUI.DrawHits(e, ref clsShipsUI.ListDrawedHits, 15f, Brushes.White, Pens.Transparent);
            if (GameSettings.Player_TimeTillMissileHitDrawFade <= 0)
            {
                clsShipsUI.ListDrawedHits.Clear();
            }

            clsShipsUI.DrawHits(e, ref clsShipsUI.ListDrawedHits, - + 15f, Brushes.Red, Pens.Transparent);
            if (GameSettings.Enemy_TimeTillMissileHitDrawFade <= 0)
            {
                clsShipsUI.ListDrawedHits.Clear();
            }

            HandleLevelProgressUI(e);

            GameSettings.PlayerUI.Update(GameSettings.Player, e,LineCap.Triangle, LineCap.Square, 50, Color.Blue, 50);
            clsMissileUI.Move(ref GameSettings.PlayerMissiles.Missile, LineCap.Triangle, LineCap.Square, e);

            clsWorldUI.Move(ref GameSettings.WorldStars.Stars, (int)GameSettings.FormHeight, LineCap.Round, LineCap.Round, e);

            this.DoubleBuffered = true;
            //buffer.Render();
            //buffer.Dispose();
        }

        private void HandleLevelProgressUI(PaintEventArgs e)
        {
            if (GameSettings.Enemy.ShipBoss.IsKilled)
            {
                ChangeWorldGameColor();
            }

            if (!GameSettings.GameLevels.HasAchievedLevelTargets())
            {
                if (!GameSettings.IsBossLevel)
                {
                    GameSettings.EnemyUI.ResetProgressBarHealth(GameSettings.Enemy.ShipBoss , GameSettings.EnemyUI.ShipGraphicsInfoShipBoss.ProgressHealthBar);

                    ResetEnemyShips();
                    this.Controls.Add(GameSettings.EnemyUI.ShipGraphicsInfoShip1.ProgressHealthBar);
                    this.Controls.Add(GameSettings.EnemyUI.ShipGraphicsInfoShip2.ProgressHealthBar);
                    this.Controls.Add(GameSettings.EnemyUI.ShipGraphicsInfoShip3.ProgressHealthBar);
                    this.Controls.Remove(GameSettings.EnemyUI.ShipGraphicsInfoShipBoss.ProgressHealthBar);
                    GameSettings.GameLevels.Reset();
                    GameSettings.IsBossLevel = true;
                }
                GameSettings.EnemyUI.UpdateShipsUI(GameSettings.Enemy, e);
                clsMissileUI.Move(ref GameSettings.EnemyMissiles.Missile, LineCap.Square, LineCap.Triangle, e);

            }
            else
            {
                GameSettings.Enemy.ShipBoss.IsKilled = false;
                if (GameSettings.IsBossLevel)
                {
                    ResetEnemyShips();
                    this.Controls.Remove(GameSettings.EnemyUI.ShipGraphicsInfoShip1.ProgressHealthBar);
                    this.Controls.Remove(GameSettings.EnemyUI.ShipGraphicsInfoShip2.ProgressHealthBar);
                    this.Controls.Remove(GameSettings.EnemyUI.ShipGraphicsInfoShip3.ProgressHealthBar);
                    this.Controls.Add(GameSettings.EnemyUI.ShipGraphicsInfoShipBoss.ProgressHealthBar);
                    GameSettings.IsBossLevel = false;
                }
                GameSettings.EnemyUI.UpdateBossShipUI(GameSettings.Enemy, e);
                clsMissileUI.Move(ref GameSettings.EnemyMissiles.Missile, LineCap.Square, LineCap.Triangle, e);
            }
        }

        private bool ShotAPlayerMissile(string SoundPath, float X, float Y, bool IsInfinityAmmo = false, KeyEventArgs e = null)
        {
            if (e == null)
            {
                e = new KeyEventArgs(Keys.F);
            }

            if (e.KeyCode == Keys.F)
            {
                PlayerMissileUpdater.Start();

                if (IsInfinityAmmo)
                {
                    GameSettings.PlayerMissiles.ShotAMissile(SoundPath, X, Y, true);
                    return true;
                }
                else if (GameSettings.PlayerMissiles.MagazineSize > 0)
                {
                    GameSettings.PlayerMissiles.ShotAMissile(SoundPath, X, Y, false);
                    return true;
                }
            }

            return false;
        }

        private void ShotAnEnemyMissile(bool IsBossShip)
        {

            int ShipIndex = GameSettings.Enemy.AddRndMissile(ref GameSettings.Enemy.EnemyShipsCoordinates, IsBossShip);
            GameSettings.EnemyMissiles.ShotAMissile(GameSettings.SoundShotMissilePath, GameSettings.Enemy.EnemyShipsCoordinates[ShipIndex].X, GameSettings.Enemy.EnemyShipsCoordinates[ShipIndex].Y + 100, true);

            GameSettings.EnemyMissiles.IsMissileActivated = true;
            EnemyMissileUpdater.Start();
            this.Refresh();
        }

        private void ShipDestroyedCount(clsShips.clsShip EnemyShip)
        {
            if (EnemyShip.IsKilled)
            {
                GameSettings.GameLevels.CurrentTargets++;
                GameSettings.GameStatistics.ShipsDestroyed++;
            }
        }

        private void UpdatePlayerLives()
        {
            GameSettings.Player.Lives -= 1;
            GameSettings.Player.IsKilled = false;
        }

        private void CountAPlayerDeath()
        {
            if (GameSettings.Player.IsKilled)
            {
                UpdatePlayerLives();
                GameSettings.GameStatistics.PlayerDeaths += 1;
            }
        }

        private void CountAScore(float Score)
        {
            GameSettings.GameStatistics.TotalScore += Score;
        }

        private void CountAHit()
        {
            GameSettings.GameStatistics.TotalHits += 1;
        }

        private void StatisticsCountUI()
        {
            lbCurrentTarget.Text = $"Target<{GameSettings.GameLevels.CurrentTargets.ToString()}/{GameSettings.GameLevels.TotalTargetsPerLevel.ToString()}>";
            lbScores.Text = $"Scores<{GameSettings.GameStatistics.TotalScore.ToString()}>";
            lbPlayerLives.Text = $"Lives<{GameSettings.Player.Lives.ToString()}>";
            lbTotalDestored.Text = $"Destored<{GameSettings.GameStatistics.ShipsDestroyed.ToString()}>";
            lbAmmo.Text = $"{GameSettings.PlayerMissiles.MagazineSize.ToString()}";
        }

        private void HandleDamage(clsShips.clsShip EnemyShip)
        {
            EnemyShip.Hit(GameSettings.PlayerMissiles.MissileDamage);

            if (EnemyShip.IsKilled)
            {
                GameSettings.GameStatistics.BossShipsDestroyed++;
            }
        }

        private void HandleHealthBar()
        {
            UpdateProgressBarHealth(GameSettings.Enemy.Ship1, GameSettings.EnemyUI.ShipGraphicsInfoShip1.ProgressHealthBar);
            UpdateProgressBarHealth(GameSettings.Enemy.Ship2, GameSettings.EnemyUI.ShipGraphicsInfoShip2.ProgressHealthBar);
            UpdateProgressBarHealth(GameSettings.Enemy.Ship3, GameSettings.EnemyUI.ShipGraphicsInfoShip3.ProgressHealthBar);
            UpdateProgressBarHealth(GameSettings.Enemy.ShipBoss, GameSettings.EnemyUI.ShipGraphicsInfoShipBoss.ProgressHealthBar);
        }

        private void UpdateProgressBarHealth(clsShips.clsShip EnemyShip, ProgressBar EnemyBar)
        {
            EnemyBar.Value = Math.Max(0, (int)EnemyShip.Health());
        }

        private void ChangeWorldGameColor()
        {
            this.BackColor = GameSettings.WorldStars.colors[clsWorld.RndWorldColor(0, 6)];
        }
        
        private bool ActivateCurrentItemEffect()
        {
            GameSettings.ItemUI.IsTakeByPlayer = true;

            switch (GameSettings.ItemUI.CurrentItemType)
            {
                case (int)clsItem.enItemsList.eHealth:
                    {
                        clsItem.IsHealthItemActive = true;
                        return true;
                    }
                case (int)clsItem.enItemsList.eSuperSpeedRocket:
                    {
                        SuperPowerTimer.Start();
                        clsItem.IsSuperSpeedRocketItemActive = true;
                        return true;
                    }
                case (int)clsItem.enItemsList.eAmmo:
                    {
                        clsItem.IsAmmoItemActive = true;
                        return true;
                    }
                case (int)clsItem.enItemsList.eSuperShield:
                    {
                        SuperPowerTimer.Start();
                        clsItem.IsSuperShield = true;
                        return true;
                    }
                default:
                    {
                        return false;
                    }
            }
        }

        private void EnableSelectedItem()
        {
            if (clsItem.IsHealthItemActive)
            {
                GameSettings.Player.HealthBar += clsItem.HealthIncreaseBy(15);
                if (GameSettings.Player.HealthBar > GameSettings.PlayerUI.ProgressHealthBar.Maximum)
                {
                    GameSettings.Player.HealthBar = GameSettings.PlayerUI.ProgressHealthBar.Maximum;
                }
                GameSettings.PlayerUI.UpdateProgressBarHealth((int)GameSettings.Player.HealthBar, GameSettings.PlayerUI.ProgressHealthBar);
                clsItem.IsHealthItemActive = false;
            }
            if (clsItem.IsSuperSpeedRocketItemActive)
            {
                if (clsItem.Interval_SuperSpeedRocket_TimeItemLast > 0)
                {
                    ShotAPlayerMissile(GameSettings.SoundShotMissilePath, GameSettings.Player.PlayerShip_Y, GameSettings.Player.PlayerShip_X, true);
                    lbCurrentActiveSuperAmmoItem.Show();
                    pb_CurrentActiveSuperAmmoItem.Show();
                    lbCurrentActiveSuperAmmoItem.Text = $"SuperAmmo Time Left<{clsItem.Interval_SuperSpeedRocket_TimeItemLast.ToString()}>";
                }
                else
                {
                    clsItem.Interval_SuperSpeedRocket_TimeItemLast = 10;
                    clsItem.IsSuperSpeedRocketItemActive = false;
                    lbCurrentActiveSuperAmmoItem.Hide();
                    pb_CurrentActiveSuperAmmoItem.Hide();
                }
            }
            if (clsItem.IsAmmoItemActive)
            {
                GameSettings.PlayerMissiles.MagazineSize += clsItem.AmmoIncreaseBy(10);
                if (GameSettings.PlayerMissiles.MagazineSize > GameSettings.MaxMagazineSize)
                {
                    GameSettings.PlayerMissiles.MagazineSize = GameSettings.MaxMagazineSize;
                }
                clsItem.IsAmmoItemActive = false;
            }
            if (clsItem.IsSuperShield)
            {
                if (clsItem.Interval_SuperShield_TimeItemLast > 0)
                {
                    lbCurrentActiveSuperShieldItem.Show();
                    pb_CurrentActiveSuperShieldItem.Show();
                    lbCurrentActiveSuperShieldItem.Text = $"SuperShield Time Left<{clsItem.Interval_SuperShield_TimeItemLast.ToString()}>";
                }
                else
                {
                    clsItem.Interval_SuperShield_TimeItemLast = 10;
                    clsItem.IsSuperShield = false;
                    lbCurrentActiveSuperShieldItem.Hide();
                    pb_CurrentActiveSuperShieldItem.Hide();
                }
            }

            if (!clsItem.IsSuperShield && !clsItem.IsSuperSpeedRocketItemActive)
            {
                SuperPowerTimer.Stop();
            }
        }

        private void HandlItemsCollision()
        {
            Rectangle ItemRect = new Rectangle(pb_Item.Location.Y, pb_Item.Location.X, 70, 70);

            bool IsHit = ItemRect.IntersectsWith(GameSettings.Player.PlayerRect);

            if (IsHit)
            {
                ActivateCurrentItemEffect();
            }
            EnableSelectedItem();
            GameSettings.ItemUI.Update(ref pb_Item, Width, GameSettings.FormHeight);
        }

        private void HandlPlayerMissileCollision()
        {

            if (!GameSettings.PlayerMissiles.IsMissileActivated || GameSettings.PlayerMissiles.Missile.Count() == 0)
                return;

            var current = GameSettings.PlayerMissiles.Missile.First;

            while (current != null)
            {

                var Missile = current.Value;

                Rectangle MissileRect = new Rectangle((int)Missile.X, (int)Missile.Y, 70, 70);

                bool DetectShip1Hit = A_Game_Arcade.Classes_Logic.clsPlayerCollision.DetectShipCollision(MissileRect, GameSettings.Enemy.Ship1);

                bool DetectShip2Hit = A_Game_Arcade.Classes_Logic.clsPlayerCollision.DetectShipCollision(MissileRect, GameSettings.Enemy.Ship2);

                bool DetectShip3Hit = A_Game_Arcade.Classes_Logic.clsPlayerCollision.DetectShipCollision(MissileRect, GameSettings.Enemy.Ship3);

                bool DetectBossShipHit = A_Game_Arcade.Classes_Logic.clsPlayerCollision.DetectShipCollision(MissileRect, GameSettings.Enemy.ShipBoss);


                if (DetectShip1Hit || DetectShip2Hit || DetectShip3Hit || DetectBossShipHit)
                {
                    CountAScore(GameSettings.IncrementsScore);
                    CountAHit();

                    string AssemblyDirectory = AppDomain.CurrentDomain.BaseDirectory;

                    string ProjectRoot = Path.GetFullPath(Path.Combine(AssemblyDirectory, @"..\..\"));

                    clsSounds.PlaySoundWav(Path.Combine(ProjectRoot, "Game_Audio", "Damage_Sound.wav"));

                    GameSettings.Player_TimeTillMissileHitDrawFade = 30;

                    if (DetectShip1Hit)
                    {
                        HandleDamage(GameSettings.Enemy.Ship1);
                        ShipDestroyedCount(GameSettings.Enemy.Ship1);
                    }

                    if (DetectShip2Hit)
                    {
                        HandleDamage(GameSettings.Enemy.Ship2);
                        ShipDestroyedCount(GameSettings.Enemy.Ship2);
                    }

                    if (DetectShip3Hit)
                    {
                        HandleDamage(GameSettings.Enemy.Ship3);
                        ShipDestroyedCount(GameSettings.Enemy.Ship3);
                    }


                    if (DetectBossShipHit)
                    {
                        HandleDamage(GameSettings.Enemy.ShipBoss);
                        ShipDestroyedCount(GameSettings.Enemy.ShipBoss);
                    }

                    HandleHealthBar();

                    clsShipsUI.UnDrawHitTemp.X = MissileRect.X;
                    clsShipsUI.UnDrawHitTemp.Y = MissileRect.Y;

                    clsShipsUI.ListDrawedHits.Add(clsShipsUI.UnDrawHitTemp);

                    var toRemove = current;
                    current = current.Next;
                    GameSettings.PlayerMissiles.Missile.Remove(toRemove);

                    if (GameSettings.PlayerMissiles.Missile.Count() == 0)
                    {
                        GameSettings.PlayerMissiles.IsMissileActivated = false;
                        PlayerMissileUpdater.Stop();
                    }

                    this.Refresh();
                    return;
                }
                else if (Missile.Y <= 0)
                {
                    var toRemove = current;
                    current = current.Next;
                    GameSettings.PlayerMissiles.Missile.Remove(toRemove);
                }
                else
                {
                    current = current.Next;
                }

            }

            GameSettings.PlayerMissiles.Update();

            if (GameSettings.PlayerMissiles.Missile.Count() <= 0)
            {
                GameSettings.PlayerMissiles.IsMissileActivated = false;
                PlayerMissileUpdater.Stop();

            }
        }

        private void HandlEnemyMissileCollision()
        {


            if (!GameSettings.EnemyMissiles.IsMissileActivated || GameSettings.EnemyMissiles.Missile.Count() == 0)
                return;

            var current = GameSettings.EnemyMissiles.Missile.First;

            while (current != null)
            {

                var Missile = current.Value;

                Rectangle MissileRect = new Rectangle((int)Missile.Y, (int)Missile.X, 50, 50);

                bool IsHit = MissileRect.IntersectsWith(GameSettings.Player.PlayerRect);

                if (IsHit && !clsItem.IsSuperShield)
                {
                    CountAPlayerDeath();
                    CountAScore(GameSettings.DecrementScore);

                    GameSettings.Enemy_TimeTillMissileHitDrawFade = 30;

                    GameSettings.Player.Hit(GameSettings.PlayerMissiles.MissileDamage);
                    GameSettings.PlayerUI.ProgressHealthBar.Value = Math.Max(0, (int)GameSettings.Player.HealthBar);

                    clsShipsUI.UnDrawHitTemp.X = Missile.X;
                    clsShipsUI.UnDrawHitTemp.Y = Missile.Y;

                    clsShipsUI.ListDrawedHits.Add(clsShipsUI.UnDrawHitTemp);

                    var toRemove = current;
                    current = current.Next;
                    GameSettings.EnemyMissiles.Missile.Remove(toRemove);

                    if (GameSettings.EnemyMissiles.Missile.Count() == 0)
                    {
                        GameSettings.EnemyMissiles.IsMissileActivated = false;
                        EnemyMissileUpdater.Stop();
                    }

                    this.Refresh();
                    return;
                }
                else if (Missile.Y >= GameSettings.FormHeight)
                {
                    var toRemove = current;
                    current = current.Next;
                    GameSettings.EnemyMissiles.Missile.Remove(toRemove);
                }
                else
                {
                    current = current.Next;
                }

            }

            GameSettings.EnemyMissiles.Update('+');

            if (GameSettings.EnemyMissiles.Missile.Count() <= 0)
            {
                GameSettings.EnemyMissiles.IsMissileActivated = false;
                EnemyMissileUpdater.Stop();

            }
        }

        private void PlayerMissileUpdater_Tick(object sender, EventArgs e)
        {
            HandlPlayerMissileCollision();
            this.Invalidate();
        }

        private void EnemyMissileUpdater_Tick_1(object sender, EventArgs e)
        {
            HandlEnemyMissileCollision();
            this.Invalidate();
        }

        private void GameLoop_Tick(object sender, EventArgs e)
        {

            GameSettings.Enemy.Ship1.Move(GameSettings.FormHeight);
            GameSettings.Enemy.Ship2.Move(GameSettings.FormHeight);
            GameSettings.Enemy.Ship3.Move(GameSettings.FormHeight);
            this.Invalidate();
        }

        private void IsWithinBounds()
        {
            if (GameSettings.Player.PlayerShip_X < 35)
                GameSettings.Bounds.Up = true;
            else
                GameSettings.Bounds.Up = false;

            if (GameSettings.Player.PlayerShip_Y >= GameSettings.FormWidth - 65)
                GameSettings.Bounds.Right = true;
            else
                GameSettings.Bounds.Right = false;

            if (GameSettings.Player.PlayerShip_X >= GameSettings.FormHeight - 180)
                GameSettings.Bounds.Down = true;
            else
                GameSettings.Bounds.Down = false;

            if (GameSettings.Player.PlayerShip_Y < 35)
                GameSettings.Bounds.Left = true;
            else
                GameSettings.Bounds.Left = false;
        }

        private void PlayerMovment_Tick(object sender, EventArgs e)
        {
            IsWithinBounds();

            float speed = 730.0f;
            float deltaTime = (float)PlayerMovment.Interval / 1000f;

            float WalkSpeed =  speed * deltaTime;

            if (GameSettings.PlayerBtns.PlayerShipUp)
            {
                if (GameSettings.Bounds.Up)
                    return;

                GameSettings.Player.PlayerShip_X -= WalkSpeed;
            }
            if (GameSettings.PlayerBtns.PlayerShipRight)
            {
                if (GameSettings.Bounds.Right)
                    return;

                GameSettings.Player.PlayerShip_Y += WalkSpeed;
            }
            if (GameSettings.PlayerBtns.PlayerShipDown)
            {
                if (GameSettings.Bounds.Down)
                    return;

                GameSettings.Player.PlayerShip_X += WalkSpeed;
            }
            if (GameSettings.PlayerBtns.PlayerShipLeft)
            {
                if (GameSettings.Bounds.Left)
                    return;

                GameSettings.Player.PlayerShip_Y -= WalkSpeed;
            }


        }

        private void Game_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up)
            {
                GameSettings.PlayerBtns.PlayerShipUp = true;
            }
            if (e.KeyCode == Keys.Right)
            {
                GameSettings.PlayerBtns.PlayerShipRight = true;
            }
            if (e.KeyCode == Keys.Down)
            {
                GameSettings.PlayerBtns.PlayerShipDown = true;
            }
            if (e.KeyCode == Keys.Left)
            {
                GameSettings.PlayerBtns.PlayerShipLeft = true;
            }

            if (!GameSettings.PlayerBtns.PlayerShipShoot)
            {
                GameSettings.PlayerBtns.PlayerShipShoot = true;
                ShotAPlayerMissile(GameSettings.SoundShotMissilePath, GameSettings.Player.PlayerShip_Y, GameSettings.Player.PlayerShip_X, false, e);
            }

            // removed later
            if (e.KeyCode == Keys.Enter)
            {
                _Save();
                RestoreGameSettings(_MissileDamage);
            }


        }
        
        private void FrmGame_EndGameClosed(object sender, FormClosedEventArgs e)
        {
            _Save();
            RestoreGameSettings(_MissileDamage);
            StopTheGame();
            this.Close();
        }

        private void Game_KeyUp(object sender, KeyEventArgs e)
        {
            GameSettings.PlayerBtns.PlayerShipShoot = false;
            if (e.KeyCode == Keys.Up)
            {
                GameSettings.PlayerBtns.PlayerShipUp = false;
            }
            if (e.KeyCode == Keys.Right)
            {
                GameSettings.PlayerBtns.PlayerShipRight = false;
            }
            if (e.KeyCode == Keys.Down)
            {
                GameSettings.PlayerBtns.PlayerShipDown = false;
            }
            if (e.KeyCode == Keys.Left)
            {
                GameSettings.PlayerBtns.PlayerShipLeft = false;
            }
        }

        private void EnemyShips_Tick(object sender, EventArgs e)
        {

            if (!GameSettings.GameLevels.HasAchievedLevelTargets())
                ShotAnEnemyMissile(false);
            else
                ShotAnEnemyMissile(true);
        }

        private void GamePad_Tick(object sender, EventArgs e)
        {
            if (GameSettings.controller.IsConnected)
            {
                const float FPS_IS_60 = 16f / 1000f;
                float speed = 720.0f;
                float deltaTime = FPS_IS_60;

                float WalkSpeed = speed * deltaTime;

                var state = GameSettings.controller.GetState();

                if (state.Gamepad.Buttons.HasFlag(GamepadButtonFlags.DPadUp))
                {
                    if (GameSettings.Bounds.Up)
                        return;

                    GameSettings.Player.PlayerShip_X -= WalkSpeed;
                }

                if (state.Gamepad.Buttons.HasFlag(GamepadButtonFlags.DPadRight))
                {
                    if (GameSettings.Bounds.Right)
                        return;
                    GameSettings.Player.PlayerShip_Y += WalkSpeed;
                }

                if (state.Gamepad.Buttons.HasFlag(GamepadButtonFlags.DPadDown))
                {
                    if (GameSettings.Bounds.Down)
                        return;

                    GameSettings.Player.PlayerShip_X += WalkSpeed;
                }

                if (state.Gamepad.Buttons.HasFlag(GamepadButtonFlags.DPadLeft))
                {
                    if (GameSettings.Bounds.Left)
                        return;

                    GameSettings.Player.PlayerShip_Y -= WalkSpeed;
                }

                if (state.Gamepad.Buttons.HasFlag(GamepadButtonFlags.X))
                {
                    ShotAPlayerMissile(GameSettings.SoundShotMissilePath, GameSettings.Player.PlayerShip_Y, GameSettings.Player.PlayerShip_X, false);
                }
            }
        }

        private void World_Tick(object sender, EventArgs e)
        {
            GameSettings.Enemy.ShipBoss.MoveRight(GameSettings.FormWidth);
            GameSettings.WorldStars.AddAStar((int)GameSettings.FormWidth, (int)FontHeight);
            GameSettings.WorldStars.Update();
            StatisticsCountUI();
            HandlItemsCollision();
            if (IsGameOver())
                GameOver();
        }

        private void RocketTimer_Tick(object sender, EventArgs e)
        {
            if (clsItem.IsSuperSpeedRocketItemActive)
                clsItem.Interval_SuperSpeedRocket_TimeItemLast -= 1;

            if (clsItem.IsSuperShield)
                clsItem.Interval_SuperShield_TimeItemLast -= 1;
        }

        private void Game_Load(object sender, EventArgs e)
        {

        }
    }
}