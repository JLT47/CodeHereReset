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
using System.Windows.Shapes;

using CodeHereReset.Models;
using CodeHereReset.Services;

namespace CodeHereReset.Pages
{
    public partial class RegisterUserWindow : Window
    {
        private UserService service = new UserService();

        public RegisterUserWindow()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            if(cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Please select a role");
                return;
            }
            User user = new User
            {
                FullName = txtFullName.Text,
                Username = txtUsername.Text,
                Password = txtPassword.Password,
                Role = (cmbRole.SelectedItem as ComboBoxItem).Content.ToString()
            };

            service.RegisterUser(user);

            MessageBox.Show("User registered successfully.");

            this.Close();
        }
    }
}
