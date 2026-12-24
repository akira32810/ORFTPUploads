using Ionic.Zip;
using ORFTPUpload.BusinessClass;
using ORFTPUpload.CustomClass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ORFTPUpload
{
    /// <summary>
    /// Interaction logic for Choice_2.xaml
    /// </summary>
    public partial class Choice_2 : Window
    {
        private string RPTPath = "X:\\";

        private string groupFolder = "group2";

        private readonly BackgroundWorker worker = new BackgroundWorker();

        private readonly BackgroundWorker zipWorker = new BackgroundWorker();






        public Choice_2()
        {
            InitializeComponent();

            //            ch2_DDReportNum.ItemsSource = ListRPTFolder();


            Loaded += (sender, arg) => AppCustom.ToolWindow_Loaded(sender, arg, this);

            ch2_DDRecorderReport.ItemsSource = ListRPTFiles();
            ch2_DDRecorderReport.SelectedIndex = 0;

           


        }



        private List<string> ListRPTFiles()
        {
            try
            {
                List<string> RPTFile = new List<string>();

                var directories = Directory.GetDirectories(RPTPath, "RPT*".ToLower(), SearchOption.TopDirectoryOnly);

                var files = Directory.GetFiles(RPTPath, "RPT*".ToLower(), SearchOption.TopDirectoryOnly);


                foreach (var file in files)
                { 
                        RPTFile.Add(file);                
                }

                if (RPTFile.Count == 0)
                {
                    lblSelectRecorder.Text = "Select EagleRecorder report (There are currently no valid report folder to select)";
                }

                return RPTFile;
            }

            catch (DirectoryNotFoundException ex)
            {
                MessageBox.Show("There is something wrong or there are no RPT folder available: " + ex.Message, "Warning");
                logFile.logError("Error:  " + ex.Message);
                return null;

            }

        }



        private void imgHomebtn_MouseUp(object sender, MouseButtonEventArgs e)
        {
            this.Hide();
            MainWindow mainWin = new MainWindow();
            mainWin.ShowDialog();


        }

        private void imgHomebtn_MouseEnter(object sender, MouseEventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void imgHomebtn_MouseLeave(object sender, MouseEventArgs e)
        {
            this.Cursor = Cursors.Arrow;
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private async void ch2_btnsubmit_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                ch2_btnsubmit.IsEnabled = false;

                headerControl.imgHomebtn.IsEnabled = false;

                if (!isRegexCorrect())
                    {
                        return;
                    }

                    if (!rdOneDay.IsChecked.Value && !rdConMonth.IsChecked.Value && !rdConYear.IsChecked.Value)
                    {
                        MessageBox.Show("Index Data must be selected", "Warning");
                        return;
                    }


        

                    //after check 
                    /*
                    1. rename rpt to data_txtch2dataupload.txt
                    2. zip file with same name as step 1.
                    3. Uploapad file to ftp server. (if step is on daily, then create another text file, move it to sftp for vendor)
                    4. Clarify if file has been upload successfully.
                    5. Delete days if it is month, and delete month and days if it is year.

                    */

                    string shortTextPathFile = ch2_DDRecorderReport.SelectedItem.ToString();
                    string PathToMoveTextFile = RPTPath + "data_" + txt_ch2DateUpload.Text + ".txt";

                    string ZipFileToCreate_Upload = RPTPath + "data_" + txt_ch2DateUpload.Text + ".zip";





                    //MessageBox.Show(shortTextPathFile);

            

         

                    if (File.Exists(shortTextPathFile))
                    {
      
                   
                    await Task.Run(() =>
                    {
                        var uploadText = string.Empty;
                        bool rdOneDayValue = false;
                        this.Dispatcher.Invoke((Action)(() =>
                        {
                            uploadText = txt_ch2DateUpload.Text;
                            footerControlUpload.txtCurrentStatus.Text = "Creating PFA text file, please wait..";
                            footerControlUpload.Visibility = Visibility.Visible;
                            rdOneDayValue = rdOneDay.IsChecked.Value;


                        }));



                        if (File.Exists(PathToMoveTextFile))
                        {
                            File.Delete(PathToMoveTextFile);
                        }

                        File.Copy(shortTextPathFile, PathToMoveTextFile);

                      //  ParsePFA.ParseTxtFile(PathToMoveTextFile, RPTPath + "data_" + uploadText + "_PFA.txt");

                        if (rdOneDayValue)
                        {

                            ParsePFA.ParseTxtFile(PathToMoveTextFile, RPTPath + "data_" + uploadText + "_PFA.txt");

                        }



                    });
                    //zip up text folder folder

                    await Task.Run(() =>
                        {
                            using (var zipFile = new ZipFile())
                            {


                            // add content to zip here 
                            zipFile.CompressionLevel = Ionic.Zlib.CompressionLevel.Default;
                            //zipFile.SaveProgress += zipDotNetZip.SaveProgresses(form);
                            zipFile.SaveProgress += (test, ee) => zipDotNetZip.SaveProgresses(test, ee, footerControlUpload);
                                zipFile.AddFile(PathToMoveTextFile);
                                zipFile.Save(ZipFileToCreate_Upload);
                            }
                        });

                        worker.WorkerReportsProgress = true;
                        worker.DoWork += Worker_DoWork;
                        worker.ProgressChanged += Worker_ProgressChanged;
                        worker.RunWorkerCompleted += Worker_RunWorkerCompleted;
                        worker.RunWorkerAsync();

                    }

 


                //  MessageBox.Show(rdConYear.IsChecked.Value);

            }


            
            catch (Exception ex)
            {
                //MessageBox.Show("something is wrong:  " + ex.Message);
                logFile.logError("Error:  " + ex.Message);
            }

            finally
            {

                ch2_btnsubmit.IsEnabled = true;

                headerControl.imgHomebtn.IsEnabled = true;

            }

        }

        private bool isRegexCorrect()
        {
            var regex = string.Empty;
            if ((bool)rdOneDay.IsChecked)
            {
                regex = @"^\d{4}-((0\d)|(1[012]))-(([012]\d)|3[01])$";

                var match = Regex.Match(txt_ch2DateUpload.Text, regex);

                if (!match.Success || string.IsNullOrEmpty(txt_ch2DateUpload.Text))
                {
                    MessageBox.Show("Format is not correct and need to be yyyy-mm-dd");
                    return false;
                }

            }

            else if ((bool)rdConMonth.IsChecked)
            {
                regex = @"^\d{4}-((0\d)|(1[012]))$";
                var match = Regex.Match(txt_ch2DateUpload.Text, regex);

                if (!match.Success || string.IsNullOrEmpty(txt_ch2DateUpload.Text))
                {
                    MessageBox.Show("Format is not correct and need to be yyyy-mm");
                    return false;
                }

            }

            else if ((bool)rdConYear.IsChecked)
            {
                regex = @"^\d{4}$";
                var match = Regex.Match(txt_ch2DateUpload.Text, regex);

                if (!match.Success || string.IsNullOrEmpty(txt_ch2DateUpload.Text))
                {
                    MessageBox.Show("Format is not correct and need to be yyyy");
                    return false;
                }
            }

                return true;
        }

        #region click events for radio button
        private void rdOneDay_Checked(object sender, RoutedEventArgs e)
        {
            lblEnterDateUpload.Text = "Enter Recording Date to upload (i.e. 2008-06-01)";
        }

        private void rdConMonth_Checked(object sender, RoutedEventArgs e)
        {
            lblEnterDateUpload.Text = "Enter Consolidated Month to upload (i.e. 2008-06)";
        }


        private void rdConYear_Checked(object sender, RoutedEventArgs e)
        {
            lblEnterDateUpload.Text = "Enter Consolidated Year to upload (i.e. 2005)";
        }

        #endregion

        #region worker for upload
        private void Worker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            footerControlUpload.progressBar1.Value = e.ProgressPercentage;
        }

        private void Worker_DoWork(object sender, DoWorkEventArgs e)
        {

            string localUploadZipDate = string.Empty;

            string NameofZipFile = string.Empty;

            bool isRdOneDay = false;

            string TextFilePFAToUpload = string.Empty;
            string TextFileNamePFA = string.Empty;

            this.Dispatcher.Invoke((Action)(() =>
            {
         
                string ZipFileToCreate_Upload = RPTPath + "data_" + txt_ch2DateUpload.Text + ".zip";

                footerControlUpload.txtlabelFileName.Text = string.Empty;
                footerControlUpload.txtlabelWriting.Text = "Uploading file " + ZipFileToCreate_Upload + " to our ftp server, please wait...";
                footerControlUpload.txtCurrentStatus.Text = "Uploading...";

                footerControlUpload.stackZipStatus.Visibility = Visibility.Visible;

                NameofZipFile = "data_" + txt_ch2DateUpload.Text + ".zip";

                localUploadZipDate = ZipFileToCreate_Upload;

      

                if (rdOneDay.IsChecked.Value)
                {
                    isRdOneDay = true;
                    TextFilePFAToUpload = RPTPath + "data_" + txt_ch2DateUpload.Text + "_PFA.txt";

                    TextFileNamePFA = "data_" + txt_ch2DateUpload.Text + "_PFA.txt";


                }


            }));

            ftp ftpClient = new ftp(System.Configuration.ConfigurationManager.AppSettings["FtpServer"], System.Configuration.ConfigurationManager.AppSettings["FtpUser"], System.Configuration.ConfigurationManager.AppSettings["FtpPassword"]);
            ftpClient.uploadEdited("" + groupFolder + "/" + NameofZipFile, localUploadZipDate, worker);
            ftpClient = null;


            //send zip file to Partner Agency 8-26-2019.

            ftp ftpClientPA = new ftp(System.Configuration.ConfigurationManager.AppSettings["PartnerFtpServer"], System.Configuration.ConfigurationManager.AppSettings["PartnerFtpUser"], System.Configuration.ConfigurationManager.AppSettings["PartnerFtpPassword"]);
            ftpClientPA.delete("Public/" + NameofZipFile);
            ftpClientPA.uploadEdited("Public/" + NameofZipFile, localUploadZipDate, worker);
            ftpClientPA = null;


            //continue....

            //send file to their ftp server.
            if (isRdOneDay)
            {

                this.Dispatcher.Invoke((Action)(() =>
                {
                    footerControlUpload.txtlabelWriting.Text = "Uploading file " + localUploadZipDate + " to Vendor FTP Server, please wait...";
                }));

                sftp.UploadSFTPFile(System.Configuration.ConfigurationManager.AppSettings["VendorSftpServer"], System.Configuration.ConfigurationManager.AppSettings["VendorSftpUser"], System.Configuration.ConfigurationManager.AppSettings["VendorSftpPassword"], TextFilePFAToUpload, "/", 22);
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
                    string ZipFileToCreate_Upload = RPTPath + "data_" + txt_ch2DateUpload.Text + ".zip";
                    string LocalRPTToDelete = ch2_DDRecorderReport.SelectedItem.ToString();
                    string shortTextPathFile = RPTPath + "data_" + txt_ch2DateUpload.Text + ".txt";

                    string NameofZipFile = "data_" + txt_ch2DateUpload.Text + ".zip";
                    string NameofTextFile = "data_" + txt_ch2DateUpload.Text + "_PFA.txt";

                    //  ftpFiletoDelete = groupFolder + "/data_" + txt_ch1DateToDelete.Text + ".zip";

                    //validation before delete.

                    ftp clientConnWsftp = new ftp(System.Configuration.ConfigurationManager.AppSettings["FtpServer"], System.Configuration.ConfigurationManager.AppSettings["FtpUser"], System.Configuration.ConfigurationManager.AppSettings["FtpPassword"]);


                    bool isWsftpUploadCorrectly = Validations.isFileExistValidateFileSize(clientConnWsftp, ZipFileToCreate_Upload, groupFolder + "/" + NameofZipFile);

                   

                    bool issueDetected = false;

                    clientConnWsftp = null;





                    if (rdOneDay.IsChecked.Value)
                    {
                        bool isVendorUploadCorrectly = Validations.isSFTPFileExist(System.Configuration.ConfigurationManager.AppSettings["VendorSftpServer"], System.Configuration.ConfigurationManager.AppSettings["VendorSftpUser"], System.Configuration.ConfigurationManager.AppSettings["VendorSftpPassword"], "/" + NameofTextFile, 22);

                        if (!isWsftpUploadCorrectly || !isVendorUploadCorrectly)
                        {
                            MessageBox.Show("Something wrong during ftp upload, please contact Admin");
                            issueDetected = true;
                        }

                    }

                    else if (!rdOneDay.IsChecked.Value)
                    {
                        if (!isWsftpUploadCorrectly)
                        {
                            MessageBox.Show("Something wrong during ftp upload, please contact Admin");
                            issueDetected = true;
                        }
                    }

                    //if there is no problem, start to delete file from wsftp (if month and year)
                    if (issueDetected == false)
                    {

                        // delete

                        //local files delete
                        if (File.Exists(ZipFileToCreate_Upload))
                        {
                            File.Delete(ZipFileToCreate_Upload);
                        }

                        if (File.Exists(LocalRPTToDelete))
                        {
                            File.Delete(LocalRPTToDelete);
                        }

                        if (File.Exists(shortTextPathFile))
                        {
                            File.Delete(shortTextPathFile);
                        }

                        if (File.Exists(RPTPath + NameofTextFile))
                        {
                            File.Delete(RPTPath + NameofTextFile);
                        }

                    }

                  //  txt_ch2DateUpload.Text = string.Empty;

                    //delete older zip files depending either selecting month or year on index
                    CleanupFiles.filesToDeleteFromWSFTP(txt_ch2DateUpload.Text, groupFolder);

                }));

      

            }

            catch (Exception ex)
            {
                //MessageBox.Show("Something is wrong, please contact admin: " + ex.Message);
                logFile.logError("Error:  " + ex.Message);
            }
        }

        #endregion



        }
    }
