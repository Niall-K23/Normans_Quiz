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
    public partial class frmQuestion6 : Form
    {
        public frmQuestion6()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private void frmQuestion6_Load(object sender, EventArgs e)
        {
            //Display Username & Score on form
            lblName.Text = Settings.nameDuringQuiz.ToString();
            lblResults.Text = Settings.scoreDuringQuiz.ToString();
        }

        private void pctHint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Remember Harold's army is only after winning the Battle of Stamford Bridge!");
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            //Presence check
            if((cmbAns1.Text == "") || (cmbAns2.Text == "") || (cmbAns3.Text == "") || (cmbAns5.Text == "") || (cmbAns6.Text == "") || (cmbAns7.Text == "") || (cmbAns8.Text == ""))
            {
                MessageBox.Show("Please do not leave anything blank");
            }
            else
            {
                int countCorrect = 0;

                if (cmbAns1.Text == "fyrd and housecarls")
                {
                    countCorrect++;
                    pctTick.Show();
                }
                else
                {
                    pctX.Show(); 
                }
                if (cmbAns2.Text == "Cavalry, archers, foot soldiers")
                {
                    countCorrect++;
                    pctGreen.Show();
                }
                else
                {
                    pctRed.Show();
                }
                if (cmbAns3.Text == "7/8,000 soldiers")
                {
                    countCorrect++;
                    pctCorrect.Show();
                }
                else
                {
                    pctIncorrect.Show(); 
                }
                if (cmbAns4.Text == "7/8,000 soldiers")
                {
                    countCorrect++;
                    pctWin.Show();
                }
                else
                {
                    pctLose.Show(); 
                }
                if (cmbAns5.Text == "Tired")
                {
                    countCorrect++;
                    pctYes.Show();
                }
                else
                {
                    pctNo.Show();
                }
                if (cmbAns6.Text == "Well rested")
                {
                    countCorrect++;
                    pctGreenTick.Show();
                }
                else
                {
                    pctRedX.Show(); 
                }
                if (cmbAns7.Text == "Mix of experience")
                {
                    countCorrect++;
                    pctTrue.Show();
                }
                else
                {
                    pctFalse.Show();
                }
                if (cmbAns8.Text == "Well experienced")
                {
                    countCorrect++;
                    pctRight.Show();
                }
                else
                {
                    pctWrong.Show();
                }

                //Method calls
                UpdateScore(countCorrect);
                DisplayCorrectAns();
                DisableDataEntry();

                btnNextQ.Show();
            }
        }

        private void UpdateScore(int countCorrect)
        {
            Settings.scoreDuringQuiz += countCorrect;
            lblResults.Text = Settings.scoreDuringQuiz.ToString();
        }
        
        private void DisplayCorrectAns()
        {
            lblCorrection1.Show();
            lblCorrection2.Show();
            lblCorrection3.Show();
            lblCorrection4.Show();
            lblCorrection5.Show();
            lblCorrection6.Show();
            lblCorrection7.Show();
            lblCorrection8.Show();
        }
        
        private void DisableDataEntry()
        {
            btnSubmit.Enabled = false;
            cmbAns1.Enabled = false;
            cmbAns2.Enabled = false;
            cmbAns3.Enabled = false;
            cmbAns4.Enabled = false;
            cmbAns5.Enabled = false;
            cmbAns6.Enabled = false;
            cmbAns7.Enabled = false;
            cmbAns8.Enabled = false;
        }

        private void btnNextQ_Click(object sender, EventArgs e)
        {
            Form Question7 = new frmQuestion7();
            this.Hide();
            Question7.Show();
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
