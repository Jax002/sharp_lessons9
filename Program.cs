using sharp_lessons9;
using System;
using System.Threading.Tasks;

    Console.OutputEncoding = System.Text.Encoding.UTF8;

    Console.WriteLine("CRYPTO EXCHANGE — Багатопотоковий модуль обробки транзакцій");

    Console.WriteLine( "Боротьба із «Race Condition» (BonusAccount)");

    var account = new BonusAccount();
    int expected = BonusAccount.ExpectedBalance;

    Console.WriteLine($"  Очікуваний результат : {expected:N0} грн\n");

    int unsafeResult = await account.RunUnsafeAsync();
    bool unsafeOk = unsafeResult == expected;
    Console.WriteLine($"Без синхронізації  : {unsafeResult,8:N0} грн " +
                        $"[{(unsafeOk ? "ВИПАДКОВО ПРАВИЛЬНО" : "НЕПРАВИЛЬНО — Race Condition!")}]");

    int interlockedResult = await account.RunInterlockedAsync();
    Console.WriteLine($"  Interlocked        : {interlockedResult,8:N0} грн " +
                        $"[{(interlockedResult == expected ? "ПРАВИЛЬНО" : "ПОМИЛКА")}]");

    int lockResult = await account.RunLockAsync();
    Console.WriteLine($"   lock               : {lockResult,8:N0} грн " +
                        $"[{(lockResult == expected ? "ПРАВИЛЬНО" : "ПОМИЛКА")}]");

    Console.WriteLine( "Протоколювання транзакцій (ConcurrentQueue)");

    var logger = new TransactionLogger();
    await logger.RunTradersAsync(traderCount: 5, transactionsPerTrader: 4);

    var logs = logger.GetLogs();
    Console.WriteLine($"\n  Всього записів у черзі: {logs.Count}");
    Console.WriteLine("  Перші 5 записів:");
    for (int i = 0; i < Math.Min(5, logs.Count); i++)
        Console.WriteLine($"    {logs[i]}");

    if (logs.Count > 5)
        Console.WriteLine($"    ... та ще {logs.Count - 5} записів");
    Console.WriteLine("Обмеження одночасних підключень до API (SemaphoreSlim 3)");

    var limiter = new ApiRateLimiter(maxConcurrent: 3);
    var endpoints = ApiRateLimiter.GetSampleEndpoints(10);

    Console.WriteLine("  Надсилаємо запити до 10 бірж (max 3 одночасно)...\n");
    await limiter.FetchAllRatesAsync(endpoints);
    Console.WriteLine("\nВсі запити виконано без перевантаження сервера.");
    Console.WriteLine( "Розумна черга: Виробник — Споживач (BlockingCollection)");

    Console.WriteLine("  Виробник генерує 12 транзакцій, споживач обробляє їх у реальному часі...\n");
    var txQueue = new TransactionQueue(boundedCapacity: 10);
    await txQueue.RunAsync(totalTransactions: 12);

    Console.WriteLine("Всі чотири етапи успішно виконано!");