using Mnemonika.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mnemonika.Classes
{
    internal class ImageHelper
    {
        public static void SetControlImage(PictureBox picture, string imageName)
        {
            if (picture == null) return;

            Image fallbackImage = Properties.Resources.picture;

            if (string.IsNullOrEmpty(imageName))
            {
                picture.Image = fallbackImage;
                return;
            }

            string imagesFolder = Path.Combine(Application.StartupPath, "Images");
            string fullPath = Path.Combine(imagesFolder, imageName);

            if (File.Exists(fullPath))
            {
                try
                {
                    // 🔥 КЛЮЧЕВОЙ МОМЕНТ: загружаем В КОПИЮ, чтобы не блокировать файл
                    using (var original = Image.FromFile(fullPath))
                    {
                        picture.Image = new Bitmap(original); // создаём независимую копию
                    }
                    return;
                }
                catch
                {
                    // игнорируем ошибки чтения
                }
            }

            picture.Image = fallbackImage;
        }
    }
}
