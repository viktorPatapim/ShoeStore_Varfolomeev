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

namespace рпит_4_курс
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void LogIN(object sender, RoutedEventArgs e)
        {
            try
            {
                var userObj = vrf4курсEntities3.GetContext().Employees.FirstOrDefault(x => x.Login == LoginTB.Text && x.Password == PassTB.Password);
                if (userObj == null)
                {
                    MessageBox.Show("Такого пользователя нет!", "Ошибка при авторизации!",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                }

                AccHelp.Id = userObj.ID_user;
                MainMenuWindow products = new MainMenuWindow();
                Admin adm = new Admin();
                Manager man = new Manager();

                switch (userObj.ID_role)
                {
                    case 1:
                        this.Close();
                        MessageBox.Show("Здравствуйте, Администратор - " + userObj.FIO + "!",
                        "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                        adm.ShowDialog();
                        break;
                    case 2:
                        this.Close();
                        MessageBox.Show("Здравствуйте, Менеджер - " + userObj.FIO + "!",
                        "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                        man.ShowDialog();
                        break;
                    case 3:
                        this.Close();
                        MessageBox.Show("Здравствуйте, Авторизированный клиент - " + userObj.FIO + "!",
                        "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                        products.ShowDialog();
                        break;
                }

            }
            catch (Exception)
            {
                MessageBox.Show("Ошибка");
            }
        }

        private void Guest_LogIN(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Здравствуйте, Гость!");
            MainMenuWindow products = new MainMenuWindow();
            this.Close();
            products.ShowDialog();
        }
    }
}
