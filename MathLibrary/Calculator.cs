using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathLibrary
{
    public class Calculator
    {
        public static double Add(double a, double b) //сложение
        {
            double c = a+b;
            return c;
        }
        public static double Subtract(double a, double b) //вычитание
        {
            double c = a - b;
            return c;
        }
        public static double Multiply(double a, double b) //умножение
        {
            double c = a * b;
            return c;
        }
        public static double Divide(double a, double b) //деление
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Делить на ноль нельзя");
            }
            else {
                double c = a / b;
                return c;
            }
        }
        public static double Power(double a, double b) //возведение в степень
        {
            double c = Math.Pow(a,b);
            return c;
        }
        public static long Factorial(double a) //вычисление факториала
        {
            try
            {
                if (a == 0 || a == 1)
                {
                    return 1;
                }
                else if (a < 0)
                {
                    throw new DivideByZeroException("Число не может быть отрицательным");
                }
                else if ((long)a / a != 1)
                {
                    throw new Exception("Число должно быть целым");
                }
                else
                {
                    long c = 1;
                    for (int i = 2; i <= a; i++)
                    {
                        c *= i;
                    }
                    return c;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка: {ex.Message}");
                return 0;
            }
        }

        public static string SolveQuadratic(double a, double b, double c, out double? x1, out double? x2) //решение квадратного уравнение
        {
            x1 = null;
            x2 = null;

            if (a == 0)
            {
                if (b == 0) 
                {
                    if (c == 0)
                        return "x - любое число";
                    else
                        return "Нет решения!";
                }
                x1 = -c / b;
                return $"x = {x1}";
            }
            double discriminant = b * b - 4 * a * c;
            if (discriminant < 0) {return "Нет решения!"; }

            if (discriminant == 0)
            {
                x1 = -b / (2 * a);
                x2 = x1;
                return $"x = {x1}";
            }
            else
            {
                double sqrtD = Math.Sqrt(discriminant);
                x1 = (-b - sqrtD) / (2 * a);
                x2 = (-b + sqrtD) / (2 * a);
            }
            return  $"x1 = {x1}, x2 = {x2}";
        }
        public static bool IsPrime(int number) //проверка числа на простоту
        {
            if (number <= 1)
                return false;

            for (int i = 2; i < number; i++)
            {
                if (number % i == 0)
                    return false;
            }

            return true;
        }

        // ------------------ Новые методы ------------------

        // 1. Площадь круга
        public static double CircleArea(double radius)
        {
            if (radius < 0)
            {
                Console.WriteLine("Ошибка: радиус не может быть отрицательным");
                return 0;
            }
            return Math.PI * radius * radius;
        }

        // 2. Конвертация температур
        public static double CelsiusToFahrenheit(double celsius) => (celsius * 9 / 5) + 32;
        public static double FahrenheitToCelsius(double fahrenheit) => (fahrenheit - 32) * 5 / 9;

        // 3. Расчет гипотенузы
        public static double Hypotenuse(double a, double b)
        {
            if (a < 0 || b < 0)
            {
                Console.WriteLine("Ошибка: стороны треугольника не могут быть отрицательными");
                return 0;
            }
            return Math.Sqrt(a * a + b * b);
        }

    }
}
