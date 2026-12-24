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
    /// Interaction logic for LogView.xaml
    /// </summary>
    public partial class LogView : Window
    {
        public LogView()
        {
            InitializeComponent();
        }

        private void CBErrorLog_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //LogView logView = new LogView();

            rtbLogView.Text = string.Empty;
            List<string> logdata = new List<string>();
            DBHandler mylog = new DBHandler();
            ComboBoxItem ComboItem = (ComboBoxItem)CBErrorLog.SelectedItem;
            string name = ComboItem.Name;
            if (name == "cbiHCPErrors")
            {
               logdata = mylog.LogDisplay("hcp");
            }
            else if (name == "cbiFTPErrors")
            {
               logdata =  mylog.LogDisplay("ftp");
            }

            else
              logdata =  mylog.LogDisplay("both");



            foreach (var line in logdata)
            {
             rtbLogView.Text += line + Environment.NewLine;
            }

      

        }
    }
}
