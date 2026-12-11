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
using Microsoft.Win32;

namespace Boots.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddPrPage.xaml
    /// </summary>
    public partial class AddPrPage : Page
    {
        List<Tipe> pt = Core.Context.Tipe.ToList();
        List<Maker> mk = Core.Context.Maker.ToList();
        List<Provider> pro = Core.Context.Provider.ToList();

        string filename = null;
        public AddPrPage()
        {
            InitializeComponent();
            InitializeComponent(); Tipe.ItemsSource = pt;
            Tipe.SelectedIndex = 0;
            Tipe.DisplayMemberPath = "Name";
            Tipe.SelectedValuePath = "ID";

            Maker.ItemsSource = mk;
            Maker.SelectedIndex = 0;
            Maker.DisplayMemberPath = "Name";
            Maker.SelectedValuePath = "ID";

            Provider.ItemsSource = pro;
            Provider.SelectedIndex = 0;
            Provider.DisplayMemberPath = "Name";
            Provider.SelectedValuePath = "ID";
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(Art.Text) || string.IsNullOrEmpty(Name.Text) || string.IsNullOrEmpty(Discr.Text) || string.IsNullOrEmpty(Unit.Text) || string.IsNullOrEmpty(Price.Text) || string.IsNullOrEmpty(Count.Text))
            {
                MessegeHelp.ShowError("Заполните все поля");
            }
            else
            {
                int t = (int)Tipe.SelectedIndex;
                int m = (int)Maker.SelectedIndex;
                int p = (int)Provider.SelectedIndex;

                Product NewProduct = new Product
                {
                    Artikl = Art.Text,
                    Name = Name.Text,
                    Unit = Unit.Text,
                    Price = float.Parse(Price.Text),
                    Count = int.Parse(Count.Text),
                    Discription = Discr.Text,
                    Sale = int.Parse(Sale.Text),
                    IDTipe = t,
                    IDMaker = m,
                    IDProvider = p,
                    ImageP = filename
                };
                Core.Context.Product.Add(NewProduct);
                Core.Context.SaveChanges();

                MessegeHelp.ShowInfo("Продукт добавлен");
                NavigationService.Navigate(new AdminPage());
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            MessegeHelp.ShowInfo("Продукт не добавлен");
            NavigationService.Navigate(new AdminPage());
        }

        private void Image_Click(object sender, RoutedEventArgs e)
        {
            ///<summary>
            ///Открытие файла для замены картинки
            /// </summary>
            var result = new OpenFileDialog();
            if (result.ShowDialog() == true)
            {
                filename = result.FileName;

            }
        }
    }
}
