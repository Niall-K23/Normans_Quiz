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
    public partial class frmQuestion4 : Form
    {
        public frmQuestion4()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private void frmQuestion4_Load(object sender, EventArgs e)
        {
            //Display Username & Score on form
            lblName.Text = Settings.nameDuringQuiz.ToString();
            lblResults.Text = Settings.scoreDuringQuiz.ToString();
        }

        private void pctHint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Where does Chelsea FC play their home games?");
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            //Presence check
            if (txtAns.Text == "")
            {
                errProv.SetError(txtAns, "Please enter an answer.");
            }
            else
            {
                errProv.Clear();
                //check for non letter values
                try
                {
                    for (int i = 0; i < txtAns.Text.Length; i++)
                    {
                        if (char.IsDigit(txtAns.Text[i]))
                        {
                            throw new ArgumentException("Please reenter your answer with only letters.");

                        }
                    }
                    //Correct Answer check
                    if (txtAns.Text.ToLower() == "stamford bridge")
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
                catch (ArgumentException errorAnswer)
                {
                    MessageBox.Show(errorAnswer.Message);
                }
            }
        }

        private void DisableDataEntry()
        {
            btnSubmit.Enabled = false;
            txtAns.Enabled = false;
        }

        private void btnNextQ_Click(object sender, EventArgs e)
        {
            Form Question5 = new frmQuestion5();
            this.Hide();
            Question5.Show();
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
