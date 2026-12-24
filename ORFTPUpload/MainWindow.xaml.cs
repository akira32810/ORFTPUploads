
using ORFTPUpload.BusinessClass;
using ORFTPUpload.Model;
using System;
using System.Collections.Generic;
using System.IO;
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
using System.Security.Principal;

namespace ORFTPUpload
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
       
        }


        private void btnChoice1_Click_1(object sender, RoutedEventArgs e)
        {
            
            this.Hide();
            Choice_1 ch1 = new Choice_1();
            ch1.ShowDialog();

            LogView lv = new LogView();
           
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            System.Windows.Application.Current.Shutdown();
        }

        private void btnChoice2_Click_2(object sender, RoutedEventArgs e)
        {
            this.Hide();
            Choice_2 ch2 = new Choice_2();
            ch2.ShowDialog();
        }

        private void imgExitApp_MouseUp(object sender, MouseButtonEventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
