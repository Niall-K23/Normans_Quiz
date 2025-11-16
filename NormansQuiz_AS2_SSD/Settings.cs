using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NormansQuiz_AS2_SSD
{
    public class Settings
    {
        //Global variables
        public static int scoreDuringQuiz;
        public static string nameDuringQuiz;

        //Global lists (Player & Bonus Questions/Answers)
        public static List<PlayerDetails> playerList = new List<PlayerDetails>(); 
        
        public static List<BonusQ> bonusQList = new List<BonusQ>();
        public static List<BonusQ> banswerList = new List<BonusQ>();


        //Method to write player details to textfile
        public static void Save()
        {
            StreamWriter sw = new StreamWriter("../../PlayerDetails.txt");

            for (int i = 0; i < playerList.Count; i++)
            {
                sw.WriteLine(playerList[i].Name);
                sw.WriteLine(playerList[i].FormClass);
                sw.WriteLine(playerList[i].Username);
                sw.WriteLine(playerList[i].Password);
                sw.WriteLine(playerList[i].Avatar);
                sw.WriteLine(playerList[i].PreviousScore);
                sw.WriteLine(playerList[i].CurrentScore);
            }

            sw.Close();
        }
    }
}
