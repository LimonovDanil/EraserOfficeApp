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
using EraserOfficeApp.DB;
using EraserOfficeApp.Helpers;
using EraserOfficeApp.Pages;

namespace EraserOfficeApp.Pages.Admin
{
    public partial class DeleteProductPage : Page
    {
        private Products _product;

        public DeleteProductPage(Products product)
        {
            InitializeComponent();
            _product = product;
            DataContext = _product;
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                bool hasOrders = Connect.db.OrderDetails.Any(od => od.ProductID == _product.ProductID);
                if (hasOrders)
                {
                    MessageBox.Show("Невозможно удалить товар, так как он присутствует в заказах.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                Connect.db.Products.Remove(_product);
                Connect.db.SaveChanges();

                LogHelper.LogAction("DeleteProduct", $"Товар '{_product.ProductName}' (ID={_product.ProductID}) удалён");
                MessageBox.Show("Товар успешно удалён.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

 
                NavigationService?.Navigate(new CatalogPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}