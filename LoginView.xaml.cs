using System;
using System.Windows;
using System.Windows.Controls;

namespace InvoiceManagement
{
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }

        public void OnLoginBtnClicked(object sender, RoutedEventArgs e)
        {
            string passwordEntered = PasswordBox.Password;
            string? envPw = Environment.GetEnvironmentVariable("InvoiceManagement");

            if (envPw == null)
            {
                MessageBox.Show(
                    "Environment variable 'InvoiceManagement' not found.\n\n" +
                    "Please set it in your system environment variables and restart the app.",
                    "Configuration Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (passwordEntered == envPw)
            {
                // Hide the login form, show the invoice list
                LoginForm.Visibility = Visibility.Collapsed;

                var invoiceList = new InvoiceList();
                invoiceList.OnLogout += HandleLogout;

                LoginContent.Visibility = Visibility.Visible;
                LoginContent.Content = invoiceList;

                // Clear the password field for security
                PasswordBox.Clear();
            }
            else
            {
                MessageBox.Show("Password is incorrect. Please try again.", "Login Failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                PasswordBox.Clear();
                PasswordBox.Focus();
            }
        }

        public void OnPasswordChanged(object sender, RoutedEventArgs e)
        {
            LoginButton.IsEnabled = !string.IsNullOrEmpty(PasswordBox.Password);
        }

        // Called when the user clicks Logout inside InvoiceList
        private void HandleLogout(object? sender, EventArgs e)
        {
            LoginContent.Content = null;
            LoginContent.Visibility = Visibility.Collapsed;
            LoginForm.Visibility = Visibility.Visible;
            LoginButton.IsEnabled = false;
            PasswordBox.Focus();
        }
    }
}
