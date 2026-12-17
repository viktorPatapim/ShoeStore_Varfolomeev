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
using System.Windows.Shapes;

namespace рпит_4_курс
{
    public partial class MainMenuWindow : Window
    {
        public MainMenuWindow()
        {
            InitializeComponent();
            ProductsListView.ItemsSource = vrf4курсEntities3.GetContext().Product.ToList();
            var userObj = vrf4курсEntities3.GetContext().Employees.FirstOrDefault(x => x.ID_user == AccHelp.Id);
            if (userObj != null)
            {
                ClientName.Text = $"Авторизованный клиент: {userObj.FIO}";
            }
            else
            {
                ClientName.Text = $"Гость";
            }

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void GoBack(object sender, RoutedEventArgs e)
        {
            MainWindow back = new MainWindow();
            back.Show();
            this.Close();
        }
    }
}
