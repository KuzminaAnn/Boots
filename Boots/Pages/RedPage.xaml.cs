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
    /// Логика взаимодействия для RedPage.xaml
    /// </summary>
    public partial class RedPage : Page
    {
        /// <summary>
        /// Создания листов для обращения к информации в бд
        /// </summary>
        List<Tipe> pt = Core.Context.Tipe.ToList();
        List<Maker> mk = Core.Context.Maker.ToList();
        List<Provider> pro = Core.Context.Provider.ToList();

        string filename = "";
        public Product product { get; set; }
        public RedPage(Product pr)
        {
            InitializeComponent();
            product = pr;
            this.DataContext = this;

            string pic = product.Price.ToString();
            string con = product.Count.ToString();

            Art.Text = product.Artikl;
            Name.Text = product.Name;
            Discr.Text = product.Discription;
            Unit.Text = product.Unit;
            Price.Text = pic;
            Count.Text = con;

            Tipe.ItemsSource = pt;
            Tipe.SelectedValuePath = "ID";
            Tipe.SelectedValue = product.Tipe;
            Tipe.DisplayMemberPath = "Name";

            Maker.ItemsSource = mk;
            Maker.SelectedValuePath = "ID";
            Maker.SelectedValue = product.IDMaker;
            Maker.DisplayMemberPath = "Name";

            Provider.ItemsSource = pro;
            Provider.SelectedValuePath = "ID";
            Provider.SelectedValue = product.IDProvider;
            Provider.DisplayMemberPath = "Name";
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            MessegeHelp.ShowInfo("Изменения не сохранены");
            NavigationService.GoBack();
        }

        private void Image_Click(object sender, RoutedEventArgs e)
        {
            var result = new OpenFileDialog();
            if (result.ShowDialog() == true)
            {
                filename = result.FileName;

            }
        }

        private void Tipe_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string pic = product.Price.ToString();
            string con = product.Count.ToString();
            string cvn = product.Sale.ToString();
            int a = 0;

            if (Art.Text != product.Artikl)
            {
                product.Artikl = Art.Text;
                a += 1;
                Core.Context.SaveChanges();
            }
            if (Name.Text != product.Name)
            {
                product.Name = Name.Text;
                a += 1;
                Core.Context.SaveChanges();
            }
            if (Discr.Text != product.Discription)
            {
                product.Discription = Discr.Text;
                a += 1;
                Core.Context.SaveChanges();
            }
            if (Unit.Text != product.Unit)
            {
                product.Unit = Unit.Text;
                a += 1;
                Core.Context.SaveChanges();
            }
            if (Price.Text != pic)
            {
                float v = float.Parse(Price.Text);
                product.Price = v;
                a += 1;
                Core.Context.SaveChanges();
            }
            if (Count.Text != con)
            {
                int r = Convert.ToInt32(Count.Text);
                product.Count = r;
                a += 1;
                Core.Context.SaveChanges();
            }
            int newTypeId = (int)Tipe.SelectedValue;
            if (newTypeId != product.IDTipe)
            {
                product.IDTipe = newTypeId;
                a += 1;
                Core.Context.SaveChanges();
            }
            if (Sale.Text != cvn)
            {
                int xr = Convert.ToInt32(Count.Text);
                product.Sale = xr;
                a += 1;
                Core.Context.SaveChanges();
            }
            int NewMaker = (int)Maker.SelectedValue;
            if (NewMaker != product.IDMaker)
            {
                product.IDMaker = NewMaker;
                a += 1;
                Core.Context.SaveChanges();
            }
            int NewProvider = (int)Provider.SelectedValue;
            if (NewProvider != product.IDProvider)
            {
                product.IDProvider = NewProvider;
                a += 1;
                Core.Context.SaveChanges();
            }
            product.ImageP = filename;
            if (a > 0)
            {
                MessegeHelp.ShowInfo("Информация сохранена");
                NavigationService.Navigate(new AdminPage());
            }
            else if (a == 0)
            {
                MessegeHelp.ShowWarning("Нет изменений");
            }
        }
    }
}
