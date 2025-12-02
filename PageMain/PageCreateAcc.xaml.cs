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
using Agency2.ApplicationData;

namespace Agency2.PageMain
{
    /// <summary>
    /// Логика взаимодействия для PageCreateAcc.xaml
    /// </summary>
    public partial class PageCreateAcc : Page
    {
        public PageCreateAcc()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            // 1. Проверка наличия пользователя с таким логином
            if (AppConnect.model0db.User.Count(x => x.Login == txtNewLogin.Text) > 0)
            {
                MessageBox.Show("Пользователь с таким логином уже существует!",
                    "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                // 2. Создание нового объекта пользователя
                User userObj = new User()
                {
                    Login = txtNewLogin.Text,      
                    Name = txtName.Text,          
                    Password = txtNewPassword.Text, 
                    idRole = 2                     
                };

                // 3. Добавление в базу данных
                AppConnect.model0db.User.Add(userObj);
                AppConnect.model0db.SaveChanges();

                MessageBox.Show("Данные успешно добавлены! Аккаунт создан.",
                    "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);

                // 4. Возврат на страницу авторизации
                AppFrame.frameMain.Navigate(new Uri("/PageMain/PageLogin.xaml", UriKind.Relative));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении данных: {ex.Message}",
                    "Уведомление", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            AppFrame.frameMain.GoBack();
        }

        private void txtNewLogin_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (txtNewPassword.Text != txtConfirmPassword.Password)
            {
                btnCreate.IsEnabled = false;
                txtConfirmPassword.Background = Brushes.LightCoral;
                txtConfirmPassword.BorderBrush = Brushes.Red;
            }
            else
            {
                btnCreate.IsEnabled = true;
                txtConfirmPassword.Background = Brushes.LightGreen;
                txtConfirmPassword.BorderBrush = Brushes.Green;
            }
        }

        private void txtNewPassword_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
