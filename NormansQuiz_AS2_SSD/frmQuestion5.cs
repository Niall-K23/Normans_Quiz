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
    public partial class frmQuestion5 : Form
    {
        public frmQuestion5()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private void frmQuestion5_Load(object sender, EventArgs e)
        {
            //Display Username & Score on form
            lblName.Text = Settings.nameDuringQuiz.ToString();
            lblResult.Text = Settings.scoreDuringQuiz.ToString();
        }

        private void pctHint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("He planned to attack much earlier, but weather delayed his plans");
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            //Presence check
            if ((rdoAns1.Checked == false) && (rdoAns2.Checked == false) && (rdoAns3.Checked == false))
            {
                MessageBox.Show("Please do not leave anything blank");
            }
            else
            {
                //Correct Answer check
                if (rdoAns3.Checked)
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
            pctCorrect.Show();
            pctWrong.Show();
            pctIncorrect.Show();
        }

        private void DisableDataEntry()
        {
            btnSubmit.Enabled = false;
            rdoAns1.Enabled = false;
            rdoAns2.Enabled = false;
            rdoAns3.Enabled = false;
        }

        private void btnNextQ_Click(object sender, EventArgs e)
        {
            Form Question6 = new frmQuestion6();
            this.Hide();
            Question6.Show();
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
