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
using System.IO;
using System.Data.Entity;

namespace рпит_4_курс
{
    public partial class OrdersWindow : Window
    {
        private bool _isAdmin;

        public OrdersWindow(bool isAdmin)
        {
            InitializeComponent();
            _isAdmin = isAdmin;

            if (!_isAdmin)
            {
                AddOrderBtn.Visibility = Visibility.Collapsed;
                DeleteOrderBtn.Visibility = Visibility.Collapsed;
            }

            LoadOrders();
        }

        private void LoadOrders()
        {
            OrdersListView.ItemsSource = vrf4курсEntities3.GetContext().Orders
                .Include("OrderStruct.Product")
                .Include("PvZ")
                .ToList();
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void AddOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            AddEditOrderWindow w = new AddEditOrderWindow(null);
            if (w.ShowDialog() == true)
                LoadOrders();
        }

        private void OrdersListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!_isAdmin) return;

            var selected = OrdersListView.SelectedItem as Orders;
            if (selected == null) return;

            AddEditOrderWindow w = new AddEditOrderWindow(selected);
            if (w.ShowDialog() == true)
                LoadOrders();
        }

        private void DeleteOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!_isAdmin) return;

            var selected = OrdersListView.SelectedItem as Orders;
            if (selected == null)
            {
                MessageBox.Show("Выберите заказ для удаления!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show("Вы точно хотите удалить заказ?", "Внимание",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            try
            {
                var context = vrf4курсEntities3.GetContext();

                var items = context.OrderStruct
                    .Where(o => o.ID_order == selected.ID_order)
                    .ToList();

                foreach (var item in items)
                {
                    context.OrderStruct.Remove(item);
                }

                context.Orders.Remove(selected);
                context.SaveChanges();

                MessageBox.Show("Заказ успешно удалён!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
