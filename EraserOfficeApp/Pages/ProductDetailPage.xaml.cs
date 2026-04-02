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

namespace EraserOfficeApp.Pages
{
    public partial class ProductDetailPage : Page
    {
        public Products CurrentProduct { get; set; }
        public List<OrderDetails> OrderHistory { get; set; }

        public ProductDetailPage(Products product)
        {
            InitializeComponent();
            CurrentProduct = product;
            OrderHistory = Connect.db.OrderDetails.Where(od => od.ProductID == product.ProductID).ToList();
            DataContext = this;
        }
    }
}