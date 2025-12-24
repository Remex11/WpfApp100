using System;
using System.Collections.Generic;
using System.Windows;

namespace PhoneListApp
{
    public partial class MainWindow : Window
    {
        private List<Phone> phones = new List<Phone>();

        public MainWindow()
        {
            InitializeComponent();

            phones.Add(new Phone { Title = "iPhone 10", Company = "Apple", Price = 58000 });
            phones.Add(new Phone { Title = "Redmi Note 10S", Company = "Xiaomi", Price = 28000 });
            phones.Add(new Phone { Title = "iPhone 12 Pro Max Super Idol", Company = "Apple", Price = 158000 });
            phones.Add(new Phone { Title = "3310", Company = "Nokia", Price = 800 });

            mainListBox.ItemsSource = phones;
        }

        private void AddPhone_Click(object sender, RoutedEventArgs e)
        {
            phones.Add(new Phone
            {
                Title = titleBox.Text,
                Company = companyBox.Text,
                Price = Convert.ToDecimal(priceBox.Text)
            });

            mainListBox.ItemsSource = null;
            mainListBox.ItemsSource = phones;
        }

        private void RemovePhone_Click(object sender, RoutedEventArgs e)
        {
            Phone phone = mainListBox.SelectedItem as Phone;

            if (phone != null)
            {
                phones.Remove(phone);
                mainListBox.ItemsSource = null;
                mainListBox.ItemsSource = phones;
            }
        }
    }
}
