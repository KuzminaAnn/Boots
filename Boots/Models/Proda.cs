using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

                int total = SizeProduct.Sum(sp => sp.Count);
                return total == 0;
            }
        }

        public string ImageP
        {
            get
            {
                string path = $"{Environment.CurrentDirectory}{Images}";
                if (!string.IsNullOrWhiteSpace(Images) && File.Exists(path))
                    return path;
                return $"{Environment.CurrentDirectory}/image/picture.png";
            }
            set
            {
                try
                {

                    string fileName = Path.GetFileName(value);
                    string destinationPath = Path.Combine(
                        Path.Combine(Environment.CurrentDirectory, "image"), fileName);
                    File.Copy(value, destinationPath, true);
                    Images = @"\\image\\" + fileName;// destinationPath;
                }
                catch (Exception ex) { MessageBox.Show($"{ex}"); }
            }
        }
    }
}
