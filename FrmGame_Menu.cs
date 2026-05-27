using A_Game_Arcade.Game_Fighters_Imgs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace A_Game_Arcade
{
    public partial class FrmGame_Menu : Form
    {
        private static readonly string AssemblyDirectory = AppDomain.CurrentDomain.BaseDirectory;

        private static readonly string ProjectRoot = Path.GetFullPath(Path.Combine(AssemblyDirectory, @"..\..\"));

        public static readonly string HoverPathSound = Path.Combine(ProjectRoot, "Game_Audio", "hover.wav");
        public static readonly string ClickPathSound = Path.Combine(ProjectRoot, "Game_Audio", "click.wav");
        FrmGameStats.clsPlayerInfo _PlayerInfo = new FrmGameStats.clsPlayerInfo();

        public FrmGame_Menu()
        {
            InitializeComponent();

            lbPlay.MouseHover += Label_MouseHover;
            lbPlay.MouseLeave += Label_MouseLeave;

            lbstats.MouseHover += Label_MouseHover;
            lbstats.MouseLeave += Label_MouseLeave;

            lbQuit.MouseHover += Label_MouseHover;
            lbQuit.MouseLeave += Label_MouseLeave;

            lbEasy.MouseHover += Label_MouseHover;
            lbEasy.MouseLeave += Label_MouseLeave;

            lbNormal.MouseHover += Label_MouseHover;
            lbNormal.MouseLeave += Label_MouseLeave;

            lbHard.MouseHover += Label_MouseHover;
            lbHard.MouseLeave += Label_MouseLeave;

            lbEasy.Click += label_Click;
            lbNormal.Click += label_Click;
            lbHard.Click += label_Click;

            lbEasy.Hide();
            lbNormal.Hide();
            lbHard.Hide();
            btnBack.Hide();
        }

        public bool IsPlayerExit(string Email, string Password)
        {
            if (clsDataGameStatistics.GetDataGameStatistics(ref _PlayerInfo.PlayerDeaths, ref _PlayerInfo.TotalHits, ref _PlayerInfo.ShipsDestroyed, ref _PlayerInfo.HighestScore, ref _PlayerInfo.TotalScore, ref _PlayerInfo.BossShipsDestroyed, ref Email, ref Password, ref _PlayerInfo.FirstName, ref _PlayerInfo.LastName))
            {
                return true;
            }
            return false;
        }

        private void Label_MouseHover(object sender, EventArgs e)
        {
            if (sender is Label lb)
            {
                lb.BackColor = Color.Red;
                clsSounds.PlaySoundWav(@HoverPathSound);
            }
        }

        private void Label_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Label lb)
            {
                lb.BackColor = Color.Transparent;
            }
        }

        private void lbPlay_Click(object sender, EventArgs e)
        {
            Label[] labels = { lbGameTitle, lbPlay, lbstats, lbQuit, lbEasy, lbNormal, lbHard };
            clsSounds.PlaySoundWav(@ClickPathSound);

            btnBack.Show();
            foreach (var lb in labels)
            {
                if (lb == lbEasy || lb == lbNormal || lb == lbHard)
                {
                    lb.Show();
                }
                else
                {
                    lb.Hide();
                }
            }
        }

        private void lbQuit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure?", "Exit the game?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                clsSounds.PlaySoundWav(@ClickPathSound);

                Application.Exit();
            }

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Label[] labels = { lbGameTitle, lbPlay, lbstats, lbQuit, lbEasy, lbNormal, lbHard };

            clsSounds.PlaySoundWav(@ClickPathSound);
            btnBack.Hide();
            foreach (var lb in labels)
            {
                if (lb == lbGameTitle || lb == lbPlay || lb == lbstats || lb == lbQuit)
                {
                    lb.Show();
                }
                else
                {
                    lb.Hide();
                }
            }
        }

        private void lbstats_Click(object sender, EventArgs e)
        {
            FrmGameStats _Stats = new FrmGameStats(_PlayerInfo);
            _Stats.ShowDialog();
        }

        private void label_Click(object sender, EventArgs e)
        {
   
            if (sender is Label lb)
            {
                clsSounds.PlaySoundWav(@ClickPathSound);
                Game g;
                short MissileDamage = 0;
                if (lb == lbEasy)
                {
                    MissileDamage = 15;
                    g = new Game(MissileDamage);
                    g.ShowDialog();
                    btnBack_Click(sender, e);
                }
                else if (lb == lbNormal)
                {
                    MissileDamage = 10;
                    g = new Game(MissileDamage);
                    g.ShowDialog();
                    btnBack_Click(sender, e);
                }
                else if (lb == lbHard)
                {
                    MissileDamage = 5;
                    g = new Game(MissileDamage);
                    g.ShowDialog();
                    btnBack_Click(sender, e);
                }
            }
            
        }

        private void lbEasy_Click(object sender, EventArgs e)
        {

        }
    }
}
