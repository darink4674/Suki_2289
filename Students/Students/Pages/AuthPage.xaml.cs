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
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void BtnAuth_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //проверка на пустые поля
                if (string.IsNullOrEmpty(TxtLogin.Text) || string.IsNullOrEmpty(PsPassword.Password))
                {
                    MessageBox.Show("Пожалуйста заполните логин и пароль!!!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    //получаем данные из БД
                    var a = DB.school.Login_password_stud.Where(d => d.Login == TxtLogin.Text && d.Password == PsPassword.Password).FirstOrDefault();
                    if (a != null)
                    {
                        //т.к. Логины и Студенты это две разные таблицы мы должны получить
                        //данные из другой таблицы
                        var z = a.students.FirstOrDefault();
                        if (a.Id_log_pass_stud == a.Id_log_pass_stud) //выполняем проверку данных
                        {
                            MessageBox.Show($"Добро пожаловать @ {z.Surname} {z.Name} {z.Patronomic}", "Авторизация прошла успешно", MessageBoxButton.OK, MessageBoxImage.Information);
                            //переход на другую страницу при успешной авторизации
                            NavigationService.Navigate(new StudentsPage());
                        }
                    }
                    else
                    {
                        MessageBox.Show($"Логин или пароль неверный!!!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ex.Message", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            App.Current.MainWindow.Close(); //ffff
        }
    }
}
