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
    /// Логика взаимодействия для AddOrderPage.xaml
    /// </summary>
    public partial class AddOrderPage : Page
    {
        List<User> users = Core.Context.User.ToList();
        List<Point> point = Core.Context.Point.ToList();
        List<Order> ord = Core.Context.Order.ToList();

        public AddOrderPage()
        {
            InitializeComponent();

            Point.ItemsSource = point;
            Point.SelectedValuePath = "ID";
            Point.DisplayMemberPath = "Adress";
            Point.SelectedIndex = 0;

            User.ItemsSource = users;
            User.SelectedValuePath = "ID";
            User.DisplayMemberPath = "Name";
            User.SelectedIndex = 0;

            ///<summary>
            ///Создание листа для ComboBox Stats
            /// </summary>
            List<Status> statuses = new List<Status>
            {
                new Status
                {
                    Stat = "Новый",
                },
                new Status
                {
                    Stat = "Звершен",
                },
            };
            Stats.ItemsSource = statuses;
            Stats.SelectedIndex = 0;
            Stats.DisplayMemberPath = "Stat";
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(Art.Text) || string.IsNullOrEmpty(Stats.Text) || DatePicker.SelectedDate == null || DateEnd.SelectedDate == null)
            {
                MessegeHelp.ShowError("Не все поля заполнены");
            }
            else
            {
                string s = "";
                if (Stats.SelectedIndex == 0)
                    s = "Новый";
                else
                    s = "Звершен";
                int NewPoint = (int)Point.SelectedValue;
                int NewUser = (int)User.SelectedValue;
                Order NewOrder = new Order
                {
                    Artikle = Art.Text,
                    StartDate = (DateTime)DatePicker.SelectedDate,
                    EndDate = (DateTime)DateEnd.SelectedDate,
                    IDPoint = NewPoint,
                    IDUser = NewUser,
                    Status = s
                };
                Core.Context.Order.Add(NewOrder);
                Core.Context.SaveChanges();

                MessegeHelp.ShowInfo("Заказ добавлен");
                NavigationService.Navigate(new OrderPage());
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            MessegeHelp.ShowInfo("Заказ не добавлен");
            NavigationService.Navigate(new OrderPage());
        }
    }
}