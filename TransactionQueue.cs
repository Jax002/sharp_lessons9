using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace sharp_lessons9
{
    public record Transaction(int Id, string Symbol, decimal Amount, string Type, DateTime CreatedAt);

    public class TransactionQueue
    {
        private readonly BlockingCollection<Transaction> _queue;

        private int _producedCount;
        private int _consumedCount;

        public TransactionQueue(int boundedCapacity = 50)
        {
            _queue = new BlockingCollection<Transaction>(boundedCapacity);
        }
        public Task StartProducerAsync(int totalTransactions, CancellationToken ct)
        {
            return Task.Run(() =>
            {
                var rng = new Random(42);
                string[] symbols = { "BTC/USDT", "ETH/USDT", "SOL/USDT", "BNB/USDT", "XRP/USDT" };
                string[] types = { "BUY", "SELL" };

                for (int i = 1; i <= totalTransactions && !ct.IsCancellationRequested; i++)
                {
                    var tx = new Transaction(
                        Id: i,
                        Symbol: symbols[rng.Next(symbols.Length)],
                        Amount: Math.Round((decimal)(rng.NextDouble() * 5000 + 10), 2),
                        Type: types[rng.Next(types.Length)],
                        CreatedAt: DateTime.UtcNow
                    );

                    _queue.Add(tx, ct);
                    Interlocked.Increment(ref _producedCount);

                    Console.WriteLine($"  [Producer] ✚ TX-{tx.Id:D4} | {tx.Type,-4} " +
                                      $"{tx.Symbol} | {tx.Amount,9:F2} USDT | " +
                                      $"У черзі: {_queue.Count}");

                    Thread.Sleep(rng.Next(30, 120));
                }

                _queue.CompleteAdding();
                Console.WriteLine("  [Producer]  Генерацію завершено.");
            }, ct);
        }
        public Task StartConsumerAsync(CancellationToken ct)
        {
            return Task.Run(() =>
            {
                foreach (Transaction tx in _queue.GetConsumingEnumerable(ct))
                {
                    // Імітація обробки транзакції
                    Thread.Sleep(50);

                    Interlocked.Increment(ref _consumedCount);
                    Console.WriteLine($"  [Consumer]  TX-{tx.Id:D4} оброблено | " +
                                      $"{tx.Type,-4} {tx.Symbol} | {tx.Amount,9:F2} USDT | " +
                                      $"Оброблено: {_consumedCount}");
                }

                Console.WriteLine("  [Consumer]  Всі транзакції оброблено.");
            }, ct);
        }

        public async Task RunAsync(int totalTransactions = 20)
        {
            using var cts = new CancellationTokenSource();

            var producer = StartProducerAsync(totalTransactions, cts.Token);
            var consumer = StartConsumerAsync(cts.Token);

            await Task.WhenAll(producer, consumer);

            Console.WriteLine($"\n  Згенеровано: {_producedCount} | " +
                              $"Оброблено: {_consumedCount}");
        }
    }
}