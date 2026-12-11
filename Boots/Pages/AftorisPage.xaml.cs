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
    /// Логика взаимодействия для AftorisPage.xaml
    /// </summary>
    public partial class AftorisPage : Page
    {
        List<User> user = Core.Context.User.ToList();
        public AftorisPage()
        {
            InitializeComponent();
        }
       /// <summary>
       /// Обработка входа в аккаунт
       /// </summary>
       /// <param name="sender">Принимает информацию кнопки</param>
       /// <param name="e">Информация о событии</param>
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(login.Text) || string.IsNullOrEmpty(pasword.Password))
            {
                MessageBox.Show("Заполните поля!");
                return;
            }
            else
            {
                User au = user.FirstOrDefault(a => a.Login == login.Text);
                if (au != null)
                {
                    string pass = pasword.Password;
                    if (au.Password == pass)
                    {
                        Afftoris.AffUser = au;
                        MessageBox.Show("Вы вошли в аккаунт");
                        NavigationService.Navigate(new ShopPage());
                    }
                    else
                    {
                        MessegeHelp.ShowError("Пользователь не найден");
                        return;
                    }
                }
                else
                {
                    MessegeHelp.ShowError("Пользователь не найден");
                    return;
                }

            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ShopPage());
        }
    }
}
