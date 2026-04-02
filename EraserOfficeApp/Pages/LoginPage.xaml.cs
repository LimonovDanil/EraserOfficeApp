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
    public partial class LoginPage : Page
    {
        private MainWindow _mainWindow;
        public LoginPage(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            var user = Connect.db.Users.FirstOrDefault(u => u.Username == txtUsername.Text && u.PasswordHash == txtPassword.Password);
            if (user != null)
            {
                UserSession.CurrentUser = user;
                if (user.RoleID == 3)
                    UserSession.CurrentClient = Connect.db.Clients.FirstOrDefault(c => c.UserID == user.UserID);
                _mainWindow.UpdateMenu();
                _mainWindow.ContentFrame.Navigate(new CatalogPage());
                LogHelper.LogAction("Login", $"Вход {user.Username}");
            }
            else tbError.Text = "Неверный логин или пароль";
        }

        private void Register_Click(object sender, RoutedEventArgs e) =>
            NavigationService.Navigate(new RegisterPage(_mainWindow));
    }
}
