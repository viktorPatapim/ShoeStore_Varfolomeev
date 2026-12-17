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
    public partial class Manager : Window
    {
        private string _searchText = "";
        private int _selectedSupplierId = 0;
        private bool _sortAsc = false;
        private bool _sortActive = false;
        private void Filtr()
        {
            // 1. Берём все товары из БД
            var searchList = vrf4курсEntities3.GetContext().Product.ToList();

            // 2. Фильтр по поставщику
            if (_selectedSupplierId > 0)
            {
                searchList = searchList
                    .Where(x => x.ID_sup == _selectedSupplierId)
                    .ToList();
            }

            // 3. Поиск по всем текстовым полям (категория, тип, описание, производитель, поставщик, единица измерения)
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

            // 4. Сортировка по количеству на складе
            if (_sortActive)
            {
                searchList = _sortAsc
                    ? searchList.OrderBy(x => x.StorageQuan).ToList()
                    : searchList.OrderByDescending(x => x.StorageQuan).ToList();
            }

            // 5. Присваиваем результат ListView
            ProductsListView.ItemsSource = searchList;
        }
        public Manager()
        {
            InitializeComponent();
            ProductsListView.ItemsSource = vrf4курсEntities3.GetContext().Product.ToList();
            var userObj = vrf4курсEntities3.GetContext().Employees.FirstOrDefault(x => x.ID_user == AccHelp.Id);
            if (userObj != null)
            {
                ClientName.Text = $"Менеджер: {userObj.FIO}";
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

        private void OrdersBtn_Click(object sender, RoutedEventArgs e)
        {
            OrdersWindow w = new OrdersWindow(false);
            w.ShowDialog();
        }
    }
}
