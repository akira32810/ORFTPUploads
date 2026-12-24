using Ionic.Zip;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace ORFTPUpload.BusinessClass
{
  
    class zipDotNetZip
    {

        public static void SaveProgresses(object sender, SaveProgressEventArgs e, UserControlUploadFooter uploadFooter)
        {

            uploadFooter.Dispatcher.Invoke((Action)delegate
            {
                if (e.EventType == ZipProgressEventType.Saving_Started)
                {
                    //MessageBox.Show("Begin Saving: " + e.ArchiveName);
                    uploadFooter.stackZipStatus.Visibility = Visibility.Visible;
         
                    uploadFooter.txtCurrentStatus.Text = "Compressing zip file, please wait...";
                 

                }
                else if (e.EventType == ZipProgressEventType.Saving_BeforeWriteEntry)
                {
                    uploadFooter.txtlabelWriting.Text = "Writing: " + e.CurrentEntry.FileName + " (" + (e.EntriesSaved + 1) + "/" + e.EntriesTotal + ")";
                    uploadFooter.txtlabelFileName.Text = "Filename:" + e.CurrentEntry.LocalFileName;

                    uploadFooter.progressBar2.Maximum = e.EntriesTotal;
                    uploadFooter.progressBar2.Value = e.EntriesSaved + 1;
                }
                else if (e.EventType == ZipProgressEventType.Saving_EntryBytesRead)
                {
                    uploadFooter.progressBar1.Value = (int)((e.BytesTransferred * 100) / e.TotalBytesToTransfer);
                }
                else if (e.EventType == ZipProgressEventType.Saving_Completed)
                {
                    //MessageBox.Show("Done: " + e.ArchiveName);
                    uploadFooter.txtCurrentStatus.Text = "zip files complete";
                    uploadFooter.stackZipStatus.Visibility = Visibility.Hidden;


                }

            });



        }
    }
}
