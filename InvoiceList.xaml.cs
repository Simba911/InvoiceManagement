using InvoiceManagement.Data;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace InvoiceManagement
{
    public partial class InvoiceList : UserControl
    {
        // Raised when the user clicks Logout — LoginView listens to this
        public event EventHandler? OnLogout;

        public InvoiceList()
        {
            InitializeComponent();

            // Placeholder data — replace with a real data source in future
            ListBoxPerson.ItemsSource = new List<Person>
            {
                new Person { PersonName = "Datoie", Salary = 20 },
                new Person { PersonName = "Lukino", Salary = 14 },
                new Person { PersonName = "Gela",   Salary = 50 }
            };
        }

        private void OnLogoutClicked(object sender, RoutedEventArgs e)
        {
            OnLogout?.Invoke(this, EventArgs.Empty);
        }
    }
}
