namespace A_Game_Arcade
{
    partial class Game
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.PlayerMissileUpdater = new System.Windows.Forms.Timer(this.components);
            this.GameLoop = new System.Windows.Forms.Timer(this.components);
            this.PlayerMovment = new System.Windows.Forms.Timer(this.components);
            this.EnemyMissileUpdater = new System.Windows.Forms.Timer(this.components);
            this.EnemyShips = new System.Windows.Forms.Timer(this.components);
            this.GamePad = new System.Windows.Forms.Timer(this.components);
            this.World = new System.Windows.Forms.Timer(this.components);
            this.lbScores = new System.Windows.Forms.Label();
            this.lbTotalDestored = new System.Windows.Forms.Label();
            this.lbPlayerLives = new System.Windows.Forms.Label();
            this.lbGameOver = new System.Windows.Forms.Label();
            this.lbCurrentTarget = new System.Windows.Forms.Label();
            this.SuperPowerTimer = new System.Windows.Forms.Timer(this.components);
            this.lbAmmo = new System.Windows.Forms.Label();
            this.lbCurrentActiveSuperAmmoItem = new System.Windows.Forms.Label();
            this.lbCurrentActiveSuperShieldItem = new System.Windows.Forms.Label();
            this.pb_CurrentActiveSuperShieldItem = new System.Windows.Forms.PictureBox();
            this.pb_CurrentActiveSuperAmmoItem = new System.Windows.Forms.PictureBox();
            this.pb_Item = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pb_CurrentActiveSuperShieldItem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_CurrentActiveSuperAmmoItem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_Item)).BeginInit();
            this.SuspendLayout();
            // 
            // PlayerMissileUpdater
            // 
            this.PlayerMissileUpdater.Interval = 16;
            this.PlayerMissileUpdater.Tick += new System.EventHandler(this.PlayerMissileUpdater_Tick);
            // 
            // GameLoop
            // 
            this.GameLoop.Interval = 16;
            this.GameLoop.Tick += new System.EventHandler(this.GameLoop_Tick);
            // 
            // PlayerMovment
            // 
            this.PlayerMovment.Interval = 16;
            this.PlayerMovment.Tick += new System.EventHandler(this.PlayerMovment_Tick);
            // 
            // EnemyMissileUpdater
            // 
            this.EnemyMissileUpdater.Interval = 16;
            this.EnemyMissileUpdater.Tick += new System.EventHandler(this.EnemyMissileUpdater_Tick_1);
            // 
            // EnemyShips
            // 
            this.EnemyShips.Interval = 1384;
            this.EnemyShips.Tick += new System.EventHandler(this.EnemyShips_Tick);
            // 
            // GamePad
            // 
            this.GamePad.Interval = 1;
            this.GamePad.Tick += new System.EventHandler(this.GamePad_Tick);
            // 
            // World
            // 
            this.World.Interval = 16;
            this.World.Tick += new System.EventHandler(this.World_Tick);
            // 
            // lbScores
            // 
            this.lbScores.AutoSize = true;
            this.lbScores.BackColor = System.Drawing.Color.Transparent;
            this.lbScores.Font = new System.Drawing.Font("Marlett", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbScores.Location = new System.Drawing.Point(1082, 80);
            this.lbScores.Name = "lbScores";
            this.lbScores.Size = new System.Drawing.Size(149, 39);
            this.lbScores.TabIndex = 0;
            this.lbScores.Text = "Scores 0";
            // 
            // lbTotalDestored
            // 
            this.lbTotalDestored.AutoSize = true;
            this.lbTotalDestored.BackColor = System.Drawing.Color.Transparent;
            this.lbTotalDestored.Font = new System.Drawing.Font("Marlett", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalDestored.Location = new System.Drawing.Point(1082, 135);
            this.lbTotalDestored.Name = "lbTotalDestored";
            this.lbTotalDestored.Size = new System.Drawing.Size(179, 39);
            this.lbTotalDestored.TabIndex = 1;
            this.lbTotalDestored.Text = "Destored 0";
            // 
            // lbPlayerLives
            // 
            this.lbPlayerLives.AutoSize = true;
            this.lbPlayerLives.BackColor = System.Drawing.Color.Transparent;
            this.lbPlayerLives.Font = new System.Drawing.Font("Marlett", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPlayerLives.Location = new System.Drawing.Point(1082, 27);
            this.lbPlayerLives.Name = "lbPlayerLives";
            this.lbPlayerLives.Size = new System.Drawing.Size(123, 39);
            this.lbPlayerLives.TabIndex = 2;
            this.lbPlayerLives.Text = "Lives 3";
            // 
            // lbGameOver
            // 
            this.lbGameOver.AutoSize = true;
            this.lbGameOver.BackColor = System.Drawing.Color.Turquoise;
            this.lbGameOver.Font = new System.Drawing.Font("Segoe UI Black", 100F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbGameOver.ForeColor = System.Drawing.Color.Red;
            this.lbGameOver.Location = new System.Drawing.Point(198, 105);
            this.lbGameOver.Name = "lbGameOver";
            this.lbGameOver.Size = new System.Drawing.Size(878, 177);
            this.lbGameOver.TabIndex = 3;
            this.lbGameOver.Text = "GAME OVER";
            this.lbGameOver.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbCurrentTarget
            // 
            this.lbCurrentTarget.AutoSize = true;
            this.lbCurrentTarget.BackColor = System.Drawing.Color.Transparent;
            this.lbCurrentTarget.Font = new System.Drawing.Font("Marlett", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCurrentTarget.Location = new System.Drawing.Point(1082, 188);
            this.lbCurrentTarget.Name = "lbCurrentTarget";
            this.lbCurrentTarget.Size = new System.Drawing.Size(279, 39);
            this.lbCurrentTarget.TabIndex = 5;
            this.lbCurrentTarget.Text = "CurrentTarget<0>";
            // 
            // SuperPowerTimer
            // 
            this.SuperPowerTimer.Interval = 1000;
            this.SuperPowerTimer.Tick += new System.EventHandler(this.RocketTimer_Tick);
            // 
            // lbAmmo
            // 
            this.lbAmmo.AutoSize = true;
            this.lbAmmo.BackColor = System.Drawing.Color.Transparent;
            this.lbAmmo.Font = new System.Drawing.Font("Marlett", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAmmo.Location = new System.Drawing.Point(1082, 243);
            this.lbAmmo.Name = "lbAmmo";
            this.lbAmmo.Size = new System.Drawing.Size(55, 39);
            this.lbAmmo.TabIndex = 9;
            this.lbAmmo.Text = "00";
            // 
            // lbCurrentActiveSuperAmmoItem
            // 
            this.lbCurrentActiveSuperAmmoItem.AutoSize = true;
            this.lbCurrentActiveSuperAmmoItem.BackColor = System.Drawing.Color.Transparent;
            this.lbCurrentActiveSuperAmmoItem.Font = new System.Drawing.Font("Marlett", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCurrentActiveSuperAmmoItem.Location = new System.Drawing.Point(954, 523);
            this.lbCurrentActiveSuperAmmoItem.Name = "lbCurrentActiveSuperAmmoItem";
            this.lbCurrentActiveSuperAmmoItem.Size = new System.Drawing.Size(424, 39);
            this.lbCurrentActiveSuperAmmoItem.TabIndex = 13;
            this.lbCurrentActiveSuperAmmoItem.Text = "SuperAmmo Time Left<00>";
            // 
            // lbCurrentActiveSuperShieldItem
            // 
            this.lbCurrentActiveSuperShieldItem.AutoSize = true;
            this.lbCurrentActiveSuperShieldItem.BackColor = System.Drawing.Color.Transparent;
            this.lbCurrentActiveSuperShieldItem.Font = new System.Drawing.Font("Marlett", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCurrentActiveSuperShieldItem.Location = new System.Drawing.Point(954, 632);
            this.lbCurrentActiveSuperShieldItem.Name = "lbCurrentActiveSuperShieldItem";
            this.lbCurrentActiveSuperShieldItem.Size = new System.Drawing.Size(421, 39);
            this.lbCurrentActiveSuperShieldItem.TabIndex = 15;
            this.lbCurrentActiveSuperShieldItem.Text = "SuperShield Time Left<00>";
            // 
            // pb_CurrentActiveSuperShieldItem
            // 
            this.pb_CurrentActiveSuperShieldItem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pb_CurrentActiveSuperShieldItem.Location = new System.Drawing.Point(961, 674);
            this.pb_CurrentActiveSuperShieldItem.Name = "pb_CurrentActiveSuperShieldItem";
            this.pb_CurrentActiveSuperShieldItem.Size = new System.Drawing.Size(55, 64);
            this.pb_CurrentActiveSuperShieldItem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_CurrentActiveSuperShieldItem.TabIndex = 14;
            this.pb_CurrentActiveSuperShieldItem.TabStop = false;
            this.pb_CurrentActiveSuperShieldItem.Tag = "tag_Item";
            // 
            // pb_CurrentActiveSuperAmmoItem
            // 
            this.pb_CurrentActiveSuperAmmoItem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pb_CurrentActiveSuperAmmoItem.Location = new System.Drawing.Point(961, 565);
            this.pb_CurrentActiveSuperAmmoItem.Name = "pb_CurrentActiveSuperAmmoItem";
            this.pb_CurrentActiveSuperAmmoItem.Size = new System.Drawing.Size(55, 64);
            this.pb_CurrentActiveSuperAmmoItem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_CurrentActiveSuperAmmoItem.TabIndex = 12;
            this.pb_CurrentActiveSuperAmmoItem.TabStop = false;
            this.pb_CurrentActiveSuperAmmoItem.Tag = "tag_Item";
            // 
            // pb_Item
            // 
            this.pb_Item.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pb_Item.Image = global::A_Game_Arcade.Properties.Resources.Health_Kit;
            this.pb_Item.Location = new System.Drawing.Point(498, 724);
            this.pb_Item.Name = "pb_Item";
            this.pb_Item.Size = new System.Drawing.Size(39, 36);
            this.pb_Item.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_Item.TabIndex = 8;
            this.pb_Item.TabStop = false;
            this.pb_Item.Tag = "tag_Item";
            // 
            // Game
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DimGray;
            this.ClientSize = new System.Drawing.Size(1405, 835);
            this.Controls.Add(this.lbCurrentActiveSuperShieldItem);
            this.Controls.Add(this.pb_CurrentActiveSuperShieldItem);
            this.Controls.Add(this.lbCurrentActiveSuperAmmoItem);
            this.Controls.Add(this.pb_CurrentActiveSuperAmmoItem);
            this.Controls.Add(this.lbAmmo);
            this.Controls.Add(this.pb_Item);
            this.Controls.Add(this.lbCurrentTarget);
            this.Controls.Add(this.lbGameOver);
            this.Controls.Add(this.lbPlayerLives);
            this.Controls.Add(this.lbTotalDestored);
            this.Controls.Add(this.lbScores);
            this.ForeColor = System.Drawing.SystemColors.ButtonShadow;
            this.Name = "Game";
            this.Text = "Game";
            this.Load += new System.EventHandler(this.Game_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Game_Paint);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Game_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Game_KeyUp);
            ((System.ComponentModel.ISupportInitialize)(this.pb_CurrentActiveSuperShieldItem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_CurrentActiveSuperAmmoItem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_Item)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer PlayerMovment;
        private System.Windows.Forms.Timer PlayerMissileUpdater;
        private System.Windows.Forms.Timer GameLoop;
        private System.Windows.Forms.Timer EnemyShips;
        private System.Windows.Forms.Timer GamePad;
        private System.Windows.Forms.Timer World;
        private System.Windows.Forms.Label lbScores;
        private System.Windows.Forms.Label lbTotalDestored;
        private System.Windows.Forms.Label lbPlayerLives;
        private System.Windows.Forms.Label lbGameOver;
        private System.Windows.Forms.Timer EnemyMissileUpdater;
        private System.Windows.Forms.Label lbCurrentTarget;
        private System.Windows.Forms.PictureBox pb_Item;
        private System.Windows.Forms.Timer SuperPowerTimer;
        private System.Windows.Forms.Label lbAmmo;
        private System.Windows.Forms.PictureBox pb_CurrentActiveSuperAmmoItem;
        private System.Windows.Forms.Label lbCurrentActiveSuperAmmoItem;
        private System.Windows.Forms.PictureBox pb_CurrentActiveSuperShieldItem;
        private System.Windows.Forms.Label lbCurrentActiveSuperShieldItem;
    }
}

