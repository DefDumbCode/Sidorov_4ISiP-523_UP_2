using Sidorov_4ISiP_523_UP_2.Pages;
using System.Windows;

namespace Sidorov_4ISiP_523_UP_2
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static Users_ user;
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.NavigationService.Navigate(new AuthPage());
        }
    }
}
