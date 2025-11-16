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
    public partial class frmSignup : Form
    {
         int avatarID = 0;

        public frmSignup()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private void frmSignup_Load(object sender, EventArgs e)
        {
            //Allows images to be copied to where ever they are dropped 
            pctConfessor.AllowDrop = true;
            pctGodwinson.AllowDrop = true;
            pctHardrada.AllowDrop = true;
            pctNormandy.AllowDrop = true;
            pctDropOff.AllowDrop = true;
        }

        //Allows images to be dragged around the form when the mouse is held down over them
        private void pctGodwinson_MouseDown(object sender, MouseEventArgs e)
        {
            pctGodwinson.DoDragDrop(pctGodwinson.Image, DragDropEffects.Copy);
            avatarID = 1;
        }
        private void pctHardrada_MouseDown(object sender, MouseEventArgs e)
        {
            pctHardrada.DoDragDrop(pctHardrada.Image, DragDropEffects.Copy);
            avatarID = 2;   
        }
        private void pctNormandy_MouseDown(object sender, MouseEventArgs e)
        {
            pctNormandy.DoDragDrop(pctNormandy.Image, DragDropEffects.Copy);
            avatarID = 3;
        }
        private void pctConfessor_MouseDown(object sender, MouseEventArgs e)
        {
            pctConfessor.DoDragDrop(pctConfessor.Image, DragDropEffects.Copy);
            avatarID = 4;
        }

        //Methods to change drop area to the image placed on it
        private void pctDropOff_DragDrop(object sender, DragEventArgs e)
        {
            pctDropOff.Image = (Image)e.Data.GetData(DataFormats.Bitmap);
           
        }
        private void pctDropOff_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Copy;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            //Create a Player Object
            PlayerDetails player = new PlayerDetails();

            //Assigns textbox values to the Class properties
            player.Name = txtName.Text;
            player.FormClass = cmbClass.Text;
            player.Username = txtUsername.Text;
            player.Password = txtPassword.Text;
            player.Avatar = avatarID;

            
            //Match check
            if (txtConfirm.Text != txtPassword.Text)
            {
                MessageBox.Show("Your passwords do not match");
            }
            //Validation Errors check
            else if(player.errorMessages.Count > 0)
            {
                MessageBox.Show(player.ValidationErrors(), "Validation Errors", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("You have signed up!");
                
                //Save the new player to list and textfile
                Settings.playerList.Add(player);
                Settings.Save();

                //Storing the signup username to the global variable active player
                Settings.nameDuringQuiz = player.Username;

                //Move to next form
                Form mainMenu = new frmMainMenu();
                this.Hide();
                mainMenu.Show();
            }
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
        private void btnShow_MouseEnter(object sender, EventArgs e)
        {
            txtConfirm.PasswordChar = '\0';
        }
        private void btnShow_MouseLeave(object sender, EventArgs e)
        {
            txtConfirm.PasswordChar = '*';
        }

        

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form Login = new frmLogin();
            this.Hide();
            Login.Show();
        }
    }
}



    

    



