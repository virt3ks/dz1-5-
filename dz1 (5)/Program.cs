using System;
using System.Threading;

class Program
{
    static Mutex mutex = new Mutex();

    static void Main()
    {
        mutex.WaitOne();

        Thread t1 = new Thread(() =>
        {
            for (int i = 0; i <= 20; i++)
            {
                Console.WriteLine($"Перший потік: {i}");
                Thread.Sleep(100);
            }
            mutex.ReleaseMutex(); 
        });

        Thread t2 = new Thread(() =>
        {
            mutex.WaitOne();
            for (int i = 10; i >= 0; i--)
            {
                Console.WriteLine($"Другий потік: {i}");
                Thread.Sleep(150);
            }
        });

        t1.Start();
        t2.Start();

        t1.Join();
        t2.Join();

        Console.WriteLine("Обидва потоки завершили роботу.");
    }
}
