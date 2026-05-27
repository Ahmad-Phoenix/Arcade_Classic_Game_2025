using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A_Game_Arcade
{
    public partial class frmGameSignUp : Form
    {
        public frmGameSignUp()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (tbConfirmPassword.Text != tbPassword.Text)
            {
                MessageBox.Show("Passwords do not match. Please double-check and try again.", "Mismatch Detected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                string Email = tbEmail.Text, Password = tbPassword.Text, FirstName = tbFirstName.Text, LastName = tbLastName.Text;

                clsDataGameStatistics.AddNewDataToGameStatistics(Email, Password, FirstName, LastName);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
