using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NormansQuiz_AS2_SSD
{
    public partial class frmQuestion7 : Form
    {
        public frmQuestion7()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private void frmQuestion7_Load(object sender, EventArgs e)
        {
            //Display Username & Score on form
            lblName.Text = Settings.nameDuringQuiz.ToString();
            lblResult.Text = Settings.scoreDuringQuiz.ToString();
        }     

        private void pctHint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Fight smarter not harder");
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            //Presence check
            if (cmbAnswer.Text == "")
            {
                errProv.SetError(cmbAnswer, "Please select an answer.");
            }
            else
            {
                errProv.Clear();

                //Correct Answer check
                if (cmbAnswer.Text == "Faked a Retreat")
                {
                    Settings.scoreDuringQuiz += 1;
                    lblResult.Text = Settings.scoreDuringQuiz.ToString();
                    pctTick.Show();
                }
                else
                {
                    pctX.Show();
                    lblCorrection.Show();
                }

                //Method Call
                DisableDataEntry();

                btnNextQ.Show();
            }  
        }

        private void DisableDataEntry()
        {
            btnSubmit.Enabled = false;
            cmbAnswer.Enabled = false;
        }

        private void btnNextQ_Click(object sender, EventArgs e)
        {
            Form Question8 = new frmQuestion8();
            this.Hide();
            Question8.Show();
        }

        //Methods for Menu Strip Items
        private void leaderBoardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form leaderBoard = new frmLeaderBoard();
            this.Hide();
            leaderBoard.ShowDialog();
            this.Show();
        }
        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form help = new frmHelp();
            this.Hide();
            help.ShowDialog();
            this.Show();
        }
        private void quitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to quit?", "Leaving so soon?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Form Login = new frmLogin();
                this.Hide();
                Login.Show();
            }
        }
    }
}
