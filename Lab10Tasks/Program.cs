namespace Lab10Tasks
{
    class Program
    {
        static async Task Main(string[] args)
        {
            string inputFolder = "InputImages";
            string outputFolder = "ProcessedImages";
            int partsCount = 4; // сколько одновременно выполняющихся задач будет запущено.

            try
            {
                // Настраиваем компоненты
                IImageProcessor processor = new ImageProcessor();
                var batchProcessor = new BatchProcessor(processor, partsCount);

                // Механизм отмены (Ctrl+C)
                using var cts = new CancellationTokenSource();
                Console.CancelKeyPress += (sender, e) =>
                {
                    e.Cancel = true;
                    cts.Cancel();
                    Console.WriteLine("\nПолучен сигнал отмены. Завершаем...");
                };

                // Запускаем обработку
                var (totalSuccess, totalErrors) = await batchProcessor.ProcessBatchAsync(inputFolder, outputFolder, cts.Token);

                Console.WriteLine($"\n=== ОБЩИЙ РЕЗУЛЬТАТ ===");
                Console.WriteLine($"Успешно обработано: {totalSuccess}");
                Console.WriteLine($"Ошибок: {totalErrors}");
                Console.WriteLine($"Всего: {totalSuccess + totalErrors}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Критическая ошибка: {ex.Message}");
            }
        }
    }
}

