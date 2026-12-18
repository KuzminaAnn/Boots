using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;

namespace Boots
{
    public partial class Product
    {
        public bool saleel { get => Sale > 15; }
        public bool salaal { get => Sale != null; }

        public double? NewPrice
        {
            get { return Price * (100 - Sale) / 100; }
        }

        public int TotalCount
        {
            get
            {
                if (SizeProduct == null || !SizeProduct.Any())
                    return 0;
                return SizeProduct.Sum(sp => sp.Count);
            }
        }

        public bool clan
        {
            get
            {
                if (SizeProduct == null || !SizeProduct.Any())
                    return true;
                return SizeProduct.Sum(sp => sp.Count) == 0;
            }
        }

        public string ImageP
        {
            get
            {
                string folder = Path.Combine(Environment.CurrentDirectory, "Imades");
                string placeholder = Path.Combine(folder, "picture.png");

                if (string.IsNullOrWhiteSpace(Images))
                    return placeholder;

                string fileName = Path.GetFileName(Images.Replace('\\', '/'));
                if (string.IsNullOrEmpty(fileName))
                    return placeholder;

                string fullPath = Path.Combine(folder, fileName);
                if (File.Exists(fullPath))
                    return fullPath;

                string altPath = Path.Combine(Environment.CurrentDirectory, fileName);
                if (File.Exists(altPath))
                    return altPath;

                return placeholder;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) return;

                try
                {
                    string folder = Path.Combine(Environment.CurrentDirectory, "Imades");
                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    string fileName = Path.GetFileName(value);
                    if (string.IsNullOrEmpty(fileName)) return;

                    string dest = Path.Combine(folder, fileName);

                    if (!string.Equals(Path.GetFullPath(value),
                                       Path.GetFullPath(dest),
                                       StringComparison.OrdinalIgnoreCase))
                    {
                        File.Copy(value, dest, true);
                    }

                    Images = fileName;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения картинки:\n" + ex.Message);
                }
            }
        }
    }
}