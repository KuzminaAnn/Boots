using System;
using System.Collections;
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
    /// Логика взаимодействия для ShopPage.xaml
    /// </summary>
    public partial class ShopPage : Page
    {
        List<Product> products = Core.Context.Product.ToList();
        List<Provider> fabr = Core.Context.Provider.ToList();
        List<SizeProduct> sp = Core.Context.SizeProduct.ToList();
        
        public ShopPage()
        {
            InitializeComponent();
            Load();
            List<Sortir> sorrrt = new List<Sortir>
                {
                    new Sortir
                    {
                        Name = "По умолчанию",
                    },
                    new Sortir
                    {
                        Name = "По возрастанию",
                    },
                    new Sortir
                    {
                        Name = "По убыванию",
                    },
                    new Sortir
                    {
                        Name = "По цене",
                    },
                    new Sortir
                    {
                        Name = "По скидке",
                    },
                };
            Sort.ItemsSource = sorrrt;
            Sort.SelectedIndex = 0;
            Sort.DisplayMemberPath = "Name";

            var allUsersItem = new Provider { ID = 0, Name = "Все производители" };
            fabr.Insert(0, allUsersItem);
            Filtr.ItemsSource = fabr;
            Filtr.SelectedIndex = 0;
            Filtr.DisplayMemberPath = "Name";
        }

        private void Load()
        {
            Boots.ItemsSource = null;
            Boots.ItemsSource = products;
            if (Afftoris.AffUser == null)
            {
                Stack.Visibility = Visibility.Collapsed;
            }
            else if (Afftoris.AffUser.IDRole == 3)
            {
                Stack.Visibility = Visibility.Collapsed;
            }

        }

        private void Acc_Click(object sender, RoutedEventArgs e)
        {
            ///<summary>
            /// Проверка на авторизованного пользоватееля и его роль для отображении кнопки аккаунт
            /// </summary>
            if (Afftoris.AffUser != null)
            {
                if (Afftoris.AffUser.IDRole == 1)
                    NavigationService.Navigate(new AdminPage());
            }
        }

        private void Sort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Sort.SelectedIndex == 0)
            {
                Boots.ItemsSource = null;
                Boots.ItemsSource = products;
            }
            if (Sort.SelectedIndex == 1)
            {
                Boots.ItemsSource = null;
                Boots.ItemsSource = Core.Context.Product.OrderBy(q => q.Count).ToList();
            }
            else if (Sort.SelectedIndex == 2)
            {
                Boots.ItemsSource = null;
                Boots.ItemsSource = Core.Context.Product.OrderByDescending(q => q.Count).ToList();
            }
            if (Sort.SelectedIndex == 3)
            {
                Boots.ItemsSource = null;
                Boots.ItemsSource = Core.Context.Product.OrderBy(q => q.Price).ToList();
            }
            if (Sort.SelectedIndex == 4)
            {
                Boots.ItemsSource = null;
                Boots.ItemsSource = Core.Context.Product.OrderBy(q => q.Sale).ToList();
            }
        }

        private void Filtr_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedUser = Filtr.SelectedItem as Provider;
            var filteredUsl = products.Where(b => b.IDProvider == selectedUser.ID).ToList();
            if (selectedUser == null || selectedUser.ID == 0)
            {
                Boots.ItemsSource = products;
                return;
            }
            else
            {
                Boots.ItemsSource = products.Where(a => a.IDProvider == selectedUser.ID);
            }
        }

        private void Poisc_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Poisc.Text))
            {
                Boots.ItemsSource = products;
            }
            else
            {
                var PoiscBake = products.Where(q => q.Name.ToLower().Contains(Poisc.Text.ToLower()));
                Boots.ItemsSource = PoiscBake.ToList();
            }
        }

    }
}

