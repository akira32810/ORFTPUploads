using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ORFTPUpload.BusinessClass
{
    class logFile
    {

        public static string logError(string errorMessage)
        {
            try
            {

                DBHandler dbLog = new DBHandler();
                dbLog.AddLog(System.Security.Principal.WindowsIdentity.GetCurrent().Name, errorMessage, "FTP");

                File.AppendAllText(System.Configuration.ConfigurationManager.AppSettings["ErrorLogPath"] + "log_ORFTPError.txt", errorMessage + "(User: "+ System.Security.Principal.WindowsIdentity.GetCurrent().Name +") - "+DateTime.Now+"" + System.Environment.NewLine + System.Environment.NewLine);
                return "";
            }
            
            catch
            {
                return "Cannot save error to log file, contact Admin";
            }

        }

        public static string logErrorHCP(string errorMessage)
        {
            try
            {
                //email and then log
                DBHandler dbLog = new DBHandler();
                dbLog.AddLog(System.Security.Principal.WindowsIdentity.GetCurrent().Name, errorMessage, "HCP");
                EmailUserError(errorMessage);
                File.AppendAllText(System.Configuration.ConfigurationManager.AppSettings["ErrorLogPath"] + "log_ORFTPErrorHCP.txt", errorMessage + "(User: " + System.Security.Principal.WindowsIdentity.GetCurrent().Name + ") - " + DateTime.Now + "" + System.Environment.NewLine + System.Environment.NewLine);
                return "";
            }

            catch (Exception e)
            {
                return "Cannot save error to log file, contact Admin";
            }

        }

        public static void EmailUserError(string errorMessages)
        {
            List<string> emailList = new List<string>();
            emailList.Add("developer@public.example.com");
            emailList.Add("staff3@public.example.com");
            emailList.Add("staff4@public.example.com");
            emailList.Add("staff5@public.example.com");
            emailList.Add("staff6@public.example.com");
            EmailClass mymail = new EmailClass();
            mymail.mailservername = System.Configuration.ConfigurationManager.AppSettings["EmailSMTPServer"];
            mymail.fromEmail = System.Configuration.ConfigurationManager.AppSettings["NoReplyEmail"];
            mymail.mailSubject = "Error Notice on ORFTP/HCP";
            mymail.mailToUser = emailList;
            mymail.mailBody = errorMessages;
            mymail.SendMail();

        }


    }
}
