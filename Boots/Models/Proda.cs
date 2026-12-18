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
                // папка с картинками рядом с exe: bin\Debug\Imades
                string folder = Path.Combine(Environment.CurrentDirectory, "Imades");
                string placeholder = Path.Combine(folder, "picture.png");

                if (string.IsNullOrWhiteSpace(Images))
                    return placeholder;

                // достаем чистое имя файла из любого мусора вида "\\image\\file.jpg"
                string fileName = Path.GetFileName(Images.Replace('\\', '/'));
                if (string.IsNullOrEmpty(fileName))
                    return placeholder;

                // ищем в Imades
                string fullPath = Path.Combine(folder, fileName);
                if (File.Exists(fullPath))
                    return fullPath;

                // запасной вариант: вдруг файл лежит прямо в Debug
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

                    // не копируем файл сам в себя
                    if (!string.Equals(Path.GetFullPath(value),
                                       Path.GetFullPath(dest),
                                       StringComparison.OrdinalIgnoreCase))
                    {
                        File.Copy(value, dest, true);
                    }

                    // в БД пишем ТОЛЬКО имя файла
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