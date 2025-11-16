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
    public partial class frmSplash : Form
    {
        public frmSplash()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private void frmSplashScreen_Load(object sender, EventArgs e)
        {
            tmrSplash.Start();

            //Method Calls to read in player details and bonus form questions
            Read();
            ReadQuestions();
        }

        //Reading the values for users from the textfile and storing in the player list
        private void Read()
        {
            StreamReader sr = new StreamReader("../../PlayerDetails.txt");

            //Loop to read until the end of the textfile
            while (!sr.EndOfStream) 
            {
                //Create object
                PlayerDetails player = new PlayerDetails();

                player.Name = sr.ReadLine();
                player.FormClass = sr.ReadLine();
                player.Username = sr.ReadLine();
                player.Password = sr.ReadLine();
                player.Avatar = Convert.ToInt32(sr.ReadLine());
                player.PreviousScore = Convert.ToInt32(sr.ReadLine());
                player.CurrentScore = Convert.ToInt32(sr.ReadLine());

                //Add player details to list
                Settings.playerList.Add(player);
            }

            sr.Close();
        }

        //Reads in the random questions for the bonus round from the textfile.
        private void ReadQuestions()
        {
            StreamReader sr = new StreamReader("../../BonusQ.txt");

            //Loop to read until the end of the textfile
            while (!sr.EndOfStream) 
            {
                //Create object
                BonusQ bonusQ = new BonusQ();

                bonusQ.BonusQuestion = sr.ReadLine();
                bonusQ.AnswerText = sr.ReadLine();

                //Add questions and answers to the lists
                Settings.bonusQList.Add(bonusQ);
                Settings.banswerList.Add(bonusQ);
            }
            sr.Close();
        }

        //Method to stop timer and move to the next form
        private void tmrSplash_Tick(object sender, EventArgs e)
        {
            tmrSplash.Stop();
            Form Login = new frmLogin();
            this.Hide();
            Login.Show();
        }
    }
}
    
        
