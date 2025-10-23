using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MathLibrary;
namespace MathLibrary.Client
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Демонстрация работы MathLibrary.dll ===\n");
            double a = 1, b = -3, c = 2, z = -5;
            Console.WriteLine($"Сложение: {a} + {b} = {Calculator.Add(a, b)}");
            try
            {
                Calculator.Divide(a, 0);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.WriteLine("\n--- Проверка чисел на простоту ---");
            int[] numbersToCheck = { 1, 5, 9, 11, 23, 49, 93 };
            foreach (int num in numbersToCheck)
            {
                bool isPrime = Calculator.IsPrime(num);
                Console.WriteLine($"Число {num} является простым? -> {isPrime}");
            }
            Console.WriteLine($"Вычитание: {a} - {b} = {Calculator.Subtract(a, b)}");
            Console.WriteLine($"Умножение: {a} * {b} = {Calculator.Multiply(a, b)}");
            Console.WriteLine($"Возведение в степень: {a} ^ {b} = {Calculator.Power(a, b)}");
            Console.WriteLine($"Факториал: {z} ! = {Calculator.Factorial(z)}");
            Console.WriteLine($"Квадратное уравнение: {a}x^2 + {b}x + {c} = 0\n{Calculator.SolveQuadratic(a, b, c, out double? x1, out double? x2)}");
        }
    }
}