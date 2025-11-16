using System;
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
    public partial class frmHelp : Form
    {
        public frmHelp()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        //Code to return to any form the user was previously on
        private void btnReturn_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        //Quit button on the menu strip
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

        //Leaderboard button on the menu strip
        private void leaderBoardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form Leaderboard = new frmLeaderBoard();
            this.Hide();
            Leaderboard.Show();
        }

        private void lblOption1_MouseDown(object sender, MouseEventArgs e)
        {
            lblOption1.DoDragDrop(lblOption1.Text, DragDropEffects.Copy);
        }

        private void lblOption2_MouseDown(object sender, MouseEventArgs e)
        {
            lblOption2.DoDragDrop(lblOption2.Text, DragDropEffects.Copy);
        }

        private void lblOption3_MouseDown(object sender, MouseEventArgs e)
        {
            lblOption3.DoDragDrop(lblOption3.Text, DragDropEffects.Copy);
        }

        private void txtAns_DragDrop(object sender, DragEventArgs e)
        {
            txtAns.Text = e.Data.GetData(DataFormats.Text) as String;
        }

        private void txtAns_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Copy;
        }
    }
}
