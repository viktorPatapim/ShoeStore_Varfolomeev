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
    public partial class Admin : Window
    {
        private string _searchText = "";
        private int _selectedSupplierId = 0;
        private bool _sortAsc = false;
        private bool _sortActive = false;
        private bool _isLoaded = false;
        private void Filtr()
        {
            var searchList = vrf4курсEntities3.GetContext().Product.ToList();

            if (_selectedSupplierId > 0)
            {
                searchList = searchList
                    .Where(x => x.ID_sup == _selectedSupplierId)
                    .ToList();
            }

            if (TBSearch.Text != "")
            {
                string lower = _searchText.ToLower();

                searchList = searchList.Where(x =>
                    (x.Categories != null && x.Categories.Category != null && x.Categories.Category.ToLower().Contains(lower)) ||
                    (x.ShoeType != null && x.ShoeType.Type != null && x.ShoeType.Type.ToLower().Contains(lower)) ||
                    (x.Description != null && x.Description.ToLower().Contains(lower)) ||
                    (x.Manufacturers != null && x.Manufacturers.Manufacturer != null && x.Manufacturers.Manufacturer.ToLower().Contains(lower)) ||
                    (x.Suppliers != null && x.Suppliers.Supplier != null && x.Suppliers.Supplier.ToLower().Contains(lower)) ||
                    (x.Unit != null && x.Unit.ToLower().Contains(lower))
                ).ToList();
            }

            if (_sortActive)
            {
                searchList = _sortAsc
                    ? searchList.OrderBy(x => x.StorageQuan).ToList()
                    : searchList.OrderByDescending(x => x.StorageQuan).ToList();
            }

            ProductsListView.ItemsSource = searchList;
        }
        public Admin()
        {
            InitializeComponent();
            ProductsListView.ItemsSource = vrf4курсEntities3.GetContext().Product.ToList();
            var userObj = vrf4курсEntities3.GetContext().Employees.FirstOrDefault(x => x.ID_user == AccHelp.Id);
            if (userObj != null)
            {
                ClientName.Text = $"Администратор: {userObj.FIO}";
            }

            var suppliers = vrf4курсEntities3.GetContext().Suppliers.ToList();
            var allSuppliers = new Suppliers
            {
                ID_sup = 0,
                Supplier = "Все поставщики"
            };
            suppliers.Insert(0, allSuppliers);
            CBsup.SelectedValuePath = "ID_sup";
            CBsup.DisplayMemberPath = "Supplier";
            CBsup.ItemsSource = suppliers;
        }

        private void GoBack(object sender, RoutedEventArgs e)
        {
            MainWindow back = new MainWindow();
            back.Show();
            this.Close();
        }

        private void TBSearch_TextChanged_1(object sender, TextChangedEventArgs e)
        {
            _searchText = TBSearch.Text;
            Filtr();
        }

        private void CBsup_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CBsup.SelectedValue != null)
            {
                _selectedSupplierId = Convert.ToInt32(CBsup.SelectedValue);
                Filtr();
            }
        }

        private void BtnSortAsc_Click(object sender, RoutedEventArgs e)
        {
            _sortActive = true;
            _sortAsc = true;
            Filtr();
        }

        private void BtnSortDesc_Click(object sender, RoutedEventArgs e)
        {
            _sortActive = true;
            _sortAsc = false;
            Filtr();
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            _searchText = "";
            _selectedSupplierId = 0;
            _sortActive = false;
            _sortAsc = false;

            TBSearch.Text = "";
            CBsup.SelectedIndex = 0;

            Filtr();
        }
        private void ProductsListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Product selected = ProductsListView.SelectedItem as Product;
            if (selected == null) return;
            AddEditTovarWindow w = new AddEditTovarWindow(selected);
            w.ShowDialog();
        }

        private void AddTovar_Click(object sender, RoutedEventArgs e)
        {
            AddEditTovarWindow w = new AddEditTovarWindow(null);
            w.ShowDialog();
            Filtr();
        }

        private void DeleteTovar_Click(object sender, RoutedEventArgs e)
        {
            var selectedProduct = ProductsListView.SelectedItem as Product;

            if (selectedProduct == null)
            {
                MessageBox.Show("Выберите товар для удаления!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var context = vrf4курсEntities3.GetContext();

            try
            {
                bool isInOrder = context.OrderStruct
                    .Any(o => o.ID_product == selectedProduct.ID_product);

                if (isInOrder)
                {
                    MessageBox.Show("Нельзя удалить товар, который присутствует в заказе!",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
            catch
            {

            }

            if (MessageBox.Show("Вы точно хотите удалить выбранный товар?",
                "Внимание", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            try
            {
                // Удаляем картинку из папки
                if (!string.IsNullOrEmpty(selectedProduct.Photo))
                {
                    string photoPath = System.IO.Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory, "Images", selectedProduct.Photo);
                    if (System.IO.File.Exists(photoPath))
                    {
                        try { System.IO.File.Delete(photoPath); }
                        catch { /* файл занят — пропускаем */ }
                    }
                }

                // Удаляем из БД
                context.Product.Remove(selectedProduct);
                context.SaveChanges();

                MessageBox.Show("Товар успешно удален!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                Filtr(); // было UpdateProductsList()
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OrdersBtn_Click(object sender, RoutedEventArgs e)
        {
            OrdersWindow w = new OrdersWindow(true);
            w.ShowDialog();
        }
    }
}
