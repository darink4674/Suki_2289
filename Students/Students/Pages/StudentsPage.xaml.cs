using Students;
using Students.Conn;
using Students.Pages;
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



namespace Students.Pages
{
    /// <summary>
    /// Логика взаимодействия для StudentsPage.xaml
    /// </summary>
    public partial class StudentsPage : Page
    {
        public StudentsPage()
        {
            InitializeComponent();
            LvStud.ItemsSource = DB.school.students.ToList();
            Refresh();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Удалить?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
            {
                return;
            }
            else
            {
                var x = (sender as Button).DataContext as students;
                if(x !=null)
                {
                    DB.school.students.Remove(x);
                    DB.school.SaveChanges();
                Refresh();
                    MessageBox.Show($"Студент {x.Surname} {x.Name} {x.Patronomic} отчислен", "Отчисление", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var c = (sender as Button).DataContext as students;
            NavigationService.Navigate(new EditPage(c));
        }
        private void Refresh()
        {
            LvStud.ItemsSource = null;
            LvStud.ItemsSource = DB.school.students.ToList();
        }
    }
}
