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
    public partial class frmQuestion10 : Form
    {
        public frmQuestion10()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private void frmQuestion10_Load(object sender, EventArgs e)
        {
            //Display Username & Score on form
            lblName.Text = Settings.nameDuringQuiz.ToString();
            lblResult.Text = Settings.scoreDuringQuiz.ToString(); 
            
            //Allow labels to be dropped
            lblHarold.AllowDrop = true;
            lblWilliam.AllowDrop = true;
            lblNeither.AllowDrop = true;
            txtAns.AllowDrop = true;
        }

        //Mouse Down events to allow text labels to be moved
        private void lblWilliam_MouseDown(object sender, MouseEventArgs e)
        {
            lblWilliam.DoDragDrop(lblWilliam.Text, DragDropEffects.Copy);
        }
        private void lblHarold_MouseDown(object sender, MouseEventArgs e)
        {
            lblHarold.DoDragDrop(lblHarold.Text, DragDropEffects.Copy);
        }
        private void lblNeither_MouseDown(object sender, MouseEventArgs e)
        {
            lblNeither.DoDragDrop(lblNeither.Text, DragDropEffects.Copy);
        }

        //Drag events to allow textbox to be changed to the dropped answer
        private void txtAns_DragDrop(object sender, DragEventArgs e)
        {
            txtAns.Text = e.Data.GetData(DataFormats.Text) as String;
        }
        private void txtAns_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Copy;
        }

        private void pctHint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("The Pope wanted to spread Catholicism throughout the world, including England");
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

                //Correct Answer check
                if (txtAns.Text == "William")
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

                //Method call
                DisableDataEntry();

                btnNextQ.Show();
            }
        }

        private void DisableDataEntry()
        {
            btnSubmit.Enabled = false;
            txtAns.Enabled = false;
        }

        private void btnNextQ_Click(object sender, EventArgs e)
        {
            Form Question11 = new frmQuestion11();
            this.Hide();
            Question11.Show();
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
        private void quktToolStripMenuItem_Click(object sender, EventArgs e)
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
