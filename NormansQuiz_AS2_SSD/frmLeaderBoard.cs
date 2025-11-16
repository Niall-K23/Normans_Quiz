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
    public partial class frmLeaderBoard : Form
    {
        public frmLeaderBoard()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private void frmLeaderBoard_Load(object sender, EventArgs e)
        {
            //Display Username & Score on form
            lblName.Text = Settings.nameDuringQuiz.ToString();
            lblResult.Text = Settings.scoreDuringQuiz.ToString();
            
            //Method call
            ShowLeaderBoard();
        }

        private void ShowLeaderBoard()
        {
            //Nested Loop to sort scores in descending order
            for (int i = 0; i < Settings.playerList.Count; i++)
            {
                for (int j = 0; j < Settings.playerList.Count - 1; j++)
                {
                    if (Settings.playerList[j].CurrentScore < Settings.playerList[j + 1].CurrentScore)
                    {
                        PlayerDetails player = Settings.playerList[j];
                        Settings.playerList[j] = Settings.playerList[j + 1];
                        Settings.playerList[j + 1] = player;
                    }
                }

                //Display Name & Score in listbox
                lstLeaderboard.Items.Add(Settings.playerList[i].Name + "  " + "\t" + Settings.playerList[i].CurrentScore + "\n");
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            //Return to previous form
            this.DialogResult = DialogResult.OK;
        }

        //Methods for Menu Strip Items
        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form help = new frmHelp();
            this.Hide();
            help.Show();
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

