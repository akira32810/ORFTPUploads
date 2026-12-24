using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ORFTPUpload.BusinessClass
{
    class CopyToHCP
    {
        const string HCPPath = "\\\\192.0.2.10\\Microfiche_Microfiche-Data\\Data\\";

        public static string FullDestDir = string.Empty;
       
        public static bool CopyHCP(string sourceFolder, string destdirName)
        {

            try
            {

                FullDestDir = HCPPath + destdirName;

                DirectoryInfo dir = new DirectoryInfo(sourceFolder);



                if (!dir.Exists)
                {

                    throw new DirectoryNotFoundException("source directory does not exist or could not be found: " + sourceFolder);
                }

                if (!Directory.Exists(FullDestDir))
                {
                    Directory.CreateDirectory(FullDestDir);


                }

                else if (Directory.Exists(FullDestDir) && dir.GetFiles().Length > 0)
                {
                    var datetimeNow = DateTime.Now.ToString("yyyyMMddTHHmmss");
                    FullDestDir = HCPPath + destdirName + "_" + datetimeNow;

                    Directory.CreateDirectory(FullDestDir);


                }




                //get the files in the dir. and copy them to the new location

                FileInfo[] files = dir.GetFiles();

                foreach (FileInfo file in files)
                {
                    string temppath = FullDestDir + "\\" + file.Name;
                    file.CopyTo(temppath, false);
                }

                return true;

            }

            catch
            {
                Console.WriteLine("Something is wrong. Record to log");
                return false;
            }


            //if (isSizeFolderMatch(sourceFolder, FullDestDir))

            //    return true;

            //else
            //    return false;


        }

        public static bool isSizeFolderMatch(string sourceFolder )
        {
            long sourcesize = 0;

            long destsize = 0;

            DirectoryInfo sourcedir = new DirectoryInfo(sourceFolder);
            FileInfo[] filesize_source = sourcedir.GetFiles();

            foreach(FileInfo file in filesize_source )
            {
                sourcesize += file.Length;
            }

            DirectoryInfo destdir = new DirectoryInfo(FullDestDir);
            FileInfo[] filesize_dest = destdir.GetFiles();

            foreach(FileInfo file in filesize_dest)
            {
                destsize += file.Length;
            }

            if (sourcesize == destsize)
                return true;


            else
                return false;


        }

    }
}
