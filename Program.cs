using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int number = int.Parse(Console.ReadLine()); // считываем число, введенное пользователем

        if (number % 2 == 0) // число делится на 2 без остатка (0), значит оно четное
        {
            Console.WriteLine($"{number} - четное");
        }
        else // иначе число нечетное, то есть не делится на 2 без остатка
        {
            Console.WriteLine($"{number} - нечетное");
        }
    }
}