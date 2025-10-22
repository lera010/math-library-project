# testPZ1_MathLibrary - Библиотека математических функций

Простая и удобная библиотека для выполнения основных математических операций, написанная на C#.

## Описание

Библиотека предоставляет набор статических методов для выполнения различных математических операций, от базовой арифметики до более сложных вычислений.

## Функциональность

### Базовые арифметические операции
- **Add(a, b)** - сложение двух чисел
- **Subtract(a, b)** - вычитание второго числа из первого
- **Multiply(a, b)** - умножение двух чисел
- **Divide(a, b)** - деление первого числа на второе (с проверкой деления на ноль)

### Продвинутые математические функции
- **IsPrime(num)** - проверка числа на простоту
- **Power(num, power)** - возведение числа в степень
- **Factorial(n)** - вычисление факториала числа (с проверкой на неотрицательность)
- **SolveQuadratic(a, b, c)** - решение квадратного уравнения

## Установка

### Требования
- .NET 6.0 или выше

### Использование
1. Добавьте файл с классом `Calculator` в ваш проект
2. Используйте пространство имен `CleanMathLibrary` (или измените на нужное)
3. Вызывайте статические методы класса `Calculator`

## Примеры использования


using testPZ1_MathLibrary;

// Базовые операции
double sum = Calculator.Add(5, 3);        // 8
double difference = Calculator.Subtract(10, 4); // 6
double product = Calculator.Multiply(3, 7);     // 21
double quotient = Calculator.Divide(15, 3);     // 5

// Проверка простых чисел
bool isPrime = Calculator.IsPrime(17);    // true
bool isNotPrime = Calculator.IsPrime(15); // false

// Возведение в степень
double power = Calculator.Power(2, 3);    // 8

// Факториал
int factorial = Calculator.Factorial(5);  // 120

// Решение квадратного уравнения
double? x1, x2;
bool hasRoots = Calculator.SolveQuadratic(1, -3, 2, out x1, out x2);
// x1 = 2, x2 = 1, hasRoots = true