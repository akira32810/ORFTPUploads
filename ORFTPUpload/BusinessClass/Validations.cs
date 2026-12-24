using Renci.SshNet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ORFTPUpload.BusinessClass
{
    class Validations
    {
        public static bool IsDirectoryExist(string path)
        {
            if (Directory.Exists(path))
            {
                return true;
            }

            else
            {
                return false;
            }
        }

        public static bool IsFileExist (string pathToFile)
        {
            if (File.Exists(pathToFile))
            {
                return true;
            }

            else
            {
                return false;
            }
        }


        public static bool isFTPFileExist(string path)
        {
            ftp ftpClient = new ftp(System.Configuration.ConfigurationManager.AppSettings["FtpServer"], System.Configuration.ConfigurationManager.AppSettings["FtpUser"], System.Configuration.ConfigurationManager.AppSettings["FtpPassword"]);

            long FtpfileSize = ftpClient.getFileSize(path);

            ftpClient = null;
            if (FtpfileSize > 0)
            {
                return true;
            }

            else
            {
                return false;
            }
            
            
        }

        public static bool isFileExistValidateFileSize(ftp clientConn, string localPath, string FTPpath)
        {

           // ftp ftpClient = new ftp(System.Configuration.ConfigurationManager.AppSettings["FtpServer"], System.Configuration.ConfigurationManager.AppSettings["FtpUser"], System.Configuration.ConfigurationManager.AppSettings["FtpPassword"]);
          

            long FTPFileSizeofFile = clientConn.getFileSize(FTPpath);

            clientConn = null;

            //get length of localFile
            FileInfo lfile = new FileInfo(localPath);
            long localFileSize = lfile.Length;


      //      MessageBox.Show("local file: " + localFileSize + "ftp file size: " + FTPFileSizeofFile);

            if (FTPFileSizeofFile == localFileSize)

                return true;

            else
                return false;

        }



        public static bool isSFTPFileExist(string host, string username, string password, string filePath, int port)
        {

            using (SftpClient client = new SftpClient(host, port, username, password))
            {
                client.Connect();

                if (client.Exists(filePath))
                {
                  //  MessageBox.Show("file sftp exists");
                  
                    return true;

                }

            }

          return false;
     
        }




    }
}
