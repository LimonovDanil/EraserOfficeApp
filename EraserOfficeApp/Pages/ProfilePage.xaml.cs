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
    public partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            InitializeComponent();
            if (UserSession.CurrentClient != null)
            {
                txtFirstName.Text = UserSession.CurrentClient.FirstName;
                txtLastName.Text = UserSession.CurrentClient.LastName;
                txtPhone.Text = UserSession.CurrentClient.Phone;
                txtEmail.Text = UserSession.CurrentClient.Email;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var client = UserSession.CurrentClient;
            if (client != null)
            {
                client.FirstName = txtFirstName.Text;
                client.LastName = txtLastName.Text;
                client.Phone = txtPhone.Text;
                client.Email = txtEmail.Text;
                Connect.db.SaveChanges();
            }
            if (!string.IsNullOrWhiteSpace(txtNewPassword.Password))
            {
                UserSession.CurrentUser.PasswordHash = txtNewPassword.Password;
                Connect.db.SaveChanges();
            }
            MessageBox.Show("Сохранено");
        }
    }
}
