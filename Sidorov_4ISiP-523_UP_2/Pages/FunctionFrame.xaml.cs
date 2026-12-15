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

namespace Sidorov_4ISiP_523_UP_2.Pages
{
    /// <summary>
    /// Логика взаимодействия для FunctionFrame.xaml
    /// </summary>
    public partial class FunctionFrame : Page
    {
        public string Username;
        public string Title;
        public FunctionFrame()
        {
            InitializeComponent();
            MainFunctionFrame.NavigationService.Navigate(new CatalogPage());
            Application.Current.MainWindow.Title = "Каталог товаров";
        }

        /// <summary>
        /// При загрузке задает доступный пользователю функционал
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if(MainWindow.user != null)
            {
                Username = MainWindow.user.FIO;
                if(MainWindow.user.RoleID != 3)
                {
                    OrdersBtn.Visibility = Visibility.Visible;
                }
                else
                {
                    OrdersBtn.Visibility = Visibility.Collapsed;
                }
            }
            else
            {
                Username = "Гость";
                OrdersBtn.Visibility = Visibility.Collapsed;
            }
            
            UsernameTB.Text = Username;
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthPage());
            Application.Current.MainWindow.Title = "Авторизация";
        }

        private void ProductsBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFunctionFrame.Navigate(new CatalogPage());
            Application.Current.MainWindow.Title = "Каталог товаров";
        }

        private void OrdersBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFunctionFrame.Navigate(new OrdersPage());
            Application.Current.MainWindow.Title = "Страница заказов";
        }
    }
}
