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
    public partial class frmBonus : Form
    {
        int randomQ;
        int randomQA;
        int countdown = 25;
       
        public frmBonus()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private void frmBonus_Load(object sender, EventArgs e)
        {
            //Display Username & Score on form
            lblName.Text = Settings.nameDuringQuiz.ToString();
            lblResult.Text = Settings.scoreDuringQuiz.ToString();

            tmr1.Start();
            lblTimer.Text = countdown.ToString();

            //Method call to add random questions to the labels on the form
            RunQuestion();
        }

        private void RunQuestion()
        {
            //Prefix text for the question labels
            string lblName = "lblQuestion";

            //Create a random number
            var randomQuestion = new Random();
            randomQ = randomQuestion.Next(0, Settings.bonusQList.Count - 3);
            randomQA = randomQ; //assign random number to random answer variable

            //Loop to add questions from list to each of the three labels
            for(int i = 1; i <= 3; i++)
            {
                Label lblQuest = (Label)Controls.Find(lblName + i.ToString(), false).First();
                lblQuest.Text = Settings.bonusQList[randomQ].BonusQuestion;
                randomQ++;
            }
        }

        //method with code for what happens when the timer ticks
        private void tmr1_Tick(object sender, EventArgs e)
        {
            //Decrease timer by 1 second
            countdown--;
            lblTimer.Text = countdown.ToString();

            //Stop timer && check answers when timer runs out
            if (countdown == 0)
            {
                tmr1.Stop();
                MessageBox.Show("You have run out of time and have completed the quiz!");
                
                //Method call
                VerifyAnswers();

                btnComplete.Show();

            }
        }
        private void VerifyAnswers()
        {
            //Prefix text for the answer textboxes
            string txtName = "txtAns";

            //Loop to check answers from list in each of the textboxes
            for (int i = 1; i <= 3; i++)
            {
                //Check for correct answers, show feedback && update score
                TextBox txtResponse = (TextBox)Controls.Find(txtName + i.ToString(), false).First();
                if(txtResponse.Text.ToLower() == Settings.banswerList[randomQA].AnswerText.ToString().ToLower())
                {
                    Settings.scoreDuringQuiz += 5;
                    txtResponse.BackColor = Color.LightGreen;
                }
                else
                {
                    Settings.scoreDuringQuiz--;
                    txtResponse.BackColor = Color.Red;
                }

                randomQA++;
            }

            //Display score on form
            lblResult.Text = Settings.scoreDuringQuiz.ToString();
        }

        private void btnComplete_Click(object sender, EventArgs e)
        {
            frmResults results = new frmResults();
            this.Hide();
            results.Show();
        }

        //Methods for Menu Strip Items
        private void leaderBoardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form Leaderboard = new frmLeaderBoard();
            this.Hide();
            Leaderboard.Show();
        }
        private void helpStripMenuItem1_Click(object sender, EventArgs e)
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
