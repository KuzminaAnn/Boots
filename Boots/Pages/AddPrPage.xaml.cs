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
using System.Windows.Media.Animation;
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
        List<Size> sizes = Core.Context.Size.ToList();
        List<SizeCountItem> sizeItems = new List<SizeCountItem>();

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

            foreach (var size in sizes)
            {
                sizeItems.Add(new SizeCountItem { Size = size, Count = 0 });
            }
            SizeList.ItemsSource = sizeItems;
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(Art.Text) || string.IsNullOrEmpty(Name.Text) ||
                string.IsNullOrEmpty(Discr.Text) || string.IsNullOrEmpty(Unit.Text) ||
                string.IsNullOrEmpty(Price.Text) || string.IsNullOrEmpty(SizeLine.Text))
            {
                MessegeHelp.ShowError("Заполните все поля");
                return;
            }

            int t = (int)Tipe.SelectedValue;
            int m = (int)Maker.SelectedValue;
            int p = (int)Provider.SelectedValue;

            Product NewProduct = new Product
            {
                Artikl = Art.Text,
                Name = Name.Text,
                Unit = Unit.Text,
                Price = float.Parse(Price.Text),
                Discription = Discr.Text,
                Sale = int.Parse(Sale.Text),
                SizeLine = SizeLine.Text,
                IDTipe = t,
                IDMaker = m,
                IDProvider = p,
            };

            Core.Context.Product.Add(NewProduct);

            try
            {
                Core.Context.SaveChanges();
                if (!string.IsNullOrWhiteSpace(filename))
                {
                    NewProduct.ImageP = filename;
                    Core.Context.SaveChanges();
                }
            }
            ///<summary>
            /// Обработка исключений валидации Entity Framework для вывода детальной информации о некорректных полях
            ///</summary>
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                string errors = "";
                foreach (var eve in ex.EntityValidationErrors)
                {
                    errors += $"Сущность: {eve.Entry.Entity.GetType().Name}\n";
                    foreach (var ve in eve.ValidationErrors)
                    {
                        errors += $"  Поле: {ve.PropertyName} — {ve.ErrorMessage}\n";
                    }
                }
                MessageBox.Show("Ошибка валидации:\n" + errors);
                return;
            }

            if (!string.IsNullOrWhiteSpace(filename))
            {
                NewProduct.ImageP = filename;
                Core.Context.SaveChanges();
            }

            foreach (var item in sizeItems)
            {
                if (item.Count > 0)
                {
                    Core.Context.SizeProduct.Add(new SizeProduct
                    {
                        IDProduct = NewProduct.ID,
                        IDSize = item.Size.ID,
                        Count = item.Count
                    });
                }
            }
            Core.Context.SaveChanges();

            MessegeHelp.ShowInfo("Продукт добавлен");
            NavigationService.Navigate(new AdminPage());
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            MessegeHelp.ShowWarning("Продукт не добавлен");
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
    public class SizeCountItem
    {
        public Size Size { get; set; }
        public int Count { get; set; }
    }
}
