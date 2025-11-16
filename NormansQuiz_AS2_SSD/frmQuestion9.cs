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
    public partial class frmQuestion9 : Form
    {
        public frmQuestion9()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private void frmQuestion9_Load(object sender, EventArgs e)
        {
            //Display Username & Score on form
            lblName.Text = Settings.nameDuringQuiz.ToString();
            lblResult.Text = Settings.scoreDuringQuiz.ToString();
        }
        
        private void pctHint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("It's the happiest day of the year");
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            //Presence check
            if ((rdo1.Checked == false) && (rdo2.Checked == false) && (rdo3.Checked == false))
            {
                MessageBox.Show("Please do not leave anything blank");
            }
            else
            {
                //Correct Answer check
                if (rdo1.Checked == true)
                {
                    Settings.scoreDuringQuiz += 1;
                    lblResult.Text = Settings.scoreDuringQuiz.ToString();
                }

                //Method calls
                ShowFeedback();
                DisableDataEntry();

                btnNextQ.Show();
            }
        }
        private void ShowFeedback()
        {
            pctWrong.Show();
            pctRight.Show();
            pctIncorret.Show();
        }

        private void DisableDataEntry()
        {
            btnSubmit.Enabled = false;
            rdo1.Enabled = false;
            rdo2.Enabled = false;
            rdo3.Enabled = false;
        }
        
        private void btnNextQ_Click(object sender, EventArgs e)
        {
            Form Question10 = new frmQuestion10();
            this.Hide();
            Question10.Show();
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
