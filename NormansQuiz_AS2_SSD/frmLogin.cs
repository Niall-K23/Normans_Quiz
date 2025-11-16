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
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.ToString();
            string password = txtPassword.Text.ToString();
            bool userMatch = false;

            //Presence check
            if (txtUsername.Text == "")
            {
               MessageBox.Show("Please enter a value for the username.");
            }
            else if (txtPassword.Text == "")
            {
                MessageBox.Show("Please enter a value for the password.");
            }
            else
            {
              
                
                //Find a match from the player list for the username and password
                for (int i = 0; i < Settings.playerList.Count; i++)
                {
                    if (username == Settings.playerList[i].Username && password == Settings.playerList[i].Password)
                    {
                        userMatch = true;
                        Settings.nameDuringQuiz = username;
                        break;
                    }
                }
                if (userMatch)
                {
                    Form mainMenu = new frmMainMenu();
                    this.Hide();
                    mainMenu.Show();
                }
                else
                {
                    MessageBox.Show("We have not found a match for the details, please retry.");
                }
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            Form Register = new frmSignup();
            this.Hide();
            Register.Show();
        }

        //Methods to reveal and hide password entry
        private void btnReveal_MouseEnter(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = '\0';
        }
        private void btnReveal_MouseLeave(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = '*';
        }

    }
}
