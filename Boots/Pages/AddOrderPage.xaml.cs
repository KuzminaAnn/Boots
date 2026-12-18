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
    public partial class AddOrderPage : Page
    {
        List<User> users = Core.Context.User.ToList();
        List<Point> points = Core.Context.Point.ToList();
        List<Product> products = Core.Context.Product.ToList();

        public AddOrderPage()
        {
            InitializeComponent();

            // Заполнение ComboBox продуктов
            Product.ItemsSource = products;
            Product.SelectedValuePath = "ID";
            Product.DisplayMemberPath = "Name";
            Product.SelectedIndex = -1;

            // Заполнение ComboBox пунктов выдачи
            Point.ItemsSource = points;
            Point.SelectedValuePath = "ID";
            Point.DisplayMemberPath = "Adress";
            Point.SelectedIndex = 0;

            // Заполнение ComboBox пользователей
            User.ItemsSource = users;
            User.SelectedValuePath = "ID";
            User.DisplayMemberPath = "Name";
            User.SelectedIndex = 0;

            // Заполнение ComboBox статусов
            List<Status> statuses = new List<Status>
            {
                new Status { Stat = "Новый" },
                new Status { Stat = "Завершен" }
            };
            Stats.ItemsSource = statuses;
            Stats.SelectedIndex = 0;
            Stats.DisplayMemberPath = "Stat";
        }

        // Автоматическое заполнение артикула при выборе продукта
        private void Product_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Product.SelectedItem is Product selectedProduct)
            {
                Art.Text = selectedProduct.Artikl;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Проверка заполнения полей
            if (Product.SelectedItem == null ||
                string.IsNullOrEmpty(Count.Text) ||
                Stats.SelectedIndex == -1 ||
                DatePicker.SelectedDate == null ||
                DateEnd.SelectedDate == null)
            {
                MessegeHelp.ShowError("Не все поля заполнены");
                return;
            }

            // Проверка количества
            if (!int.TryParse(Count.Text, out int count) || count <= 0)
            {
                MessegeHelp.ShowError("Некорректное количество");
                return;
            }

            // Определение статуса
            string status = Stats.SelectedIndex == 0 ? "Новый" : "Завершен";

            int pointId = (int)Point.SelectedValue;
            int userId = (int)User.SelectedValue;
            Product selectedProduct = Product.SelectedItem as Product;

            // Создание заказа
            Order newOrder = new Order
            {
                Artikle = selectedProduct.Artikl,
                StartDate = (DateTime)DatePicker.SelectedDate,
                EndDate = (DateTime)DateEnd.SelectedDate,
                IDPoint = pointId,
                IDUser = userId,
                Code = 0, // Можно генерировать автоматически
                Status = status
            };

            Core.Context.Order.Add(newOrder);
            Core.Context.SaveChanges();

            // Создание связи заказа с продуктом
            OrderpRroduct orderProduct = new OrderpRroduct
            {
                IDOrder = newOrder.ID,
                IDProduct = selectedProduct.ID,
                Count = count
            };

            Core.Context.OrderpRroduct.Add(orderProduct);
            Core.Context.SaveChanges();

            MessegeHelp.ShowInfo("Заказ добавлен");
            NavigationService.Navigate(new OrderPage());
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            MessegeHelp.ShowInfo("Заказ не добавлен");
            NavigationService.Navigate(new OrderPage());
        }
    }
}