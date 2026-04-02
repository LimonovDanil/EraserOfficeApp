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
using EraserOfficeApp.Models;

namespace EraserOfficeApp.Pages
{

    public partial class CatalogPage : Page
    {
        public List<Products> Products { get; set; }
        public bool IsAdmin => UserSession.IsAdmin;
        public bool IsClient => UserSession.IsClient;

        public CatalogPage()
        {
            InitializeComponent();
            Products = Connect.db.Products.ToList();
            DataContext = this;
        }
        private void GoToCart_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CartPage());
        }

        private void ViewDetails_Click(object sender, RoutedEventArgs e)
        {
            var prod = (sender as Button)?.Tag as Products;
            if (prod != null) NavigationService.Navigate(new ProductDetailPage(prod));
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            var prod = (sender as Button)?.Tag as Products;
            if (prod != null) { CartHelper.AddToCart(prod); MessageBox.Show("Добавлено в корзину"); }
        }

        private void EditProduct_Click(object sender, RoutedEventArgs e)
        {
            var product = (sender as Button)?.Tag as Products;
            if (product != null)
            {
                NavigationService?.Navigate(new EraserOfficeApp.Pages.Admin.EditProductPage(product));
            }
        }
        private void DeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            var product = (sender as Button)?.Tag as Products;
            if (product != null)
            {
                NavigationService?.Navigate(new EraserOfficeApp.Pages.Admin.DeleteProductPage(product));
            }
        }

    }
}
