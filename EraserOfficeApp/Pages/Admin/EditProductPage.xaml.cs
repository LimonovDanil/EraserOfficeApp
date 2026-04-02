using EraserOfficeApp.DB;
using EraserOfficeApp.Helpers;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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

namespace EraserOfficeApp.Pages.Admin
{
    public partial class EditProductPage : Page
    {
        private Products _product; 
        private byte[] _selectedImageBytes;

        public EditProductPage(Products product)
        {
            InitializeComponent();
            _product = product;
            LoadProductData();
        }
        private void LoadProductData()
        {
            if (_product == null) return;
            txtProductName.Text = _product.ProductName;
            txtDescription.Text = _product.Description;
            txtPrice.Text = _product.Price.ToString("0.00");
            txtStockQuantity.Text = _product.StockQuantity.ToString();
            if (_product.ImageData != null && _product.ImageData.Length > 0)
            {
                _selectedImageBytes = _product.ImageData;
                ShowImagePreview(_selectedImageBytes);
                tbImageFileName.Text = "Изображение загружено";
            }
        }

        private void SelectImage_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp";
            if (dialog.ShowDialog() == true)
            {
                _selectedImageBytes = File.ReadAllBytes(dialog.FileName);
                ShowImagePreview(_selectedImageBytes);
                tbImageFileName.Text = System.IO.Path.GetFileName(dialog.FileName);
            }
        }

        private void ShowImagePreview(byte[] imageData)
        {
            if (imageData == null || imageData.Length == 0)
            {
                imgPreview.Source = null;
                return;
            }
             var ms = new MemoryStream(imageData);
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.StreamSource = ms;
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            imgPreview.Source = bitmap;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Введите название товара.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Некорректная цена.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(txtStockQuantity.Text, out int stock))
            {
                MessageBox.Show("Некорректное количество на складе.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (_product == null)
                {
                    _product = new Products();
                    Connect.db.Products.Add(_product);
                }

                _product.ProductName = txtProductName.Text.Trim();
                _product.Description = txtDescription.Text.Trim();
                _product.Price = price;
                _product.StockQuantity = stock;
                if (_selectedImageBytes != null)
                    _product.ImageData = _selectedImageBytes;

                Connect.db.SaveChanges();

                LogHelper.LogAction("EditProduct", $"Товар '{_product.ProductName}' (ID={_product.ProductID}) изменён");
                MessageBox.Show("Товар сохранён.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService?.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}
