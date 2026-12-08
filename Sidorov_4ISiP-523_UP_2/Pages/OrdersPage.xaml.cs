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
    /// Логика взаимодействия для OrdersPage.xaml
    /// </summary>
    public partial class OrdersPage : Page
    {
        private static List<Orders_> orders = Core.Context.Orders_.ToList();
        public OrdersPage()
        {
            InitializeComponent();
            OrdersLB.ItemsSource = orders;
            if (MainWindow.user.ID != 1)
            {
                AddOrderBtn.Visibility = Visibility.Collapsed;
            }
            else if (MainWindow.user.RoleID == 1)
            {
                AddOrderBtn.Visibility = Visibility.Visible;
            }
        }

        private void OrdersLB_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (MainWindow.user.RoleID == 1)
            {
                OpenOrderEditWindow(OrdersLB.SelectedItem as Orders_);
            }
        }

        private void AddOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenOrderEditWindow();
        }

        /// <summary>
        /// Получение актуальных данных из БД
        /// </summary>
        public void UpdateItems()
        {
            orders = Core.Context.Orders_.ToList();
            OrdersLB.ItemsSource = orders;
        }

        /// <summary>
        /// Открывает окно редактирования заказа
        /// </summary>
        /// <param name="order">Заказ для редактирования (null для создания нового)</param>
        public void OpenOrderEditWindow(Orders_ order = null)
        {
            var window = new OrderEditWindow(order);

            if (window.ShowDialog() == true)
            {
                UpdateItems();
            }
            UpdateItems();
        }
    }
}
