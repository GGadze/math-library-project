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
            double a = 1, b = -3, c = 4, z = 5;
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

            Console.WriteLine("\n--- Новые методы ---");

            // 1. Площадь круга
            double radius = 3;
            double area = Calculator.CircleArea(radius);
            Console.WriteLine($"Площадь круга с радиусом {radius} = {area:F2}");

            // 2. Конвертация температур
            double tempC = 25;
            double tempF = Calculator.CelsiusToFahrenheit(tempC);
            Console.WriteLine($"{tempC}°C = {tempF:F2}°F");

            tempF = 77;
            tempC = Calculator.FahrenheitToCelsius(tempF);
            Console.WriteLine($"{tempF}°F = {tempC:F2}°C");

            // 3. Расчет гипотенузы
            double side1 = 3, side2 = 4;
            double hypotenuse = Calculator.Hypotenuse(side1, side2);
            Console.WriteLine($"Гипотенуза треугольника со сторонами {side1} и {side2} = {hypotenuse:F2}");
        }
    }
}