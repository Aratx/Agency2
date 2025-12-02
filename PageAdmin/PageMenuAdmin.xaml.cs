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

namespace Agency2.PageAdmin
{
    /// <summary>
    /// Логика взаимодействия для PageMenuAdmin.xaml
    /// </summary>
    public partial class PageMenuAdmin : Page
    {
        public PageMenuAdmin()
        {
            InitializeComponent();
        }

        private void btnAddStudent_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Добавление студента");
        }

        private void btnAddGrade_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Добавление оценки");
        }

        private void btnStudentList_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Список студентов");
        }

        private void btnEditGrade_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Редактирование оценки");
        }

        private void btnDeleteStudent_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Удаление студента");
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            // Возврат на страницу авторизации
            AppFrame.frameMain.Navigate(new Uri("/PageMain/PageLogin.xaml", UriKind.Relative));
        }
    }
}
