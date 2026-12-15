using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using static System.Net.Mime.MediaTypeNames;

namespace Sidorov_4ISiP_523_UP_2.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductEditWindow.xaml
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        private readonly Products_ _product;
        private readonly bool _isNewProduct;
        private readonly int _prodId;
        private readonly List<Manufacturers_> manufacturers = Core.Context.Manufacturers_.ToList();
        private readonly List<Suppliers_> sellers = Core.Context.Suppliers_.ToList();
        private readonly List<ProductsCategories_> productCategories = Core.Context.ProductsCategories_.ToList();
        private bool saved = false;

        /// <summary>
        /// Конструктор страницы редактирования товара. Заполняет поля данными
        /// </summary>
        /// <param name="product">Товар для редактирования</param>
        public ProductEditWindow(Products_ product)
        {
            InitializeComponent();
            _isNewProduct = product == null;

            ManufacturersCB.ItemsSource = manufacturers;
            SellersCB.ItemsSource = sellers;
            CategoriesCB.ItemsSource = productCategories;

            if (_isNewProduct)
            {
                _product = new Products_();
                _prodId = Core.Context.Products_.ToList().Last().ID + 1;
                DeleteBtn.Visibility = Visibility.Collapsed;
                saved = false;
            }
            else
            {
                _product = product;
                _prodId = product.ID;
                DataContext = product;
                ProdNameTB.Text = _product.Name;
                DescTB.Text = _product.Description;
                CategoriesCB.SelectedItem = _product.ProductsCategories_;
                ManufacturersCB.SelectedItem = _product.Manufacturers_;
                SellersCB.SelectedItem = _product.Suppliers_;
                PriceTB.Text = _product.Price.ToString();
                DiscountTB.Text = _product.Discount.ToString();
                MeasureTB.Text = _product.Measurment;
                AmountTB.Text = _product.StockAmount.ToString();
                ImageTB.Text = _product.Image == null ? "" : _product.Image.ToString();
                saved = true;
                DeleteBtn.Visibility = Visibility.Visible;
            }
        }

        private void ProdNameTB_TextChanged(object sender, TextChangedEventArgs e)
        {
            DataChanged();
        }

        private void CategoriesCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DataChanged();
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

            if (string.IsNullOrWhiteSpace(ProdNameTB.Text) ||
                string.IsNullOrWhiteSpace(DescTB.Text) ||
                string.IsNullOrWhiteSpace(PriceTB.Text) ||
                string.IsNullOrWhiteSpace(DiscountTB.Text) ||
                string.IsNullOrWhiteSpace(MeasureTB.Text) ||
                string.IsNullOrWhiteSpace(AmountTB.Text) ||
                ManufacturersCB.SelectedItem == null ||
                SellersCB.SelectedItem == null || 
                CategoriesCB.SelectedItem == null)
            {
                MessageBox.Show("Обнаружены пустые поля!");
                return;
            }

            double price, Discount;
            int amount;
            if (!int.TryParse(AmountTB.Text, out amount))
            {
                MessageBox.Show("Введено неправильное количество товара!");
                return;
            }

            if (!double.TryParse(PriceTB.Text, out price))
            {
                MessageBox.Show("Введена неправильная цена!");
                return;
            }

            if (!double.TryParse(DiscountTB.Text, out Discount))
            {
                MessageBox.Show("Введена неправильная скидка!");
                return;
            }

            if(price <= 0)
            {
                MessageBox.Show("Цена не может быть отрицательной или нулевой!");
                return;
            }

            if (amount < 0)
            {
                MessageBox.Show("Количество не может быть отрицательным");
                return;
            }

            if (Discount < 0 || Discount >= 100)
            {
                MessageBox.Show("Скидка не может быть отрицательной или больше 100%!");
                return;
            }

            _product.Article = "ABCDEF";
            _product.Name = ProdNameTB.Text;
            _product.Description = DescTB.Text;
            _product.ID = _prodId;
            _product.Measurment = MeasureTB.Text;
            _product.Price = price;
            _product.SupplierID = (SellersCB.SelectedItem as Suppliers_).ID;
            _product.ManufacturerID = (ManufacturersCB.SelectedItem as Manufacturers_).ID;
            _product.ProductCategoryID = (CategoriesCB.SelectedItem as ProductsCategories_).ID;
            _product.Discount = Discount;
            _product.StockAmount = amount;
            _product.Image = ImageTB.Text == "" ? null : ImageTB.Text;

            if (_isNewProduct)
            {
                Core.Context.Products_.Add(_product);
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
        /// Смена изображения товара
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ChangePhoto_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
            if (openFileDialog.ShowDialog() == true)
            {

                string imagesFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images\\Toys");

                if (!Directory.Exists(imagesFolderPath))
                {
                    Directory.CreateDirectory(imagesFolderPath);
                }

                string savePath = Path.Combine(imagesFolderPath, openFileDialog.SafeFileName);

                File.Copy(openFileDialog.FileName, savePath, true);
                ImageTB.Text = openFileDialog.SafeFileName;
            }
        }

        /// <summary>
        /// Удаление товара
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

            if(_product.OrderProducts_.ToList().Count > 0)
            {
                MessageBox.Show("Товар присутствует в заказах!", "Ошибка удаления");
                return;
            }

            Core.Context.Products_.Remove(_product);
            Core.Context.SaveChanges();
            MessageBox.Show("Товар удален");
            saved = true;
            Close();
        }
    }
}
