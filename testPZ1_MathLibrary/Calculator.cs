using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace testPZ1_MathLibrary
{
    public class Calculator
    {
        /// <summary>
        /// Складывает первое и второе число.
        /// </summary>
        public static double Add(double a, double b)
        { // Добавил проверку на валидность чисел
            if (double.IsNaN(a) || double.IsNaN(b))
                throw new ArgumentException("Числа не могут быть NaN");

            return a + b;
        }

        /// <summary>
        /// Вычитает из первого числа второе.
        /// </summary>
        public static double Subtract(double a, double b)
        { // Добавил проверку на валидность чисел
            if (double.IsNaN(a) || double.IsNaN(b))
                throw new ArgumentException("Числа не могут быть NaN");

            return a - b;
        }

        /// <summary>
        /// Умножает первое число на второе.
        /// </summary>
        public static double Multiply(double a, double b)
        { // Добавил проверку на валидность чисел
            if (double.IsNaN(a) || double.IsNaN(b))
                throw new ArgumentException("Числа не могут быть NaN");

            return a * b;
        }

        /// <summary>
        /// Делит первое число на второе.
        //Добавлено исклюяение
        /// </summary>
        public static double Divide(double a, double b)
        {
            if (b == 0)
                throw new DivideByZeroException("Деление на ноль недопустимо.");
            return a / b;
        }


        /// <summary>
        /// Проверяет является ли число простым
        //Оптимизировано
        /// </summary>
        public static bool IsPrime(int num)
        {
            if (num <= 1) return false;
            if (num == 2) return true;
            if (num % 2 == 0) return false;

            var boundary = (int)Math.Sqrt(num);

            for (int i = 3; i <= boundary; i += 2)
                if (num % i == 0)
                    return false;

            return true;
        }

        /// <summary>
        /// Возведение число num в степень power.
        //Оптимизировано
        /// </summary>
        public static double Power(double num, double power)
        {
            return Math.Pow(num, power);
        }

        /// <summary>
        /// Вычисляет факториал числа (с проверкой на неотрицательность аргумента).
        //Оптимизировано
        /// </summary>
        public static int Factorial(int n)
        {
            if (n < 0)
                throw new ArgumentException("Факториал определен только для неотрицательных чисел.");
            if (n == 0 || n == 1)
                return 1;

            int result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }


        /// <summary>
        /// Решает квадратное уравнение. Метод возвращает bool (имеет ли уравнение действительные корни), а корни возвращает через out-параметры.
        //Оптимизировано
        /// </summary>
        public static bool SolveQuadratic(double a, double b, double c, out double? x1, out double? x2)
        {
            x1 = null;
            x2 = null;

            if (a == 0)
            {
                // Это линейное уравнение, а не квадатное
                if (b != 0)
                {
                    x1 = -c / b;
                    return true;
                }
                return false;
            }

            double discriminant = b * b - 4 * a * c;

            if (discriminant < 0)
            {
                return false; // Нет действительных корней
            }
            else if (discriminant == 0)
            {
                x1 = -b / (2 * a);
                x2 = x1;
                return true;
            }
            else
            {
                x1 = (-b + Math.Sqrt(discriminant)) / (2 * a);
                x2 = (-b - Math.Sqrt(discriminant)) / (2 * a);
                return true;
            }
        }
    }
}
