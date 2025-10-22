using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using testPZ1_MathLibrary;

namespace TestConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Демонстрация работы MathLibrary.dll ===\n");

            // Тестирование базовых арифметических операций
            Console.WriteLine("=== Базовые арифметические операции ===");
            double x = 10, y = 4;
            Console.WriteLine($"Сложение: {x} + {y} = {Calculator.Add(x, y)}");
            Console.WriteLine($"Вычитание: {x} - {y} = {Calculator.Subtract(x, y)}");
            Console.WriteLine($"Умножение: {x} * {y} = {Calculator.Multiply(x, y)}");
            Console.WriteLine($"Деление: {x} / {y} = {Calculator.Divide(x, y)}");

            // Тестирование деления на ноль
            try
            {
                Calculator.Divide(x, 0);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Ошибка деления на ноль: {ex.Message}");
            }

            // Тестирование проверки простых чисел
            Console.WriteLine("\n=== Проверка простых чисел ===");
            int[] testNumbers = { 2, 3, 4, 5, 17, 25, 29, 100 };
            foreach (int num in testNumbers)
            {
                Console.WriteLine($"Число {num} простое: {Calculator.IsPrime(num)}");
            }

            // Тестирование возведения в степень
            Console.WriteLine("\n=== Возведение в степень ===");
            Console.WriteLine($"2^3 = {Calculator.Power(2, 3)}");
            Console.WriteLine($"5^2 = {Calculator.Power(5, 2)}");
            Console.WriteLine($"4^0.5 = {Calculator.Power(4, 0.5)}");
            Console.WriteLine($"10^-1 = {Calculator.Power(10, -1)}");

            // Тестирование факториала
            Console.WriteLine("\n=== Вычисление факториала ===");
            int[] factorialTests = { 0, 1, 5, 7 };
            foreach (int n in factorialTests)
            {
                try
                {
                    Console.WriteLine($"{n}! = {Calculator.Factorial(n)}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка при вычислении {n}!: {ex.Message}");
                }
            }

            // Тестирование отрицательного факториала
            try
            {
                Calculator.Factorial(-5);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка при вычислении (-5)!: {ex.Message}");
            }

            // Тестирование решения квадратных уравнений
            Console.WriteLine("\n=== Решение квадратных уравнений ===");
            TestQuadraticEquation(1, -3, 2);   // x² - 3x + 2 = 0, корни: 1, 2
            TestQuadraticEquation(1, -2, 1);   // x² - 2x + 1 = 0, корень: 1
            TestQuadraticEquation(1, 0, 1);    // x² + 1 = 0, нет действительных корней
            TestQuadraticEquation(0, 2, -4);   // 2x - 4 = 0, корень: 2

            Console.WriteLine("\n=== Тестирование завершено ===");
            // Тестирование площади круга
            Console.WriteLine("\n--- Площадь круга ---");
            double[] radii = { 1, 2.5, 5, 10 };
            foreach (double radius in radii)
            {
                try
                {
                    double area = Calculator.CircleArea(radius);
                    Console.WriteLine($"Площадь круга с радиусом {radius} = {area:F2}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }

            // Тестирование отрицательного радиуса
            try
            {
                Calculator.CircleArea(-5);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка с отрицательным радиусом: {ex.Message}");
            }

            // Тестирование конвертации температур
            Console.WriteLine("\n--- Конвертация температур ---");
            double[] celsiusTemps = { -40, 0, 20, 37, 100 };
            foreach (double celsius in celsiusTemps)
            {
                double fahrenheit = Calculator.CelsiusToFahrenheit(celsius);
                Console.WriteLine($"{celsius}°C = {fahrenheit:F1}°F");
            }

            Console.WriteLine();
            double[] fahrenheitTemps = { -40, 32, 68, 98.6, 212 };
            foreach (double fahrenheit in fahrenheitTemps)
            {
                double celsius = Calculator.FahrenheitToCelsius(fahrenheit);
                Console.WriteLine($"{fahrenheit}°F = {celsius:F1}°C");
            }

            // Тестирование гипотенузы
            Console.WriteLine("\n--- Расчет гипотенузы ---");
            double[,] triangles = { { 3, 4, 5 }, { 5, 12, 13 }, { 8, 15, 17 } };
            for (int i = 0; i < triangles.GetLength(0); i++)
            {
                double a = triangles[i, 0];
                double b = triangles[i, 1];
                double expected = triangles[i, 2];
                double hypotenuse = Calculator.Hypotenuse(a, b);
                Console.WriteLine($"Катеты {a} и {b} -> гипотенуза = {hypotenuse:F1} (ожидалось {expected})");
            }

            // Тестирование с дробными числами
            double a2 = 1.5;
            double b2 = 2.5;
            double hyp = Calculator.Hypotenuse(a2, b2);
            Console.WriteLine($"Катеты {a2} и {b2} -> гипотенуза = {hyp:F2}");

            Console.WriteLine("\n=== Тестирование завершено ===");
        }

        static void TestQuadraticEquation(double a, double b, double c)
        {
            try
            {
                double? x1, x2;
                bool hasRealRoots = Calculator.SolveQuadratic(a, b, c, out x1, out x2);

                Console.WriteLine($"Уравнение: {a}x² + {b}x + {c} = 0");
                if (hasRealRoots)
                {
                    if (x1 == x2)
                    {
                        Console.WriteLine($"  Один корень: x = {x1:F2}");
                    }
                    else
                    {
                        Console.WriteLine($"  Два корня: x1 = {x1:F2}, x2 = {x2:F2}");
                    }
                }
                else
                {
                    Console.WriteLine("  Нет действительных корней");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Ошибка: {ex.Message}");
            }
        }

    }
}
