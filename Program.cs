using System;

class Program
{
    // Верните сумму 1 + 2 + ... + n
    static int Sum(int n)
    {
        // TODO: напишите решение здесь
        return n * (n + 1) / 2;
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Check(3, 6);
        Check(5, 15);
        Check(1, 1);
        Check(10, 55);
        Check(100, 5050);
    }

    static void Check(int n, int expected)
    {
        int result = Sum(n);
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"n = {n}: получено {result}, ожидалось {expected} - {status}");
    }
}
