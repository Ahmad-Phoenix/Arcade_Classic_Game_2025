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
    public partial class FrmSignIn : Form
    {
        public FrmSignIn()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            FrmGame_Menu Game_Menu = new FrmGame_Menu();

            if (Game_Menu.IsPlayerExit(tbEmail.Text, tbPassword.Text))
            {
                MessageBox.Show("Welcome back, Commander!", "Access Granted", MessageBoxButtons.OK);
                Game_Menu.ShowDialog();

            }
        }

        private void llSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmGameSignUp frm = new frmGameSignUp();

            frm.ShowDialog();
        }
    }
}
