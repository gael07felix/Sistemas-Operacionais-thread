using System;
using System.Diagnostics;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("===== EXECUÇÃO COM 1 THREAD =====\n");

        Stopwatch cronometro1 = Stopwatch.StartNew();

        Processar(1, 100, "Thread Única");

        cronometro1.Stop();
        Console.WriteLine($"\nTempo (1 thread): {cronometro1.ElapsedMilliseconds} ms\n");


        Console.WriteLine("\n===== EXECUÇÃO COM 3 THREADS =====\n");

        Stopwatch cronometro2 = Stopwatch.StartNew();

        Thread t1 = new Thread(() => Processar(1, 33, "Thread 1"));
        Thread t2 = new Thread(() => Processar(34, 66, "Thread 2"));
        Thread t3 = new Thread(() => Processar(67, 100, "Thread 3"));

        t1.Start();
        t2.Start();
        t3.Start();

        t1.Join();
        t2.Join();
        t3.Join();

        cronometro2.Stop();
        Console.WriteLine($"\nTempo (3 threads): {cronometro2.ElapsedMilliseconds} ms\n");

        Console.ReadLine();
    }

    static void Processar(int inicio, int fim, string nomeThread)
    {
        Console.WriteLine($"{nomeThread} iniciando...");

        for (int i = inicio; i <= fim; i++)
        {
            // Simulando processamento pesado
            double resultado = Math.Sqrt(i) * Math.Pow(i, 2);

            Console.WriteLine($"{nomeThread} processando número {i}");
            Thread.Sleep(50);
        }

        Console.WriteLine($"{nomeThread} finalizada.");
    }
}