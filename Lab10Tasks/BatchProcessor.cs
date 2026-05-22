using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab10Tasks
{
    public class BatchProcessor
    {
        private readonly IImageProcessor _imageProcessor;
        private readonly int _partsCount;

        public BatchProcessor(IImageProcessor imageProcessor, int partsCount = 4)
        {
            _imageProcessor = imageProcessor;
            _partsCount = partsCount;
        }

        public async Task<(int totalSuccess, int totalErrors)> ProcessBatchAsync(
            string inputFolder,
            string outputFolder,
            CancellationToken cancellationToken = default)
        {
            // Проверяем входную папку
            if (!Directory.Exists(inputFolder))
                throw new DirectoryNotFoundException($"Папка '{inputFolder}' не найдена.");

            // Собираем все файлы с нужными расширениями
            var supportedExtensions = new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };
            var files = Directory.GetFiles(inputFolder, "*.*", SearchOption.TopDirectoryOnly)
                .Where(f => supportedExtensions.Contains(Path.GetExtension(f).ToLower()))
                .Select(f => new ImageFile(f))
                .ToList();

            if (files.Count == 0)
                throw new InvalidOperationException($"Нет файлов с поддерживаемыми расширениями в '{inputFolder}'.");

            Console.WriteLine($"Найдено {files.Count} изображений. Разделяем на {_partsCount} частей.");

            // Разбиваем на части
            var chunks = SplitIntoChunks(files, _partsCount);

            // Создаём выходную папку
            Directory.CreateDirectory(outputFolder);

            // Запускаем задачи для каждой части
            var tasks = new List<Task<(int success, int errors)>>();
            for (int i = 0; i < chunks.Count; i++)
            {
                int chunkId = i + 1;
                var chunk = chunks[i];
                var chunkProcessor = new ChunkProcessor(_imageProcessor, chunkId);
                tasks.Add(Task.Run(() => chunkProcessor.ProcessAsync(chunk, outputFolder, cancellationToken)));
            }

            // Ожидаем завершения всех задач
            var results = await Task.WhenAll(tasks);

            // Подсчитываем итоги
            int totalSuccess = results.Sum(r => r.success);
            int totalErrors = results.Sum(r => r.errors);
            return (totalSuccess, totalErrors);
        }

        private List<List<ImageFile>> SplitIntoChunks(List<ImageFile> list, int parts)
        {
            var chunks = new List<List<ImageFile>>();
            int chunkSize = (int)Math.Ceiling((double)list.Count / parts);
            for (int i = 0; i < list.Count; i += chunkSize)
            {
                chunks.Add(list.Skip(i).Take(chunkSize).ToList());
            }
            return chunks;
        }
    }
}
