using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace ORFTPUpload.BusinessClass
{
    class CleanupFiles
    {
        public static void filesToDeleteFromWSFTP(string InputValue, string groupfolder)
        {



            if (!Regex.Match(InputValue, @"^\d{4}-((0\d)|(1[012]))-(([012]\d)|3[01])$").Success)
            {

                ftp ftpClient = new ftp(System.Configuration.ConfigurationManager.AppSettings["FtpServer"], System.Configuration.ConfigurationManager.AppSettings["FtpUser"], System.Configuration.ConfigurationManager.AppSettings["FtpPassword"]);

                List<string> FilesFromWSFTP = ftpClient.getdirectoryContentSimple(groupfolder + "/");


                //connect to ftp
                //get list of files from ftp
                // if it is data_2018-03, delete anything that is data_2018-03-*.zip, if it is data_2018, delete anything with data_2018-*-*.zip (add to list)
                var regex_m = @"^\d{4}-((0\d)|(1[012]))$";
                var regex_y = @"^\d{4}$";


                var match_m = Regex.Match(InputValue, regex_m);
                var match_y = Regex.Match(InputValue, regex_y);

                if (!string.IsNullOrEmpty(InputValue) && match_m.Success)
                {
                    foreach (var file in FilesFromWSFTP)
                    {

                        if (Regex.Match(file, "^data_" + InputValue + "-.*.zip").Success)
                        {
                            ftpClient.delete(groupfolder + "/" + file);
                        }
                    }


                }

                else if (!string.IsNullOrEmpty(InputValue) && match_y.Success)
                {
                    foreach (var file in FilesFromWSFTP)
                    {
                        if (Regex.Match(file, "^data_" + InputValue + "-.*.zip").Success)
                        {
                            ftpClient.delete(groupfolder + "/" + file);
                        }
                    }
                }

                ftpClient = null;

            }

       

        }

    }
}
