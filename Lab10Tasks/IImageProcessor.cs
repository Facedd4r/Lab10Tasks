using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab10Tasks
{
    /// <summary>
    /// Интерфейс обработчика одного изображения
    /// </summary>
    public interface IImageProcessor
    {
        Task ProcessAsync(ImageFile image, string outputFolder, CancellationToken token);
    }
}
