using System.Windows;
using System.Windows.Controls;

namespace AppKeyPass_Shihova
{
    public partial class MainWindow : Window
    {
        public static MainWindow Init;
        public static string Token;
        public MainWindow()
        {
            InitializeComponent();
            Init = this;
            OpenPages(new Pages.Login());
        }
        public void OpenPages(Page openPage) 
        {
            frame.Navigate(openPage);
        }
    }
}