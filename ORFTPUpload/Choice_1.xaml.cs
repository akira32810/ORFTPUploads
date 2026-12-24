using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.IO;
using System.ComponentModel;
using ORFTPUpload.BusinessClass;
using ORFTPUpload.CustomClass;
using Ionic.Zip;
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace ORFTPUpload
{
    /// <summary>
    /// Interaction logic for Choice_1.xaml
    /// </summary>
    ///   [STAThread]
    public partial class Choice_1 : Window
    {

        private string RPTPath = "X:\\";

        private string groupFolder = string.Empty;

        private readonly BackgroundWorker worker = new BackgroundWorker();

        //private readonly BackgroundWorker zipWorker = new BackgroundWorker();

        private string PathToRPTImages = string.Empty;

        private string DateOfFolder = string.Empty;

        private string RedactedGroup = "group1";
        private string UnredactedGroup = "group0";

        private bool hcpSuccess = true;

        public Choice_1()
        {


            InitializeComponent();


           // Loaded += ToolWindow_Loaded;

            Loaded  += (sender, arg) => AppCustom.ToolWindow_Loaded(sender, arg, this);

            //get dropdown onload
            ch1_DDReportNum.ItemsSource = ListRPTFolder();
            ch1_DDReportNum.SelectedIndex = 0;


            //disable date to delete when first enter

            txt_ch1DateToDelete.IsEnabled = false;
            footerControlUpload.pbarHCPCopy.Visibility = Visibility.Hidden;


        }


        //choice for eagleRecorderWeb

            //list RPT main folder
        private List<string> ListRPTFolder()
        {
            try
            {
                List<string> folderDir = new List<string>();

                var directories = Directory.GetDirectories(RPTPath, "RPT*".ToLower(), SearchOption.TopDirectoryOnly);

          

                foreach (var dir in directories)
                {
                    string shortTextPath = dir.Substring(System.IO.Path.GetPathRoot(RPTPath).Length);

                    if (File.Exists(RPTPath + shortTextPath + ".txt"))
                    {
                        folderDir.Add(dir);
                    }
                }

                if (folderDir.Count == 0)
                {
                    ch1_txtSelectReport.Text = "Select EagleRecorder report (There are currently no valid report folder to select)";
                }

                return folderDir;
            }

            catch (DirectoryNotFoundException ex)
            {
                MessageBox.Show("There is something wrong or there are no RPT folder available: " + ex.Message, "Warning");
                 logFile.logError("Error:  " + ex.Message);
                return null;
               
            }
            
        }



        private async void ch1_btnsubmit_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                 //   ch1_btnsubmit.IsEnabled = false;

                    headerControl.imgHomebtn.IsEnabled = false;
                    //imgHomebtn.IsEnabled = false;


                    //testgetWindowOpen();



                    if ((bool)rdRedacted.IsChecked)
                    {
                        // MessageBox.Show("checked");
                        groupFolder = RedactedGroup;
             
                }

                    if ((bool)rdUnredacted.IsChecked)
                    {
                        groupFolder = UnredactedGroup;
                   
                    //MessageBox.Show("not checked");
                }

                    //1. move text file to image folder 
                    //2. rename text file to data.txt
                    //3. zip up the image folder in X drive
                    //4. rename the zip file
                    //5. upload to ftp.


                    //6. delete old zip file from ftp, delete zip file from X drive. delete original RPT folder

                    //7. what remain should be the only new zip file in ftp server

                    //path to move text file = 
                    string shortTextPathFile = RPTPath + ch1_DDReportNum.SelectedItem.ToString().Substring(System.IO.Path.GetPathRoot(RPTPath).Length) + ".txt";
                    string PathtoMoveTextFile = ch1_DDReportNum.SelectedItem.ToString() + "\\" + txt_ch1DateToUpload.Text + "\\data.txt";
                    PathToRPTImages = ch1_DDReportNum.SelectedItem.ToString() + "\\" + txt_ch1DateToUpload.Text;


                    string DirectoryToZip = PathToRPTImages;
                    string ZipFileToCreate_Upload = RPTPath + "image_" + txt_ch1DateToUpload.Text + ".zip";

          

                    ////validation step
                    if (string.IsNullOrEmpty(txt_ch1DateToUpload.Text) || !Validations.IsDirectoryExist(PathToRPTImages))
                    {
                        MessageBox.Show("Make sure the Recording Date to upload is valid and try again", "Warning");
                    }

                    else if (!((bool)rdRedacted.IsChecked) && !((bool)rdUnredacted.IsChecked))
                    {
                        MessageBox.Show("Make sure Redacted or Unredacted is selected");
                    }

                    else
                    {
                        //step 1, 2, 3, 4
                        if (File.Exists(shortTextPathFile) && Validations.IsDirectoryExist(PathToRPTImages))
                        {

                        //assign folderdate
                        DateOfFolder = txt_ch1DateToUpload.Text;

                            //copy then delete txt file to imageFolder
                            File.Copy(shortTextPathFile, PathtoMoveTextFile, true);
                            File.Delete(shortTextPathFile);

                            //zip up image folder

                            footerControlUpload.stackZipStatus.Visibility = Visibility.Visible;

                        //disable submit button
                            ch1_btnsubmit.IsEnabled = false;

                        //disable home link

                        headerControl.imgHomebtn.IsEnabled = false;
                        await Task.Run(() =>
                            {
                                using (var zipFile = new ZipFile())
                                {
                                    //disable submit button
                               

                                    // add content to zip here 
                                    zipFile.CompressionLevel = Ionic.Zlib.CompressionLevel.Default;
                                    //zipFile.SaveProgress += zipDotNetZip.SaveProgresses(form);
                                    zipFile.SaveProgress += (test, ee) => zipDotNetZip.SaveProgresses(test, ee, footerControlUpload);
                                    zipFile.AddDirectory(DirectoryToZip);
                                    zipFile.Save(ZipFileToCreate_Upload);
                                }
                            });

                        }



                        worker.WorkerReportsProgress = true;
                        worker.DoWork += Worker_DoWork;
                        worker.ProgressChanged += Worker_ProgressChanged;
                        worker.RunWorkerCompleted += Worker_RunWorkerCompleted;
                        worker.RunWorkerAsync();

                    }

            
            }
             
            catch (Exception ex)
            {
                MessageBox.Show("something is wrong:  " + ex.Message);
                logFile.logError("Error:  " + ex.Message);
            }



        }

   

        private void Worker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
           footerControlUpload.progressBar1.Value = e.ProgressPercentage;
        }

        private void Worker_DoWork(object sender, DoWorkEventArgs e)
        {
      
            string localUploadZipDate = string.Empty;

            string NameofZipFile = string.Empty;

       

            this.Dispatcher.Invoke((Action)(() =>
            {
                string ZipFileToCreate_Upload = RPTPath + "image_" + txt_ch1DateToUpload.Text + ".zip";

                //disable submit button
               // ch1_btnsubmit.IsEnabled = false;
       

                footerControlUpload.txtlabelFileName.Text = string.Empty;
                footerControlUpload.txtlabelWriting.Text = "Uploading file " + ZipFileToCreate_Upload + " to our ftp server, this may take a while.  Please wait...";
                footerControlUpload.txtCurrentStatus.Text = "Uploading...";

                footerControlUpload.stackZipStatus.Visibility = Visibility.Visible;

                NameofZipFile = "image_" + txt_ch1DateToUpload.Text + ".zip";

                localUploadZipDate = ZipFileToCreate_Upload;


            }));

            ftp ftpClient = new ftp(System.Configuration.ConfigurationManager.AppSettings["FtpServer"], System.Configuration.ConfigurationManager.AppSettings["FtpUser"], System.Configuration.ConfigurationManager.AppSettings["FtpPassword"]);
            ftpClient.uploadEdited("" + groupFolder + "/"+NameofZipFile, localUploadZipDate, worker);
            ftpClient = null;


        

            //send file to their ftp server.
            if (groupFolder==RedactedGroup)
            {

                this.Dispatcher.Invoke((Action)(() =>
                {
                   footerControlUpload.txtlabelWriting.Text = "Uploading file " + localUploadZipDate + " to the Partner Agency FTP Server, please wait...";
                }));

           ftpClient = new ftp(System.Configuration.ConfigurationManager.AppSettings["PartnerFtpServer"], System.Configuration.ConfigurationManager.AppSettings["PartnerFtpUser"], System.Configuration.ConfigurationManager.AppSettings["PartnerFtpPassword"]);
                ftpClient.delete("Public/" + NameofZipFile);
                ftpClient.uploadEdited("Public/"+NameofZipFile, localUploadZipDate, worker);
                ftpClient = null;
            }

            else if (groupFolder != RedactedGroup)
            {
                bool copySuccess = false;

                Task.Run(async () =>
                {
                    copySuccess = await CopyToHCP_RestFul.RestFulDataCopyHCP(PathToRPTImages, DateOfFolder, footerControlUpload.txtStatusHCPCopy, footerControlUpload.pbarHCPCopy);

                }).Wait();

                if (!copySuccess)
                {
                    hcpSuccess = false;
                    MessageBox.Show("Something went wrong when copying file to HCP Server RestFul service, please contact admin");
                   
                }
            }


        }


        private void Worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
              footerControlUpload.txtCurrentStatus.Text = "File upload completed!";
               footerControlUpload.stackZipStatus.Visibility = Visibility.Hidden;

                string ftpFiletoDelete = string.Empty;

                this.Dispatcher.Invoke((Action)(() =>
                {
                //delete all files;
                string ZipFileToCreate_Upload = RPTPath + "image_" + txt_ch1DateToUpload.Text + ".zip";
                    string LocalRPTToDelete = ch1_DDReportNum.SelectedItem.ToString();
                    string shortTextPathFile = RPTPath + ch1_DDReportNum.SelectedItem.ToString().Substring(System.IO.Path.GetPathRoot(RPTPath).Length) + ".txt";

                    string NameofZipFile = "image_" + txt_ch1DateToUpload.Text + ".zip";

                    ftpFiletoDelete = groupFolder + "/image_" + txt_ch1DateToDelete.Text + ".zip";

                //validation before delete.

                ftp clientConnWsftp = new ftp(System.Configuration.ConfigurationManager.AppSettings["FtpServer"], System.Configuration.ConfigurationManager.AppSettings["FtpUser"], System.Configuration.ConfigurationManager.AppSettings["FtpPassword"]);

                    ftp clientConnPropAppr = new ftp(System.Configuration.ConfigurationManager.AppSettings["PartnerFtpServer"], System.Configuration.ConfigurationManager.AppSettings["PartnerFtpUser"], System.Configuration.ConfigurationManager.AppSettings["PartnerFtpPassword"]);

                    bool isWsftpUploadCorrectly = Validations.isFileExistValidateFileSize(clientConnWsftp, ZipFileToCreate_Upload, groupFolder + "/" + NameofZipFile);

                    bool isPropApprUploadCorrectly = Validations.isFileExistValidateFileSize(clientConnPropAppr, ZipFileToCreate_Upload, "Public/" + NameofZipFile);

                    bool issueDetected = false;

                    clientConnWsftp = null;

                    clientConnPropAppr = null;


                    if (groupFolder == RedactedGroup)
                    {

                        if (!isWsftpUploadCorrectly || !isPropApprUploadCorrectly)
                        {
                            MessageBox.Show("Something wrong during ftp upload, please contact Admin");
                            issueDetected = true;
                        }

                    }

                    else if (groupFolder != RedactedGroup)
                    {
                        if (!isWsftpUploadCorrectly)
                        {
                            MessageBox.Show("Something wrong during ftp upload or files copy, please contact Admin");
                            issueDetected = true;
                        }
                    }

                //if there is no problem, start to delete file.
                if (issueDetected == false && hcpSuccess)
                    {

                        // delete


                        if (File.Exists(ZipFileToCreate_Upload))
                        {
                          File.Delete(ZipFileToCreate_Upload);
                        }

                        if (Directory.Exists(LocalRPTToDelete))
                        {
                         Directory.Delete(LocalRPTToDelete, true);
                        }

                        if (File.Exists(shortTextPathFile))
                        {
                         File.Delete(shortTextPathFile);
                        }

                    }



                    txt_ch1DateToUpload.Text = string.Empty;
                    txt_ch1DateToDelete.Text = string.Empty;

                    ch1_btnsubmit.IsEnabled = true;

                    headerControl.imgHomebtn.IsEnabled = true;

                }));

                //delete older request zip file from ftp
                ftp ftpClient = new ftp(System.Configuration.ConfigurationManager.AppSettings["FtpServer"], System.Configuration.ConfigurationManager.AppSettings["FtpUser"], System.Configuration.ConfigurationManager.AppSettings["FtpPassword"]);
                ftpClient.delete(ftpFiletoDelete);
                ftpClient = null;
            }

            catch (Exception ex)
            {
                MessageBox.Show("Something is wrong, please contact admin: " + ex.Message);
                logFile.logError("Error:  " + ex.Message);
            }
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void rdRedacted_Checked(object sender, RoutedEventArgs e)
        {
            txt_ch1DateToDelete.IsEnabled = true;
        }

        private void rdUnredacted_Checked(object sender, RoutedEventArgs e)
        {
            txt_ch1DateToDelete.Text = string.Empty;
            txt_ch1DateToDelete.IsEnabled = true;
        }
    }

    
}
