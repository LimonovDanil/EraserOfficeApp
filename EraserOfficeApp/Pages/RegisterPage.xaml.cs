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
    public partial class RegisterPage : Page
    {
        private MainWindow _mainWindow;
        public RegisterPage(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            if (txtPassword.Password != txtConfirm.Password) { tbError.Text = "Пароли не совпадают"; return; }
            if (Connect.db.Users.Any(u => u.Username == txtUsername.Text)) { tbError.Text = "Логин занят"; return; }
            var newUser = new Users { Username = txtUsername.Text, PasswordHash = txtPassword.Password, RoleID = 3 };
            Connect.db.Users.Add(newUser);
            Connect.db.SaveChanges();
            var newClient = new Clients
            {
                UserID = newUser.UserID,
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                Phone = txtPhone.Text,
                Email = txtEmail.Text
            };
            Connect.db.Clients.Add(newClient);
            Connect.db.SaveChanges();
            LogHelper.LogAction("Register", $"Новый {newUser.Username}");
            MessageBox.Show("Регистрация успешна!");
            NavigationService.Navigate(new LoginPage(_mainWindow));
        }
    }
}
