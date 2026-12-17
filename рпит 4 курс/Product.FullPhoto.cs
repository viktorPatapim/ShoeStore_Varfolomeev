using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace рпит_4_курс
{
    public partial class Product
    {
        public string FullPhotoPath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Photo))
                    return GetStub();

                // Вариант 1: в Photo уже полный путь (как в методичке — D:\DM\Images\xxx.jpg)
                if (Path.IsPathRooted(Photo))
                {
                    if (File.Exists(Photo))
                        return Photo;
                }
                else
                {
                    // Вариант 2: в Photo просто имя файла — ищем в папке приложения
                    string appImages = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                    string inApp = Path.Combine(appImages, Photo);
                    if (File.Exists(inApp))
                        return inApp;

                    // Вариант 3: имя файла, но старые картинки лежат в D:\DM\Images\
                    string legacyDir = @"D:\DM\Images\";
                    if (Directory.Exists(legacyDir))
                    {
                        string inLegacy = Path.Combine(legacyDir, Photo);
                        if (File.Exists(inLegacy))
                            return inLegacy;
                    }
                }

                // Вариант 4: имя с подпапкой (например, Images\xxx.jpg)
                if (Photo.Contains("\\") || Photo.Contains("/"))
                {
                    string appImages = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                    string inApp = Path.Combine(appImages, Path.GetFileName(Photo));
                    if (File.Exists(inApp))
                        return inApp;
                }

                // Ничего не нашли — заглушка
                return GetStub();
            }
        }

        private static string GetStub()
        {
            string stub = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "picture.png");
            return File.Exists(stub) ? stub : null;
        }
    }
}
