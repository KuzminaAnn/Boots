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
using Boots.Pages;

namespace Boots
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Load();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.GoBack();

        }
        private void Load()
        {
            if (Afftoris.AffUser != null)
            {
                NameUser.Text = Afftoris.AffUser.Name;

            }
        }
        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (!(e.Content is Page page)) return;
            this.Title = $"ООО «Обувь» - {page.Title}";

            if (e.Content is Pages.AftorisPage)
            {
                Back.Visibility = Visibility.Hidden;
                Akk.Visibility = Visibility.Hidden;
                Order.Visibility = Visibility.Hidden;
                NameUser.Text = null;
                Afftoris.AffUser = null;
            }
            else
            {
                Back.Visibility = Visibility.Visible;
                if (Afftoris.AffUser != null)
                {
                    NameUser.Text = Afftoris.AffUser.Name;
                    if (Afftoris.AffUser.IDRole == 1)
                    {
                        Akk.Visibility = Visibility.Visible;
                    }
                    if (Afftoris.AffUser.IDRole == 1 || Afftoris.AffUser.IDRole == 2)
                    {
                        Order.Visibility = Visibility.Visible;
                    }
                }
                else
                    NameUser.Text = null;
            }
        }

        private void Akk_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.NavigationService.Navigate(new AdminPage());
        }

        private void Order_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.NavigationService.Navigate(new OrderPage());
        }
    }
}