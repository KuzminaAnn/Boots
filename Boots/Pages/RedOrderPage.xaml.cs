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
using WSUniversalLib;

namespace Boots.Pages
{
    /// <summary>
    /// Логика взаимодействия для RedOrderPage.xaml
    /// </summary>
    public partial class RedOrderPage : Page
    {
        /// <summary>
        /// Создания листов для обращения к информации в бд
        /// </summary>
        public Order order { get; set; }
        List<User> users = Core.Context.User.ToList();
        List<Point> point = Core.Context.Point.ToList();
        private Calculation calculation;
        public RedOrderPage(Order o)
        {
            order = o;
            InitializeComponent();
            calculation = new Calculation();

            Art.Text = order.Artikle;
            Stats.Text = order.Status;

            Point.ItemsSource = point;
            Point.SelectedValuePath = "ID";
            Point.DisplayMemberPath = "Adress";
            Point.SelectedValue = order.IDPoint;

            User.ItemsSource = users;
            User.SelectedValuePath = "ID";
            User.DisplayMemberPath = "Name";
            User.SelectedValue = order.IDUser;

            DatePicker.SelectedDate = order.StartDate;
            DateEnd.SelectedDate = order.EndDate;

        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            MessegeHelp.ShowInfo("Изменения не сохранены");
            NavigationService.GoBack();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (Art.Text != order.Artikle)
            {
                order.Artikle = Art.Text;
                Core.Context.SaveChanges();
            }
            if (Stats.Text != order.Status)
            {
                order.Status = Stats.Text;
                Core.Context.SaveChanges();
            }
            int NewPoint = (int)Point.SelectedValue;
            if (NewPoint != order.IDPoint)
            {
                order.IDPoint = NewPoint;
                Core.Context.SaveChanges();
            }
            int NewUser = (int)User.SelectedValue;
            if (NewUser != order.IDUser)
            {
                order.IDUser = NewUser;
                Core.Context.SaveChanges();
            }
            if (DatePicker.SelectedDate != order.StartDate)
            {
                if (DatePicker.SelectedDate != null)
                    order.StartDate = (DateTime)DatePicker.SelectedDate;
            }
            if (DateEnd.SelectedDate != order.EndDate)
            {
                if (DateEnd.SelectedDate != null)
                    order.EndDate = (DateTime)DateEnd.SelectedDate;
            }
            MessegeHelp.ShowInfo("Информация сохранена");
            NavigationService.Navigate(new OrderPage());
        }
        private void CalculateOrder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 1. Находим запись связующей таблицы по ID заказа
                OrderpRroduct op = Core.Context.OrderpRroduct
                    .FirstOrDefault(x => x.IDOrder == order.ID);

                if (op == null)
                {
                    MessageBox.Show("В заказе нет привязки к товару (OrderpProduct).",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // 2. Находим товар напрямую по ID — без поиска по строке
                Product product = Core.Context.Product
                    .FirstOrDefault(p => p.ID == op.IDProduct);

                if (product == null)
                {
                    MessageBox.Show($"Товар с ID={op.IDProduct} не найден в Product.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // 3. Количество берём из той же связующей таблицы
                int count = op.Count; // ⚠ проверьте реальное имя поля в OrderpProduct.cs

                int categoryId = product.IDTipe;
                int supplierId = product.IDProvider;
                float price = (float)product.Price;
                float discount = (float)product.Sale / 100f;

                int result = calculation.GetQuantityForOrder(categoryId, supplierId, count, price, discount);

                if (result == -1)
                {
                    MessageBox.Show(
                        $"Метод вернул -1 (некорректные параметры).\n\n" +
                        $"categoryId={categoryId}, supplierId={supplierId},\n" +
                        $"count={count}, price={price}, discount={discount}",
                        "Ошибка расчёта", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show(
                        $"Для заказа (ID={order.ID}) необходимо закупить:\n" +
                        $"Объём закупки: {result} условных единиц\n\n" +
                        $"Товар: {product.Artikl}\n" +
                        $"- Категория: {categoryId}\n" +
                        $"- Поставщик: {supplierId}\n" +
                        $"- Количество: {count} шт.\n" +
                        $"- Цена: {price} руб.\n" +
                        $"- Скидка: {discount * 100:F0}%",
                        "Расчёт объёма закупки",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
