using System.Windows;
using System.Windows.Controls;
using PR8.Pages;



namespace PR8
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new LoginPage());
        }
    }
}