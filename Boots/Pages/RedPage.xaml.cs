using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Boots.Models;
using Microsoft.Win32;

namespace Boots.Pages
{
    public partial class RedPage : Page
    {
        List<Tipe> pt = Core.Context.Tipe.ToList();
        List<Maker> mk = Core.Context.Maker.ToList();
        List<Provider> pro = Core.Context.Provider.ToList();
        List<Size> sizes = Core.Context.Size.ToList();

        string filename = "";
        public Product product { get; set; }
        List<SizeCountRow> sizeItems = new List<SizeCountRow>();

        public RedPage(Product pr)
        {
            InitializeComponent();
            product = pr;
            this.DataContext = this;

            Art.Text = product.Artikl;
            Name.Text = product.Name;
            Discr.Text = product.Discription;
            Unit.Text = product.Unit;
            Price.Text = product.Price.ToString();
            Sale.Text = product.Sale.ToString();

            Tipe.ItemsSource = pt;
            Tipe.SelectedValuePath = "ID";
            Tipe.SelectedValue = product.IDTipe;
            Tipe.DisplayMemberPath = "Name";

            Maker.ItemsSource = mk;
            Maker.SelectedValuePath = "ID";
            Maker.SelectedValue = product.IDMaker;
            Maker.DisplayMemberPath = "Name";

            Provider.ItemsSource = pro;
            Provider.SelectedValuePath = "ID";
            Provider.SelectedValue = product.IDProvider;
            Provider.DisplayMemberPath = "Name";

            foreach (var size in sizes)
            {
                var existing = Core.Context.SizeProduct
                    .FirstOrDefault(sp => sp.IDProduct == product.ID && sp.IDSize == size.ID);

                sizeItems.Add(new SizeCountRow
                {
                    Sz = size,
                    Count = existing?.Count ?? 0
                });
            }

            SizeList.ItemsSource = sizeItems;
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            MessegeHelp.ShowWarning("Изменения не сохранены");
            NavigationService.GoBack();
        }

        private void Image_Click(object sender, RoutedEventArgs e)
        {
            var result = new OpenFileDialog();
            if (result.ShowDialog() == true)
                filename = result.FileName;
        }

        private void Tipe_SelectionChanged(object sender, SelectionChangedEventArgs e) { }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !int.TryParse(e.Text, out _);
        }

        ///<summary>
        /// Сохранение изменений товара и связанных записей о размерах с использованием счетчика 'a' для фиксации факта правок
        ///</summary>
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            int a = 0;

            if (Art.Text != product.Artikl) { product.Artikl = Art.Text; a++; }
            if (Name.Text != product.Name) { product.Name = Name.Text; a++; }
            if (Discr.Text != product.Discription) { product.Discription = Discr.Text; a++; }
            if (Unit.Text != product.Unit) { product.Unit = Unit.Text; a++; }

            if (float.TryParse(Price.Text, out float np) && np != product.Price)
            { product.Price = np; a++; }

            if (float.TryParse(Sale.Text, out float ns) && ns != product.Sale)
            { product.Sale = ns; a++; }

            int nt = (int)Tipe.SelectedValue;
            if (nt != product.IDTipe) { product.IDTipe = nt; a++; }

            int nm = (int)Maker.SelectedValue;
            if (nm != product.IDMaker) { product.IDMaker = nm; a++; }

            int npr = (int)Provider.SelectedValue;
            if (npr != product.IDProvider) { product.IDProvider = npr; a++; }

            if (!string.IsNullOrWhiteSpace(filename)) { product.ImageP = filename; a++; }

            foreach (var item in sizeItems)
            {
                var existing = Core.Context.SizeProduct
                    .FirstOrDefault(sp => sp.IDProduct == product.ID && sp.IDSize == item.Sz.ID);

                if (existing != null)
                {
                    if (item.Count != existing.Count)
                    { existing.Count = item.Count; a++; }

                    if (item.Count == 0)
                    { Core.Context.SizeProduct.Remove(existing); a++; }
                }
                else if (item.Count > 0)
                {
                    Core.Context.SizeProduct.Add(new SizeProduct
                    {
                        IDProduct = product.ID,
                        IDSize = item.Sz.ID,
                        Count = item.Count
                    });
                    a++;
                }
            }

            if (a > 0)
            {
                Core.Context.SaveChanges();
                MessegeHelp.ShowInfo("Информация сохранена");
                NavigationService.Navigate(new AdminPage());
            }
            else
            {
                MessegeHelp.ShowWarning("Нет изменений");
            }
        }
    }

    public class SizeCountRow : INotifyPropertyChanged
    {
        private Size _sz;
        private int _count;

        public Size Sz
        {
            get => _sz;
            set { _sz = value; OnPropertyChanged(nameof(Sz)); OnPropertyChanged(nameof(SizeName)); }
        }

        public int Count
        {
            get => _count;
            set { _count = value; OnPropertyChanged(nameof(Count)); }
        }

        public string SizeName => _sz != null ? _sz.Size1.ToString() : "";

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}