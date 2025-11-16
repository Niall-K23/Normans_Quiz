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
    public partial class frmQuestion8 : Form
    {
        public frmQuestion8()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private void frmQuestion8_Load(object sender, EventArgs e)
        {
            //Display Username & Score on form
            lblName.Text = Settings.nameDuringQuiz.ToString();
            lblResult.Text = Settings.scoreDuringQuiz.ToString();
        }

        private void pctHint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("The Battle of Stamford Bridge was less than 2 weeks before the Battle of Hastings");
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
                //Letters only check
                try
                {
                    for (int i = 0; i < txtAns.Text.Length; i++)
                    {
                        if (char.IsDigit(txtAns.Text[i]))
                        {
                            throw new ArgumentException("You cannot enter numeric values into the textbox, please reenter.");
                        }
                    }
                    //Correct Answer check
                    if (txtAns.Text.ToLower() == "william")
                    {
                        Settings.scoreDuringQuiz += 1;
                        lblResult.Text = Settings.scoreDuringQuiz.ToString();
                        pctRight.Show();
                    }
                    else
                    {
                        pctWrong.Show();
                        lblCorrection.Show();
                    }


                    //Method Call
                    DisableDataEntry();

                    btnNextQ.Show();
                }
                catch (ArgumentException error)
                {
                    MessageBox.Show(error.Message);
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
            Form Question9 = new frmQuestion9();
            this.Hide();
            Question9.Show();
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
