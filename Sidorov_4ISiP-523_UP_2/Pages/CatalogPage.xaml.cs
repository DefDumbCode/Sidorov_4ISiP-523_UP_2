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
    /// Логика взаимодействия для CatalogPage.xaml
    /// </summary>
    public partial class CatalogPage : Page
    {
        private static List<Products_> products = Core.Context.Products_.ToList();
        private static List<string> saleFilters = new List<string>() { "Все диапазоны", "0-11,99%", "12-18,99%", "19% и более" };
        private static List<string> sortOptions = new List<string>() { "Количеству на складе (убыв.)", "Количеству на складе (возр.)", "Цене (убыв.)", "Цене (возр.)", "Скидке (убыв.)", "Скидке (возр.)" };
        private bool productEditing = false;
        public CatalogPage()
        {
            InitializeComponent();
            if(MainWindow.user == null)
            {
                SearchPanel.Visibility = Visibility.Collapsed;
            }
            else if(MainWindow.user.RoleID == 3)
            {
                SearchPanel.Visibility = Visibility.Collapsed;
            }
            else if(MainWindow.user.RoleID == 2)
            {
                CreateProductBtn.Visibility = Visibility.Collapsed;
            }
            ProductsLB.ItemsSource = products;
            SaleFilterCB.ItemsSource = saleFilters;
            SaleFilterCB.SelectedIndex = 0;
            SortCb.ItemsSource = sortOptions;
            SortCb.SelectedIndex = 0;
        }

        private void SortCb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Search();
        }

        private void SearchTB_TextChanged(object sender, TextChangedEventArgs e)
        {
            Search();
        }

        private void SaleFilterCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Search();
        }

        /// <summary>
        /// Применяет настройки поиска/фильтрации/сортировки к списку товаров
        /// </summary>
        public void Search()
        {
            var filteredProducts = products;
            if (SaleFilterCB != null)
            {
                switch (SaleFilterCB.SelectedItem)
                {
                    case "0-11,99%":
                        filteredProducts = filteredProducts.Where(p => p.Sale < 12).ToList();
                        break;
                    case "12-18,99%":
                        filteredProducts = filteredProducts.Where(p => p.Sale < 19).ToList();
                        break;
                    case "19% и более":
                        filteredProducts = filteredProducts.Where(p => p.Sale >= 19).ToList();
                        break;
                    default:
                        break;
                }
            }

            if (!string.IsNullOrWhiteSpace(SearchTB.Text))
            {
                string search = SearchTB.Text.ToLower();
                filteredProducts = filteredProducts.Where(p => p.Article.ToLower().Contains(search) ||
                    p.Name.ToLower().Contains(search) ||
                    p.Measurment.ToLower().Contains(search) ||
                    p.Sellers_.Name.ToLower().Contains(search) ||
                    p.Manufacturers_.Name.ToLower().Contains(search) ||
                    p.ProductCategories_.Category.ToLower().Contains(search) ||
                    p.Description.ToLower().Contains(search) ||
                    p.PicturePath.ToLower().Contains(search)
                    ).ToList();
            }

            if (SortCb != null)
            {
                switch (SortCb.SelectedItem)
                {
                    case "Количеству на складе (убыв.)":
                        filteredProducts = filteredProducts.OrderByDescending(p => p.StockAmount).ToList();
                        break;
                    case "Количеству на складе (возр.)":
                        filteredProducts = filteredProducts.OrderBy(p => p.StockAmount).ToList();
                        break;
                    case "Цене (убыв.)":
                        filteredProducts = filteredProducts.OrderByDescending(p => p.Price).ToList();
                        break;
                    case "Цене (возр.)":
                        filteredProducts = filteredProducts.OrderBy(p => p.Price).ToList();
                        break;
                    case "Скидке (убыв.)":
                        filteredProducts = filteredProducts.OrderByDescending(p => p.Sale).ToList();
                        break;
                    case "Скидке (возр.)":
                        filteredProducts = filteredProducts.OrderBy(p => p.Sale).ToList();
                        break;
                }
            }

            ProductsLB.ItemsSource = filteredProducts;
        }

        /// <summary>
        /// Получение актуальных данных из БД
        /// </summary>
        public void UpdateItems()
        {
            products = Core.Context.Products_.ToList();
            Search();
        }

        private void ProductsLB_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if(MainWindow.user?.RoleID == 1)
            {
                CreateProductWindow(ProductsLB.SelectedItem as Products_);
            }
        }

        private void CreateProductBtn_Click(object sender, RoutedEventArgs e)
        {
            CreateProductWindow();
        }

        /// <summary>
        /// Открывает окно редактирования товара
        /// </summary>
        /// <param name="product">Товар для редактирования (null для создания нового)</param>
        public void CreateProductWindow(Products_ product = null)
        {
            if (productEditing)
            {
                return;
            }

            productEditing = true;
            var window = new ProductEditWindow(product);

            if (window.ShowDialog() == true)
            {
                UpdateItems();
            }
            UpdateItems();
            productEditing = false;
        }
    }
}
