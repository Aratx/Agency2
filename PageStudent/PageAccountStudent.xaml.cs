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

namespace Agency2.PageStudent
{
    /// <summary>
    /// Логика взаимодействия для PageAccountStudent.xaml
    /// </summary>
    public partial class PageAccountStudent : Page
    {
        public PageAccountStudent()
        {
            InitializeComponent();
            LoadUserInfo();
        }

        private void LoadUserInfo()
        {
            // Здесь будет загрузка данных пользователя
            // Пока используем тестовые данные
            tbUserName.Text = "Иван Иванов";
            tbUserLogin.Text = "student123";
            tbLastLogin.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
        }

        private void btnMyGrades_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Просмотр оценок");
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            // Возврат на страницу авторизации
            AppFrame.frameMain.Navigate(new Uri("/PageMain/PageLogin.xaml", UriKind.Relative));
        }
    }
}
