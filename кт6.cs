using System;
unsafe class Program /*без unsafe выводит ошибку на строках 10-13, а с ним Program не хочет*/
{
    static void Main()
    {
        int[] numbers = { 1, 2, 3, 4, 5 };
        Console.Write("До: ");
        for (int i = 0; i < numbers.Length; i++) Console.Write(numbers[i] + " ");
        Console.WriteLine();
        fixed (int* p = numbers)
        {
            for (int i = 0; i < 5; i++) *(p + i) += 10;
        }
        Console.Write("После: ");
        for (int i = 0; i < numbers.Length; i++) Console.Write(numbers[i] + " ");
        Console.WriteLine();


        int x = 50;
        int* z = &x;
        int** pp = &z;
        Console.WriteLine("Адрес x: " + (ulong)&x);
        Console.WriteLine("Адрес p: " + (ulong)z);
        Console.WriteLine("Значение x до: " + x);
        **pp = 999;
        Console.WriteLine("Значение x после изменения через **pp: " + x);
    }
} 