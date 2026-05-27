namespace A_Game_Arcade
{
    partial class FrmGame_Menu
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
            this.lbPlay = new System.Windows.Forms.Label();
            this.lbstats = new System.Windows.Forms.Label();
            this.lbQuit = new System.Windows.Forms.Label();
            this.lbGameTitle = new System.Windows.Forms.Label();
            this.lbEasy = new System.Windows.Forms.Label();
            this.lbNormal = new System.Windows.Forms.Label();
            this.lbHard = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.btnBack)).BeginInit();
            this.SuspendLayout();
            // 
            // lbPlay
            // 
            this.lbPlay.AutoSize = true;
            this.lbPlay.BackColor = System.Drawing.Color.Transparent;
            this.lbPlay.Font = new System.Drawing.Font("Segoe UI Black", 40F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPlay.ForeColor = System.Drawing.Color.White;
            this.lbPlay.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbPlay.Location = new System.Drawing.Point(206, 308);
            this.lbPlay.Name = "lbPlay";
            this.lbPlay.Size = new System.Drawing.Size(170, 72);
            this.lbPlay.TabIndex = 2;
            this.lbPlay.Text = "PLAY";
            this.lbPlay.Click += new System.EventHandler(this.lbPlay_Click);
            // 
            // lbstats
            // 
            this.lbstats.AutoSize = true;
            this.lbstats.BackColor = System.Drawing.Color.Transparent;
            this.lbstats.Font = new System.Drawing.Font("Segoe UI Black", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbstats.ForeColor = System.Drawing.Color.White;
            this.lbstats.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbstats.Location = new System.Drawing.Point(218, 394);
            this.lbstats.Name = "lbstats";
            this.lbstats.Size = new System.Drawing.Size(149, 54);
            this.lbstats.TabIndex = 3;
            this.lbstats.Text = "STATS";
            this.lbstats.Click += new System.EventHandler(this.lbstats_Click);
            // 
            // lbQuit
            // 
            this.lbQuit.AutoSize = true;
            this.lbQuit.BackColor = System.Drawing.Color.Transparent;
            this.lbQuit.Font = new System.Drawing.Font("Segoe UI Black", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbQuit.ForeColor = System.Drawing.Color.White;
            this.lbQuit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbQuit.Location = new System.Drawing.Point(229, 459);
            this.lbQuit.Name = "lbQuit";
            this.lbQuit.Size = new System.Drawing.Size(84, 37);
            this.lbQuit.TabIndex = 4;
            this.lbQuit.Text = "QUIT";
            this.lbQuit.Click += new System.EventHandler(this.lbQuit_Click);
            // 
            // lbGameTitle
            // 
            this.lbGameTitle.AutoSize = true;
            this.lbGameTitle.BackColor = System.Drawing.Color.Transparent;
            this.lbGameTitle.Font = new System.Drawing.Font("Segoe UI Black", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbGameTitle.ForeColor = System.Drawing.Color.White;
            this.lbGameTitle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbGameTitle.Location = new System.Drawing.Point(209, 139);
            this.lbGameTitle.Name = "lbGameTitle";
            this.lbGameTitle.Size = new System.Drawing.Size(134, 54);
            this.lbGameTitle.TabIndex = 5;
            this.lbGameTitle.Text = "Game";
            // 
            // lbEasy
            // 
            this.lbEasy.AutoSize = true;
            this.lbEasy.BackColor = System.Drawing.Color.Transparent;
            this.lbEasy.Font = new System.Drawing.Font("Segoe UI Black", 40F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbEasy.ForeColor = System.Drawing.Color.White;
            this.lbEasy.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbEasy.Location = new System.Drawing.Point(224, 261);
            this.lbEasy.Name = "lbEasy";
            this.lbEasy.Size = new System.Drawing.Size(167, 72);
            this.lbEasy.TabIndex = 6;
            this.lbEasy.Text = "EASY";
            this.lbEasy.Click += new System.EventHandler(this.lbEasy_Click);
            // 
            // lbNormal
            // 
            this.lbNormal.AutoSize = true;
            this.lbNormal.BackColor = System.Drawing.Color.Transparent;
            this.lbNormal.Font = new System.Drawing.Font("Segoe UI Black", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNormal.ForeColor = System.Drawing.Color.White;
            this.lbNormal.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbNormal.Location = new System.Drawing.Point(209, 369);
            this.lbNormal.Name = "lbNormal";
            this.lbNormal.Size = new System.Drawing.Size(204, 54);
            this.lbNormal.TabIndex = 7;
            this.lbNormal.Text = "NORMAL";
            // 
            // lbHard
            // 
            this.lbHard.AutoSize = true;
            this.lbHard.BackColor = System.Drawing.Color.Transparent;
            this.lbHard.Font = new System.Drawing.Font("Segoe UI Black", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbHard.ForeColor = System.Drawing.Color.White;
            this.lbHard.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbHard.Location = new System.Drawing.Point(211, 436);
            this.lbHard.Name = "lbHard";
            this.lbHard.Size = new System.Drawing.Size(97, 37);
            this.lbHard.TabIndex = 8;
            this.lbHard.Text = "HARD";
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.Transparent;
            this.btnBack.BackgroundImage = global::A_Game_Arcade.Properties.Resources.pngwing_com;
            this.btnBack.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnBack.Location = new System.Drawing.Point(428, 43);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 82);
            this.btnBack.TabIndex = 9;
            this.btnBack.TabStop = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // FrmGame_Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.BackgroundImage = global::A_Game_Arcade.Properties.Resources.Main_Game_BackImg;
            this.ClientSize = new System.Drawing.Size(551, 754);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.lbHard);
            this.Controls.Add(this.lbNormal);
            this.Controls.Add(this.lbEasy);
            this.Controls.Add(this.lbGameTitle);
            this.Controls.Add(this.lbQuit);
            this.Controls.Add(this.lbstats);
            this.Controls.Add(this.lbPlay);
            this.Name = "FrmGame_Menu";
            this.Text = "Choose Game Difficulty";
            this.Click += new System.EventHandler(this.label_Click);
            ((System.ComponentModel.ISupportInitialize)(this.btnBack)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbPlay;
        private System.Windows.Forms.Label lbstats;
        private System.Windows.Forms.Label lbQuit;
        private System.Windows.Forms.Label lbGameTitle;
        private System.Windows.Forms.Label lbEasy;
        private System.Windows.Forms.Label lbNormal;
        private System.Windows.Forms.Label lbHard;
        private System.Windows.Forms.PictureBox btnBack;
    }
}