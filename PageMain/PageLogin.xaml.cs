using Agency2.ApplicationData;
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

namespace Agency2.PageMain
{
    /// <summary>
    /// Логика взаимодействия для PageLogin.xaml
    /// </summary>
    public partial class PageLogin : Page
    {
        public PageLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var userObj = AppConnect.model0db.User.FirstOrDefault(x =>
                    x.Login == txbLogin.Text && x.Password == psbPassword.Password);

                if (userObj == null)
                {
                    MessageBox.Show("Такого пользователя нет!", "Ошибка при авторизации!",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {

                    switch (userObj.idRole)
                    {
                        case 1: // Администратор
                            MessageBox.Show($"Здравствуйте, Администратор {userObj.Name}!",
                                "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);

                            // Переход на страницу администратора
                            NavigationService?.Navigate(new Uri("/PageAdmin/PageMenuAdmin.xaml", UriKind.Relative));
                            break;

                        case 2: // Ученик
                            MessageBox.Show($"Здравствуйте, Ученик {userObj.Name}!",
                                "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);

                            // Переход на страницу ученика
                            NavigationService?.Navigate(new Uri("/PageStudent/PageAccountStudent.xaml", UriKind.Relative));
                            break;

                        default:
                            MessageBox.Show("Данные не обнаружены!", "Уведомление",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            break;
                    }
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show("Ошибка " + Ex.Message.ToString() + " Критическая работа приложения!",
                    "Уведомление", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.frameMain.Navigate(new PageCreateAcc());
        }
    }
}