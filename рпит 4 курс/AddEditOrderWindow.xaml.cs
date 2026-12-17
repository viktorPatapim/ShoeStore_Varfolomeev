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
    public partial class AddEditOrderWindow : Window
    {
        private Orders _currentOrder = new Orders();
        private bool _isNew = false;

        public AddEditOrderWindow(Orders order)
        {
            InitializeComponent();

            PvzCB.ItemsSource = vrf4курсEntities3.GetContext().PvZ.ToList();
            ProductCB.ItemsSource = vrf4курсEntities3.GetContext().Product.ToList();

            StatusCB.ItemsSource = new List<string>
            {
                "Новый", "В обработке", "Отправлен", "Доставлен", "Отменён"
            };

            if (order != null && order.ID_order != 0)
            {
                _currentOrder = order;
                _isNew = false;
                Title = "Редактирование заказа";

                if (order.OrderStruct != null && order.OrderStruct.Any())
                {
                    var first = order.OrderStruct.First();
                    ProductCB.SelectedValue = first.ID_product;
                }
            }
            else
            {
                _isNew = true;
                _currentOrder = new Orders
                {
                    OrderDate = DateTime.Now,
                    ArriveDate = DateTime.Now.AddDays(3),
                    ID_user = AccHelp.Id,
                    Status = "Новый",
                    ReceiveCode = new Random().Next(1000, 9999)
                };
                Title = "Добавление заказа";
            }

            DataContext = _currentOrder;
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_currentOrder.Status))
            {
                MessageBox.Show("Выберите статус заказа!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_currentOrder.ID_pvz == 0)
            {
                MessageBox.Show("Выберите адрес пункта выдачи!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (OrderDateDP.SelectedDate == null || ArriveDateDP.SelectedDate == null)
            {
                MessageBox.Show("Укажите даты заказа и выдачи!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedProduct = ProductCB.SelectedItem as Product;
            if (selectedProduct == null)
            {
                MessageBox.Show("Выберите товар (артикул)!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _currentOrder.Articul = selectedProduct.Articul;
            _currentOrder.OrderDate = OrderDateDP.SelectedDate.Value;
            _currentOrder.ArriveDate = ArriveDateDP.SelectedDate.Value;

            try
            {
                var context = vrf4курсEntities3.GetContext();

                if (_isNew)
                {
                    _currentOrder.ID_order = context.Orders.Any()
                        ? context.Orders.Max(o => o.ID_order) + 1
                        : 1;

                    context.Orders.Add(_currentOrder);
                }

                context.SaveChanges();

                var existing = context.OrderStruct
                    .FirstOrDefault(o => o.ID_order == _currentOrder.ID_order);

                if (existing != null)
                {
                    existing.ID_product = selectedProduct.ID_product;
                }
                else
                {
                    context.OrderStruct.Add(new OrderStruct
                    {
                        ID_struct = context.OrderStruct.Any()
                            ? context.OrderStruct.Max(o => o.ID_struct) + 1
                            : 1,
                        ID_order = _currentOrder.ID_order,
                        ID_product = selectedProduct.ID_product,
                        Quantity = 1
                    });
                }

                context.SaveChanges();

                MessageBox.Show("Заказ успешно сохранён!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}\n{ex.InnerException?.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
