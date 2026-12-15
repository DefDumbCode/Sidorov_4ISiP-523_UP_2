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
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        private static List<Users_> users = Core.Context.Users_.ToList();
        public AuthPage()
        {
            InitializeComponent();
            Application.Current.MainWindow.Title = "Авторизация";
        }

       
        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!IsFieldsFilled())
            {
                return;
            }

            Users_ loginTry = users.FirstOrDefault(u => u.Login == LoginTB.Text && u.Password == PasswordTB.Password);
            if (loginTry == null)
            {
                MessageBox.Show("Неправильный логин или пароль");
                return;
            }
            MessageBox.Show("Успешная регистрация!");
            MainWindow.user = loginTry;
            NavigationService.Navigate(new FunctionFrame());

        }

        /// <summary>
        /// Проверяет заполненность полей
        /// </summary>
        /// <returns>Поля заполнены/не заполнены</returns>
        private bool IsFieldsFilled()
        {
            if (string.IsNullOrWhiteSpace(LoginTB.Text) || string.IsNullOrWhiteSpace(PasswordTB.Password))
            {
                MessageBox.Show("Поля не должны быть пустыми");
                return false;
            }
            else
            {
                return true;
            }
        }

        private void ContinueBtn_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.user = null;
            NavigationService.Navigate(new FunctionFrame());
        }
    }
}
