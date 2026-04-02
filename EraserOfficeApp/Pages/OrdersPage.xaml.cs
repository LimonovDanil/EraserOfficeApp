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
using EraserOfficeApp.Models;

namespace EraserOfficeApp.Pages
{
    public partial class OrdersPage : Page
    {
        public OrdersPage()
        {
            InitializeComponent();
            if (UserSession.IsAdmin || UserSession.IsManager)
                dgOrders.ItemsSource = Connect.db.Orders.ToList();
            else if (UserSession.CurrentClient != null)
                dgOrders.ItemsSource = Connect.db.Orders.Where(o => o.ClientID == UserSession.CurrentClient.ClientID).ToList();
        }
    }
}
