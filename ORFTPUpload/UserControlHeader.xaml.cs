using ORFTPUpload.BusinessClass;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ORFTPUpload
{
    /// <summary>
    /// Interaction logic for UserControlHeader.xaml
    /// </summary>
    public partial class UserControlHeader : UserControl
    {
        public UserControlHeader()
        {
            InitializeComponent();
        }

        private void imgHomebtn_MouseUp(object sender, MouseButtonEventArgs e)
        {
   
            Window.GetWindow(this).Hide();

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

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {

            // List<string> logdata = new List<string>();

            // DBHandler logHandler = new DBHandler();
            //logdata = logHandler.LogDisplay("both");

            LogView LogData = new LogView();

            // //LogData.rtbLogView.Text = string.Empty;
            // foreach (var line in logdata)
            // {
            //     LogData.rtbLogView.Text += line + Environment.NewLine;
            // }

            LogData.ShowDialog();
        }
    }
}
