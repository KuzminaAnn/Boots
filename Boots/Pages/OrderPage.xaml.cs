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
using Boots.Models;

namespace Boots.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrderPage.xaml
    /// </summary>
    public partial class OrderPage : Page
    {
        List<Order> orders = Core.Context.Order.ToList();
        public OrderPage()
        {
            InitializeComponent();
            Load();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ShopPage());
        }
        /// <summary>
        /// Присваивание ListBox данных
        /// </summary>
        private void Load()
        {
            Ord.ItemsSource = null;
            Ord.ItemsSource = orders;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (Afftoris.AffUser.IDRole != 1)
                MessegeHelp.ShowError("Нет нужного уровня доступа");
            else
                NavigationService.Navigate(new AddOrderPage());
        }

        private void Ord_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = Ord.SelectedItem as Order;
            NavigationService.Navigate(new RedOrderPage(selectedItem));
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            // Проверка прав доступа
            if (Afftoris.AffUser.IDRole != 1)
            {
                MessegeHelp.ShowError("Нет нужного уровня доступа");
                return;
            }

            Button btn = sender as Button;
            Order DelOrder = btn.DataContext as Order;

            // Подтверждение удаления
            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить заказ №{DelOrder.ID}?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            // Удаляем связанные позиции заказа (OrderProduct)
            var orderProducts = Core.Context.OrderpRroduct
                .Where(op => op.IDOrder == DelOrder.ID)
                .ToList();
            Core.Context.OrderpRroduct.RemoveRange(orderProducts);

            // Удаляем сам заказ
            Core.Context.Order.Remove(DelOrder);
            Core.Context.SaveChanges();

            // Обновляем список
            orders = Core.Context.Order.ToList();
            Load();

            MessegeHelp.ShowInfo("Заказ удалён");
        }
    }
}