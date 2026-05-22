using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab10Tasks
{
    /// <summary>
    /// Реализация имитации обработки
    /// </summary>
    public class ImageProcessor : IImageProcessor
    {
        private readonly Random _random = new Random();

        public async Task ProcessAsync(ImageFile image, string outputFolder, CancellationToken token)
        {
            // Имитация задержки (500-2000 мс) – как будто выполняются изменение размера, фильтры, конвертация
            int delayMs = _random.Next(500, 2000);
            await Task.Delay(delayMs, token);

            // Имитация сохранения результата
            string outputPath = Path.Combine(outputFolder, $"{image.NameWithoutExtension}_processed.jpg");
            string report = $"Имитация обработки: {image.FileName}\n" +
                            $"Применены: изменение размера, фильтр, конвертация в JPEG\n" +
                            $"Время обработки: {delayMs} мс";
            await File.WriteAllTextAsync(outputPath, report, token);
        }
    }
}
