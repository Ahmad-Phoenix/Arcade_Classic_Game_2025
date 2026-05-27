using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A_Game_Arcade.Game_Fighters_Imgs
{
    public partial class FrmGameStats : Form
    {

        public class clsPlayerInfo
        {
            public int PlayerDeaths;
            public long TotalHits;
            public int ShipsDestroyed;
            public float HighestScore;
            public float TotalScore;
            public int BossShipsDestroyed;
            public string Email;
            public string Password;
            public string FirstName;
            public string LastName;
        }

        private clsPlayerInfo _PlayerInfo;


        public FrmGameStats(clsPlayerInfo PlayerInfo)
        {
            InitializeComponent();

            _PlayerInfo = PlayerInfo;
        }

        private void _FrmGameStats_Load(object sender, EventArgs e)
        {
            lbPlayerDeaths.Text = _PlayerInfo.PlayerDeaths.ToString();
            lbTotalHits.Text = _PlayerInfo.TotalHits.ToString();
            lbShipsDestroyed.Text = _PlayerInfo.ShipsDestroyed.ToString();
            lbHighestScore.Text = _PlayerInfo.HighestScore.ToString();
            lbTotalScore.Text = _PlayerInfo.TotalScore.ToString();
            lbBossShipsDestroyed.Text = _PlayerInfo.BossShipsDestroyed.ToString();
        }
    }
}
