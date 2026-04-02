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
using EraserOfficeApp.Pages;
using EraserOfficeApp.Pages.Admin;

namespace EraserOfficeApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ContentFrame.Navigate(new LoginPage(this));
        }

        public void UpdateMenu()
        {
            MainMenu.Items.Clear();

            // Каталог
            var catalogItem = new MenuItem { Header = "Каталог" };
            catalogItem.Click += (s, e) => ContentFrame.Navigate(new CatalogPage());
            MainMenu.Items.Add(catalogItem);

            // Корзина (доступна всем авторизованным)
            var cartItem = new MenuItem { Header = "Корзина" };
            cartItem.Click += (s, e) => ContentFrame.Navigate(new CartPage());
            MainMenu.Items.Add(cartItem);

            // Мои заказы
            var ordersItem = new MenuItem { Header = "Мои заказы" };
            ordersItem.Click += (s, e) => ContentFrame.Navigate(new OrdersPage());
            MainMenu.Items.Add(ordersItem);

            // Аналитика
            var analyticsItem = new MenuItem { Header = "Аналитика продаж" };
            analyticsItem.Click += (s, e) => ContentFrame.Navigate(new AnalyticsPage());
            MainMenu.Items.Add(analyticsItem);

            // Профиль
            var profileItem = new MenuItem { Header = "Профиль" };
            profileItem.Click += (s, e) => ContentFrame.Navigate(new ProfilePage());
            MainMenu.Items.Add(profileItem);

            // Админские пункты (только для админа)
            if (Models.UserSession.IsAdmin)
            {
                var adminMenu = new MenuItem { Header = "Администрирование" };
                var usersItem = new MenuItem { Header = "Пользователи" };
                usersItem.Click += (s, e) => ContentFrame.Navigate(new UserManagementPage());
                adminMenu.Items.Add(usersItem);

                var productsItem = new MenuItem { Header = "Товары" };
                productsItem.Click += (s, e) => ContentFrame.Navigate(new ProductManagementPage());
                adminMenu.Items.Add(productsItem);

                var servicesItem = new MenuItem { Header = "Услуги" };
                servicesItem.Click += (s, e) => ContentFrame.Navigate(new ServiceManagementPage());
                adminMenu.Items.Add(servicesItem);

                var logsItem = new MenuItem { Header = "Логи" };
                logsItem.Click += (s, e) => ContentFrame.Navigate(new LogsPage());
                adminMenu.Items.Add(logsItem);

                MainMenu.Items.Add(adminMenu);
            }

            // Выход
            var exitItem = new MenuItem { Header = "Выйти" };
            exitItem.Click += (s, e) =>
            {
                Models.UserSession.CurrentUser = null;
                Models.UserSession.CurrentClient = null;
                ContentFrame.Navigate(new LoginPage(this));
            };
            MainMenu.Items.Add(exitItem);
        }
    }
}