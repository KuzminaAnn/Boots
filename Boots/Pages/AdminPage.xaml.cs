using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using Boots.Models;

namespace Boots.Pages
{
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
            products = Core.Context.Product.ToList();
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
            if (selectedItem != null)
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
            ///<summary>
            /// Извлечение объекта Product из DataContext кнопки, которая вызвала событие удаления
            ///</summary>
            Button btn = sender as Button;
            Product DelProd = btn?.DataContext as Product;
            if (DelProd == null) return;

            OrderpRroduct del = Core.Context.OrderpRroduct
                .FirstOrDefault(a => a.IDProduct == DelProd.ID);

            if (del != null)
            {
                MessegeHelp.ShowError("Товар добавлен в заказ");
                return;
            }

            var sizeProducts = Core.Context.SizeProduct
                .Where(sp => sp.IDProduct == DelProd.ID).ToList();
            Core.Context.SizeProduct.RemoveRange(sizeProducts);

            Core.Context.Product.Remove(DelProd);
            Core.Context.SaveChanges();
            Load();
            MessegeHelp.ShowInfo("Продукт удален");
        }
    }
}