using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab10Tasks
{
    /// <summary>
    /// Обработчик одной части
    /// </summary>
    public class ChunkProcessor
    {
        private readonly IImageProcessor _imageProcessor;
        private readonly int _chunkId;

        public ChunkProcessor(IImageProcessor imageProcessor, int chunkId)
        {
            _imageProcessor = imageProcessor;
            _chunkId = chunkId;
        }

        public async Task<(int success, int errors)> ProcessAsync(
            List<ImageFile> images,
            string outputFolder,
            CancellationToken token)
        {
            int success = 0, errors = 0;
            Console.WriteLine($"[Часть {_chunkId}] Начало обработки {images.Count} изображений.");

            foreach (var image in images)
            {
                token.ThrowIfCancellationRequested();

                try
                {
                    await _imageProcessor.ProcessAsync(image, outputFolder, token);
                    success++;
                    Console.WriteLine($"[Часть {_chunkId}]  Обработано: {image.FileName}");
                }
                catch (OperationCanceledException)
                {
                    Console.WriteLine($"[Часть {_chunkId}]  Отмена во время обработки {image.FileName}");
                    throw;
                }
                catch (Exception ex)
                {
                    errors++;
                    Console.WriteLine($"[Часть {_chunkId}]  Ошибка при обработке {image.FileName}: {ex.Message}");
                }
            }

            Console.WriteLine($"[Часть {_chunkId}] Завершена. Успешно: {success}, Ошибок: {errors}");
            return (success, errors);
        }
    }
}
