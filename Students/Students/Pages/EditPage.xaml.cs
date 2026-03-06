using Students.Conn;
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
    /// Логика взаимодействия для EditPage.xaml
    /// </summary>
    public partial class EditPage : Page       
    {
        Conn.students stud;
        public EditPage(Conn.students _stud)
        {
            InitializeComponent();
           stud = _stud;
            this .DataContext = stud;
            CmbxGroup.ItemsSource = DB.school.Group.ToList();

        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            var x = DB.school.students.Where(a => a.ID_Stud== stud.ID_Stud).FirstOrDefault();
            x.Surname = TxtSurname.Text;
            x.Name = TxtName.Text;
            x.Patronomic = TxtPatronumic.Text;
            x.ID_Group = ((Group)CmbxGroup.SelectedItem).ID_Group;

            DB.school.SaveChanges();
            MessageBox.Show("Изменения сохранены", "Изменение данных", MessageBoxButton.OK, MessageBoxImage.Information);
           

        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void CmbxGroup_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var g = CmbxGroup.SelectedItem as Group;
            if (g != null)
            {
                TxtNumber.Text = g.Number;
                TxtSpec.Text = DB.school.Speciality.Where(z => z.ID_Speciaity == g.ID_Speciaity).FirstOrDefault().Name_Speciality;
            }
        }

    }

}
