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
    public partial class frmQuestion3 : Form
    {
        public frmQuestion3()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private void frmQuestion3_Load(object sender, EventArgs e)
        {
            //Display Username & Score on form
            lblName.Text = Settings.nameDuringQuiz.ToString();
            lblResults.Text = Settings.scoreDuringQuiz.ToString();
        }

        private void pctHint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("The new King had a name beginning with H");
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            //Presence check
            if (cmbAns.Text == "")
            {
                errProv.SetError(cmbAns, "Please select an answer.");
            }
            else
            {
                errProv.Clear();

                //Correct Answer check
                if (cmbAns.Text == "Harold Godwinson")
                {
                    Settings.scoreDuringQuiz += 1;
                    lblResults.Text = Settings.scoreDuringQuiz.ToString();
                    pctCorrect.Show();
                }
                else
                {
                    pctIncorrect.Show();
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
            cmbAns.Enabled = false;
        }
        private void btnNextQ_Click(object sender, EventArgs e)
        {
            Form Question4 = new frmQuestion4();
            this.Hide();
            Question4.Show();
        }

        //Methods for Menu Strip Items
        private void leaderBoardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form leaderBoard = new frmLeaderBoard();
            this.Hide();
            leaderBoard.ShowDialog();
            this.Show();
        }
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form help = new frmHelp();
            this.Hide();
            help.ShowDialog();
            this.Show();
        }
        private void quitToolStripMenuItem2_Click(object sender, EventArgs e)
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
