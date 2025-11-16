using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NormansQuiz_AS2_SSD
{
    public class BonusQ
    {
        //Default Constructor
        public BonusQ()
        {
            BonusQuestion = "";
            AnswerText = "";
        }

        //Constructor with parameters
        public BonusQ(string question, string answer)
        {
            BonusQuestion = question;
            AnswerText = answer;
        }
        
        //Automated Properties
        public string BonusQuestion { get; set; }
        public string AnswerText { get; set; }

    }
}
