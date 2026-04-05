using System;
using System.Threading;
using System.Threading.Tasks;

namespace sharp_lessons9
{
    public class BonusAccount
    {
        private int _unsafeBalance = 0;
        private int _safeBalance = 0;
        private int _lockBalance = 0;
        private readonly object _lockObj = new object();
        public static int ExpectedBalance => 100 * 1000;

        public async Task<int> RunUnsafeAsync()
        {
            _unsafeBalance = 0;

            var tasks = new Task[100];
            for (int i = 0; i < 100; i++)
            {
                tasks[i] = Task.Run(() =>
                {
                    for (int j = 0; j < 1000; j++)
                    {
                        _unsafeBalance++;
                    }
                });
            }

            await Task.WhenAll(tasks);
            return _unsafeBalance;
        }

        public async Task<int> RunInterlockedAsync()
        {
            _safeBalance = 0;

            var tasks = new Task[100];
            for (int i = 0; i < 100; i++)
            {
                tasks[i] = Task.Run(() =>
                {
                    for (int j = 0; j < 1000; j++)
                    {
                        Interlocked.Increment(ref _safeBalance);
                    }
                });
            }

            await Task.WhenAll(tasks);
            return _safeBalance;
        }

        public async Task<int> RunLockAsync()
        {
            _lockBalance = 0;

            var tasks = new Task[100];
            for (int i = 0; i < 100; i++)
            {
                tasks[i] = Task.Run(() =>
                {
                    for (int j = 0; j < 1000; j++)
                    {
                        lock (_lockObj)
                        {
                            _lockBalance++;
                        }
                    }
                });
            }

            await Task.WhenAll(tasks);
            return _lockBalance;
        }
    }
}
