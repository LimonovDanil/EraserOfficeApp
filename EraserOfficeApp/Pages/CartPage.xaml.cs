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
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshCart();
        }

        private void RefreshCart()
        {
      
            dgCart.ItemsSource = null;
            dgCart.ItemsSource = CartHelper.Items;
  
            tbTotal.Text = $"Итого: {CartHelper.TotalPrice:C}";
        }

        private void IncreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.Tag as CartItem;
            if (item != null)
            {
                item.Quantity++;
                RefreshCart();
            }
        }

        private void DecreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.Tag as CartItem;
            if (item != null)
            {
                if (item.Quantity > 1)
                    item.Quantity--;
                else
                    CartHelper.Items.Remove(item);
                RefreshCart();
            }
        }


        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.Tag as CartItem;
            if (item != null)
            {
                CartHelper.Items.Remove(item);
                RefreshCart();
            }
        }

   
        private void Checkout_Click(object sender, RoutedEventArgs e)
        {
            if (UserSession.CurrentClient == null)
            {
                MessageBox.Show("Пожалуйста, войдите как клиент.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CartHelper.Items.Count == 0)
            {
                MessageBox.Show("Корзина пуста.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }


            var order = new Orders
            {
                ClientID = UserSession.CurrentClient.ClientID,
                OrderDate = System.DateTime.Now,
                Status = "Новый",
                TotalAmount = CartHelper.TotalPrice
            };
            Connect.db.Orders.Add(order);
            Connect.db.SaveChanges(); 

            foreach (var item in CartHelper.Items)
            {
                var orderDetail = new OrderDetails
                {
                    OrderID = order.OrderID,
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    UnitPrice = item.Price
                };
                Connect.db.OrderDetails.Add(orderDetail);

                var product = Connect.db.Products.Find(item.ProductID); 
                if (product != null)
                    product.StockQuantity -= item.Quantity;
            }
            Connect.db.SaveChanges();

 
            CartHelper.Clear();
            RefreshCart();

            MessageBox.Show($"Заказ №{order.OrderID} оформлен на сумму {order.TotalAmount:C}!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

  
            NavigationService?.Navigate(new OrdersPage());
        }
    }
}