using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace sharp_lessons9
{
    public class ApiRateLimiter
    {
        private readonly int _maxConcurrent;
        private readonly SemaphoreSlim _semaphore;
        public ApiRateLimiter(int maxConcurrent = 3)
        {
            _maxConcurrent = maxConcurrent;
            _semaphore = new SemaphoreSlim(maxConcurrent, maxConcurrent);
        }

        public async Task FetchAllRatesAsync(IEnumerable<string> apiEndpoints)
        {
            var tasks = new List<Task>();
            int requestId = 0;

            foreach (string endpoint in apiEndpoints)
            {
                int id = ++requestId;
                string ep = endpoint;

                tasks.Add(Task.Run(async () =>
                {
                    await _semaphore.WaitAsync();
                    try
                    {
                        Console.WriteLine($"  → [{DateTime.Now:HH:mm:ss.fff}] " +
                                          $"Підключення #{id:D2} до {ep} " +
                                          $"(активних: {_maxConcurrent - _semaphore.CurrentCount})");

                        int delay = new Random(id * 17).Next(500, 1500);
                        await Task.Delay(delay);

                        Console.WriteLine($"  ← [{DateTime.Now:HH:mm:ss.fff}] " +
                                          $"Відповідь #{id:D2} від {ep} " +
                                          $"отримано за {delay} мс");
                    }
                    finally
                    {
                        _semaphore.Release();
                    }
                }));
            }

            await Task.WhenAll(tasks);
        }
        public static IEnumerable<string> GetSampleEndpoints(int count = 10)
        {
            string[] exchanges = { "Binance", "Kraken", "Coinbase", "Bybit", "OKX",
                                   "Huobi",   "Bitfinex", "Gemini", "KuCoin", "Gate.io" };
            for (int i = 0; i < Math.Min(count, exchanges.Length); i++)
                yield return $"api.{exchanges[i].ToLower()}.com/v1/ticker";
        }
    }
}
