using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace sharp_lessons9
{
    public class TransactionLogger
    {
        public int LogCount => _logQueue.Count;
        private readonly ConcurrentQueue<string> _logQueue = new ConcurrentQueue<string>();

        public async Task RunTradersAsync(int traderCount = 10, int transactionsPerTrader = 50)
        {
            var tasks = new Task[traderCount];

            for (int i = 0; i < traderCount; i++)
            {
                int traderId = i + 1;
                tasks[i] = Task.Run(() =>
                {
                    var rng = new Random(traderId * 31);
                    for (int j = 1; j <= transactionsPerTrader; j++)
                    {
                        decimal amount = Math.Round((decimal)(rng.NextDouble() * 1000), 2);
                        string direction = rng.Next(2) == 0 ? "BUY " : "SELL";
                        string symbol = direction == "BUY " ? "BTC/USDT" : "ETH/USDT";

                        string log = $"[{DateTime.UtcNow:HH:mm:ss.fff}] " +
                                     $"Trader-{traderId:D2} | {direction} {symbol} | " +
                                     $"Amount: {amount,9:F2} USDT | TX-{traderId:D2}-{j:D3}";

                        _logQueue.Enqueue(log);
                    }
                });
            }

            await Task.WhenAll(tasks);
        }

        public IReadOnlyList<string> GetLogs()
        {
            return _logQueue.ToArray();
        }
    }
}