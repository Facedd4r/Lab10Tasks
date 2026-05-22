using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab10Tasks
{
    /// <summary>
    /// Модель данных изображения
    /// </summary>
    public class ImageFile
    {
        public string FullPath { get; }
        public string FileName => Path.GetFileName(FullPath);
        public string NameWithoutExtension => Path.GetFileNameWithoutExtension(FullPath);
        public string Extension => Path.GetExtension(FullPath);

        public ImageFile(string fullPath)
        {
            FullPath = fullPath;
        }
    }
}
