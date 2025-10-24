using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Software2ProjectNew
{
    public static class LogFile
    {
        private static readonly string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "log_history.txt");

        public static void LoginAttempt(string username, bool successOrFail)
        {
            try
            {
                string time = DateTime.Now.ToString("MM-dd-yyyy HH:mm:ss");
                string attemptStatus;
                if (successOrFail == true)
                {
                    attemptStatus = "SUCCESS";
                }
                else
                {
                    attemptStatus = "FAILED";
                }
                using(StreamWriter sw = new StreamWriter(filePath, true))
                {
                    sw.WriteLine($"{time} - {username} - {attemptStatus}");
                }
                
                    

            }
            catch(Exception e)
            {
                MessageBox.Show($"Failed to write to log - {e}");
            }
        }
    }
}
