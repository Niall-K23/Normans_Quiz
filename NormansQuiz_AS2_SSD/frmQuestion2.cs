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
    public partial class frmQuestion2 : Form
    {
        public frmQuestion2()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private void frmQuestion2_Load(object sender, EventArgs e)
        {
            //Display Username & Score on form
            lblName.Text = Settings.nameDuringQuiz.ToString();
            lblResults.Text = Settings.scoreDuringQuiz.ToString();
        }

        private void pctHint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("The people of Normandy sailed into England from the South");
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if ((txtAns1.Text == "") || (txtAns2.Text == "") || (txtAns3.Text == ""))
            {
                MessageBox.Show("Please do not leave anything blank");
            }
            else
            {
                CheckDataEntry();
                
                int countCorrect = 0;

                if (txtAns1.Text.ToLower() == "english") 
                {
                    countCorrect++;
                    pctCorrect.Show(); 
                }
                else
                {
                    pctIncorrect.Show();
                }
                if (txtAns2.Text.ToLower() == "norweigan")
                {
                    countCorrect++;
                    pctRight.Show();  
                }
                else
                {
                    pctWrong.Show();
                }
                if (txtAns3.Text.ToLower() == "french")
                {
                    countCorrect++;
                    pctYes.Show();
                }
                else
                {
                    pctNo.Show();
                }
                //Method calls
                UpdateScore(countCorrect);
                DisplayCorrectAns();
                DisableDataEntry();

                btnNextQ.Show();
            } 
        }
        //Method to check letters only entered for answers
        private void CheckDataEntry()
        {
            try
            {
                for (int i = 0; i < txtAns1.Text.Length; i++)
                {
                    if (!char.IsLetter(txtAns1.Text[i]))
                    {
                        throw new ArgumentException("Please enter a valid answer.");
                    }
                }
                for (int j = 0; j < txtAns2.Text.Length; j++)
                {
                    if (!char.IsLetter(txtAns2.Text[j]))
                    {
                        throw new ArgumentException("Please enter a valid answer.");
                    }
                }
                for (int k = 0; k < txtAns3.Text.Length; k++)
                {
                    if (!char.IsLetter(txtAns3.Text[k]))
                    {
                        throw new ArgumentException("Please enter a valid answer.");
                    }
                }
            }
            catch (ArgumentException answerError)
            {
                MessageBox.Show(answerError.Message);
            }
        }
        private void UpdateScore(int countCorrect)
        {
            Settings.scoreDuringQuiz += countCorrect;
            lblResults.Text = Settings.scoreDuringQuiz.ToString();
        }
        private void DisplayCorrectAns()
        {
            lblGodwinsonCorrect.Show();
            lblHardradaCorrect.Show();
            lblNormandyCorrect.Show();
        }
        private void DisableDataEntry()
        {
            btnSubmit.Enabled = false;
            txtAns1.Enabled = false;
            txtAns2.Enabled = false;
            txtAns3.Enabled = false;
        }
        private void btnNextQ_Click(object sender, EventArgs e)
        {
            Form Question3 = new frmQuestion3();
            this.Hide();
            Question3.Show();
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
