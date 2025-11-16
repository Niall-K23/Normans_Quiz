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
    public partial class frmResults : Form
    {
        public frmResults()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private void frmResults_Load(object sender, EventArgs e)
        {
            //Display Username on form
            lblName.Text = Settings.nameDuringQuiz.ToString();

            //Method calls
            ShowAvatar();
            ShowPlayerResults();
            ShowHighScores();
        }

        //Code to display the user's previous score in lblOld & their new score in lblNew
        private void ShowPlayerResults()
        {
            //Loop through player list
            for(int i = 0; i < Settings.playerList.Count; i++)
            {
                //Find Match for username
                if (Settings.nameDuringQuiz == Settings.playerList[i].Username)
                {
                    //Display previous & current score
                    Settings.playerList[i].PreviousScore = Settings.playerList[i].CurrentScore;
                    Settings.playerList[i].CurrentScore = Settings.scoreDuringQuiz;
                    lblOld.Text = Settings.playerList[i].PreviousScore.ToString();
                    lblNew.Text = Settings.playerList[i].CurrentScore.ToString();

                    //Update information in textfile
                    Settings.Save();
                }
            }
        }

        private void ShowHighScores()
        {
            //Nested Loop to sort scores in descending order
            for (int i = 0; i < Settings.playerList.Count; i++)
            {
                for(int j = 0; j < Settings.playerList.Count - 1; j++)
                {
                    if(Settings.playerList[j].CurrentScore < Settings.playerList[j + 1].CurrentScore)
                    {
                        PlayerDetails player = Settings.playerList[j];
                        Settings.playerList[j] = Settings.playerList[j + 1];
                        Settings.playerList[j + 1] = player;
                    }
                }
                //Display Name & Score in listbox
                lstLeaderboard.Items.Add(Settings.playerList[i].Name + " " + Settings.playerList[i].CurrentScore + "\n");
            }
        }
        private void ShowAvatar()
        {
            //Loop through for each player
            for (int i = 0; i < Settings.playerList.Count; i++)
            {
                //Find Match for username
                if(Settings.nameDuringQuiz == Settings.playerList[i].Username)
                {
                    //Display image in picture box
                    switch (Settings.playerList[i].Avatar)
                    { 
                        case 1: 
                        pctProfile.Image = new Bitmap("../../avatarN1.png");
                        break;
                 
                        case 2:
                        pctProfile.Image = new Bitmap("../../avatarN2.png");
                        break;

                        case 3: 
                        pctProfile.Image = new Bitmap("../../avatarN3.png");
                        break;
                    
                        case 4: 
                        pctProfile.Image = new Bitmap("../../avatarN4.png");
                        break;
                    }
                    pctProfile.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
        }

        private void btnRetry_Click(object sender, EventArgs e)
        {
            Form mainMenu = new frmMainMenu();
            this.Hide();
            mainMenu.Show();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            Form login = new frmLogin();
            this.Hide();
            login.Show();
        }
    }
}
