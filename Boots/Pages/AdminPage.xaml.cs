using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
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
using Boots.Models;

namespace Boots.Pages
{
    /// <summary>
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        List<Product> products = Core.Context.Product.ToList();
        public AdminPage()
        {
            InitializeComponent();
            Load();
        }
        private void Load()
        {
            Boots.ItemsSource = null;
            Boots.ItemsSource = products;
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ShopPage());
        }

        private void Prd_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = Boots.SelectedItem as Product;
            NavigationService.Navigate(new RedPage(selectedItem));
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddPrPage());
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrderPage());
        }

        private void Del_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Product DelProd = btn.DataContext as Product;
            OrderpRroduct del = Core.Context.OrderpRroduct.FirstOrDefault(a => a.IDProduct == DelProd.ID);
            if (del != null)
            {
                MessegeHelp.ShowError("Товар добавлен в заказ");
                return;
            }
            else if (DelProd == null)
            {
                Core.Context.Product.Remove(DelProd);
                Core.Context.SaveChanges();
                Load();
                MessegeHelp.ShowInfo("Продукт удален");
            }

        }
    }
}
