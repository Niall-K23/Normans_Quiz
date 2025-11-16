using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NormansQuiz_AS2_SSD
{
    public class PlayerDetails
    {
        //Class Fields / Variables
        private string name;
        private string[] formClassItems = { "8LT", "8AK", "8DC", "8CO", "8CG", "8ED" };
        private string formClass;
        private string username;
        private string password;
        private int avatar;
        public int previousScore;
        public int currentScore;

        //List of string values to hold validation error messages
        public List<string> errorMessages = new List<string>();

       
        //Default Constructor
        public PlayerDetails()
        {
            name = "";
            formClass = "";
            username = "";
            password = "";
            avatar = 0;
            previousScore = 0;
            currentScore = 0;
        }

        //Field Constructor
        public PlayerDetails(string name, string formclass, string username, string password, int avatar, int previousScore, int currentScore)
        {
            this.name = name;
            this.formClass = formclass;
            this.username = username;
            this.password = password;
            this.avatar = avatar;
            this.previousScore = previousScore;
            this.currentScore = currentScore;
        }

        //Properties with Validation

        public string Name 
        { 
            get { return name; }
            set
            {
                //Presence check
                if (string.IsNullOrEmpty(value))
                {
                    errorMessages.Add("Please do not leave the Name field blank.");
                }
                //Digit check
                try
                {
                    for (int i = 0; i < value.Length; i++)
                    {
                        if (char.IsLetter(value[i]) || char.IsWhiteSpace(value[i]))
                        {
                            name = value;
                        }
                        else
                        {
                            throw new ArgumentException("You cannot enter numeric values into the name textbox, please reenter.");
                        }
                    }
                }
                catch (ArgumentException errorN)
                {
                    errorMessages.Add(errorN.Message);
                }

                
            }
        }
        public string FormClass 
        { 
            get { return formClass; }
            set
            {
                //Presence check
                if (string.IsNullOrEmpty(value))
                {
                    errorMessages.Add("Please do not leave the Form Class field blank.");
                }
                //Selected Item Check
                try
                {
                    if (!formClassItems.Contains(value))
                    {
                        throw new ArgumentException("Invalid form class, please select an option from the list.");
                    }
                }
                catch (ArgumentException errorFC)
                {
                    errorMessages.Add(errorFC.Message);
                }
                formClass = value;
            }
        }
        public string Username
        {
            get { return username; }

            set
            {
                //Presence check
                if (string.IsNullOrEmpty(value))
                {
                    errorMessages.Add("Please do not leave the Username field blank.");
                }
                //Username match check
                for (int i = 0; i < Settings.playerList.Count; i++)
                {
                    if (value == Settings.playerList[i].Username)
                    {
                        errorMessages.Add("This username is already taken, please choose another one");
                    }
                }
                    username = value;
            }
        }
        public string Password 
        { 
            get { return password; }
            set
            {
                //Presence check
                if (string.IsNullOrEmpty(value))
                {
                    errorMessages.Add("Please do not leave the Password field blank.");
                }
                //Length check
                else if (value.Length < 8)
                {
                    errorMessages.Add("Your password needs to be at least 8 characters.");
                }
                else
                {
                    password = value;
                }
            }
        }
        public int Avatar 
        { 
            get { return avatar; }
            set
            {
                //Presence check
                if (value == 0)
                {
                    errorMessages.Add("Please select your avatar.");
                }
                avatar = value;
            }
        }
        
        //Automated Properties
        public int PreviousScore { get; set; }
        public int CurrentScore { get; set; }



        //Method to return Validation Errors
        public string ValidationErrors()
        {
            string eMessages = string.Join(Environment.NewLine, errorMessages);
            return eMessages;
        }
    }
}
