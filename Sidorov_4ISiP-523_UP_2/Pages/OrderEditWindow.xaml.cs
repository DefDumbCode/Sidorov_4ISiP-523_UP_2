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
using System.Windows.Shapes;

namespace Sidorov_4ISiP_523_UP_2.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrderEditWindow.xaml
    /// </summary>
    public partial class OrderEditWindow : Window
    {
        private readonly Orders_ _order;
        private readonly bool _isNewOrder;
        private readonly int _orderId;
        private readonly List<PickupPoints_> pvzs = Core.Context.PickupPoints_.ToList();
        private readonly List<OrderStatuses_> orderStatuses = Core.Context.OrderStatuses_.ToList();
        private bool saved = false;

        /// <summary>
        /// Конструктор страницы редактирования заказа. Заполняет поля данными при наличии
        /// </summary>
        /// <param name="order">Заказ для редактирования</param>
        public OrderEditWindow(Orders_ order)
        {
            InitializeComponent();
            _isNewOrder = order == null;
            PVZsCB.ItemsSource = pvzs;
            OrderStatusesCB.ItemsSource = orderStatuses;


            if (_isNewOrder)
            {
                _order = new Orders_();
                _orderId = Core.Context.Orders_.ToList().Last().ID + 1;
                DeliverDatePicker.IsEnabled = false;
                saved = false;
                DeleteBtn.Visibility = Visibility.Collapsed;
            }
            else
            {
                _order = order;
                CodeTB.Text = _order.Code.ToString();
                PVZsCB.SelectedItem = _order.PickupPoints_;
                OrderStatusesCB.SelectedItem = _order.OrderStatuses_;
                OrderDatePicker.SelectedDate = _order.OrderDate;
                ArticleTB.Text = _order.Article;
                DeliverDatePicker.SelectedDate = _order.DeliverDate;
                saved = true;
            }
        }

        private void OrderDatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            DataChanged();
            DeliverDatePicker.DisplayDateStart = OrderDatePicker.SelectedDate;
            DeliverDatePicker.IsEnabled = true;
        }

        private void CodeTB_TextChanged(object sender, TextChangedEventArgs e)
        {
            DataChanged();
        }

        private void OrderStatusesCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DataChanged();
        }

        private void DeliverDatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            DataChanged();
            OrderDatePicker.DisplayDateEnd = DeliverDatePicker.SelectedDate;
        }

        /// <summary>
        /// Событие изменения данных
        /// </summary>
        private void DataChanged()
        {
            saved = false;
        }

        /// <summary>
        /// Проверка и сохранение изменений
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CodeTB.Text) ||
                string.IsNullOrWhiteSpace(ArticleTB.Text) ||
                OrderDatePicker.SelectedDate == null ||
                DeliverDatePicker.SelectedDate == null ||
                PVZsCB.SelectedItem == null ||
                OrderStatusesCB.SelectedItem == null)
            {
                MessageBox.Show("Обнаружены пустые поля!");
                return;
            }

            int code;
            if(!int.TryParse(CodeTB.Text, out code))
            {
                MessageBox.Show("Код получения должен быть числом!");
                return;
            }

            if (_isNewOrder)
            {
                _order.ID = _orderId;

            }
            _order.Article = ArticleTB.Text;
            _order.OrderDate = OrderDatePicker.SelectedDate ?? DateTime.Now;
            _order.DeliverDate = DeliverDatePicker.SelectedDate ?? DateTime.Now.AddDays(14);
            _order.PickupPointID = (PVZsCB.SelectedItem as PickupPoints_).ID;
            _order.Code = code;
            _order.Status = (OrderStatusesCB.SelectedItem as OrderStatuses_).ID;

            if (_isNewOrder)
            {
                _order.UserID = MainWindow.user.ID;
                Core.Context.Orders_.Add( _order );
            }
            Core.Context.SaveChanges();
            MessageBox.Show("Изменения сохранены");
            saved = true;
            Close();
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!saved)
            {
                var response = MessageBox.Show("Несохраненные изменения будут отменены!", "Выйти из режима редактирования?", MessageBoxButton.OKCancel);
                if (response == MessageBoxResult.Cancel)
                {
                    e.Cancel = true;
                }
            }
        }

        /// <summary>
        /// Удаление заказа
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            var response = MessageBox.Show("Вы точно хотите удалить товар?", "Удаление товара", MessageBoxButton.OKCancel);
            if (response == MessageBoxResult.Cancel)
            {
                return;
            }

            var delList = _order.OrderProducts_.ToList();
            foreach(OrderProducts_ orderProds in delList)
            {
                Core.Context.OrderProducts_.Remove(orderProds);
            }

            Core.Context.Orders_.Remove(_order);
            Core.Context.SaveChanges();
            MessageBox.Show("Заказ удален");
            saved = true;
            Close();
        }
    }
}
