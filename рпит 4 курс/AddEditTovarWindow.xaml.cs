using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;


namespace рпит_4_курс
{
    /// <summary>
    /// Логика взаимодействия для AddEditTovarWindow.xaml
    /// </summary>
    public partial class AddEditTovarWindow : Window
    {
        private Product _currentProduct = new Product();

        public AddEditTovarWindow(Product product)
        {
            InitializeComponent();

            TypeCB.ItemsSource = vrf4курсEntities3.GetContext().ShoeType.ToList();
            CategoryCB.ItemsSource = vrf4курсEntities3.GetContext().Categories.ToList();
            ManufacturerCB.ItemsSource = vrf4курсEntities3.GetContext().Manufacturers.ToList();
            SupplierCB.ItemsSource = vrf4курсEntities3.GetContext().Suppliers.ToList();

            if (product != null && product.ID_product != 0)
            {
                _currentProduct = product;

                if (!string.IsNullOrEmpty(_currentProduct.Photo))
                {
                    string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", _currentProduct.Photo);
                    if (File.Exists(fullPath))
                    {
                        ProductImage.Source = new BitmapImage(new Uri(fullPath));
                        FileNameTB.Text = _currentProduct.Photo;
                    }
                }
            }

            DataContext = _currentProduct;
        }

        private void SelectImageBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string targetDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                if (!Directory.Exists(targetDirectory))
                    Directory.CreateDirectory(targetDirectory);

                OpenFileDialog dialog = new OpenFileDialog();
                dialog.DefaultExt = ".png";
                dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                if (dialog.ShowDialog() == true)
                {
                    string sourceFilePath = dialog.FileName;
                    string newName = Guid.NewGuid().ToString() + Path.GetExtension(sourceFilePath);
                    string newPath = Path.Combine(targetDirectory, newName);

                    ProductImage.Source = null;
                    GC.Collect();
                    GC.WaitForPendingFinalizers();

                    if (!string.IsNullOrEmpty(_currentProduct.Photo))
                    {
                        string oldName = Path.GetFileName(_currentProduct.Photo);
                        if (oldName.ToLower() != "picture.png")
                        {
                            foreach (var dir in new[]
                            {
                                targetDirectory,
                                @"D:\DM\Images\"
                            })
                            {
                                try
                                {
                                    string oldPath = Path.Combine(dir, oldName);
                                    if (File.Exists(oldPath))
                                        File.Delete(oldPath);
                                }
                                catch { }
                            }
                        }
                    }

                    BitmapImage srcBmp = new BitmapImage(new Uri(sourceFilePath));
                    if (srcBmp.PixelWidth > 300 || srcBmp.PixelHeight > 200)
                    {
                        double scale = Math.Min(300.0 / srcBmp.PixelWidth, 200.0 / srcBmp.PixelHeight);
                        TransformedBitmap tb = new TransformedBitmap(srcBmp,
                            new System.Windows.Media.ScaleTransform(scale, scale));
                        PngBitmapEncoder encoder = new PngBitmapEncoder();
                        encoder.Frames.Add(BitmapFrame.Create(tb));
                        using (FileStream fs = new FileStream(newPath, FileMode.Create))
                        {
                            encoder.Save(fs);
                        }
                    }
                    else
                    {
                        File.Copy(sourceFilePath, newPath, overwrite: true);
                    }

                    _currentProduct.Photo = newPath;
                    FileNameTB.Text = newName;

                    BitmapImage bmp = new BitmapImage();
                    bmp.BeginInit();
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.UriSource = new Uri(newPath);
                    bmp.EndInit();
                    ProductImage.Source = bmp;

                    if (_currentProduct.ID_product != 0)
                    {
                        vrf4курсEntities3.GetContext().SaveChanges();
                    }

                    MessageBox.Show("Изображение товара успешно установлено!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка работы программы: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_currentProduct.Unit))
            {
                MessageBox.Show("Введите единицу измерения (например, 'шт.')!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(_currentProduct.Description))
            {
                MessageBox.Show("Введите описание товара!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (TypeCB.SelectedValue == null || CategoryCB.SelectedValue == null ||
                ManufacturerCB.SelectedValue == null || SupplierCB.SelectedValue == null)
            {
                MessageBox.Show("Заполните все выпадающие списки (Тип, Категория, Производитель, Поставщик)!",
                    "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _currentProduct.ID_type = (int)TypeCB.SelectedValue;
            _currentProduct.ID_category = (int)CategoryCB.SelectedValue;
            _currentProduct.ID_manuf = (int)ManufacturerCB.SelectedValue;
            _currentProduct.ID_sup = (int)SupplierCB.SelectedValue;

            _currentProduct.Articul = "-";

            try
            {
                if (_currentProduct.ID_product == 0)
                {
                    _currentProduct.ID_product = vrf4курсEntities3.GetContext().Product.Any()
                        ? vrf4курсEntities3.GetContext().Product.Max(p => p.ID_product) + 1
                        : 1;

                    vrf4курсEntities3.GetContext().Product.Add(_currentProduct);
                }

                vrf4курсEntities3.GetContext().SaveChanges();
                MessageBox.Show("Успешно сохранено!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                var errorMessages = ex.EntityValidationErrors
                    .SelectMany(x => x.ValidationErrors)
                    .Select(x => x.PropertyName + ": " + x.ErrorMessage);
                var fullErrorMessage = string.Join("\n", errorMessages);

                MessageBox.Show($"Ошибка в поле:\n{fullErrorMessage}", "Ошибка валидации БД",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
        }
        private void PriceTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            foreach (char c in e.Text)
            {
                if (!char.IsDigit(c) && c != ',' && c != '.')
                {
                    e.Handled = true;
                    return;
                }
            }
        }

        private void StorageTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            foreach (char c in e.Text)
            {
                if (!char.IsDigit(c))
                {
                    e.Handled = true;
                    return;
                }
            }
        }

        private void DiscountTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            foreach (char c in e.Text)
            {
                if (!char.IsDigit(c))
                {
                    e.Handled = true;
                    return;
                }
            }
        }
    }
}
