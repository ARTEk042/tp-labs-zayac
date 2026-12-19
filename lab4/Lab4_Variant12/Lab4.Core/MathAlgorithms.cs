namespace Lab4.Core;

public static class MathAlgorithms
{
    // Лабораторная №1, задание 1. Для long допустимо 0! ... 20!.
    public static long Factorial(int n)
    {
        if (n < 0 || n > 20)
            throw new ArgumentOutOfRangeException(nameof(n), "n должно быть от 0 до 20.");

        long result = 1;
        for (int i = 2; i <= n; i++)
            result *= i;

        return result;
    }

    // Лабораторная №1, задание 2. Возвращает числа Фибоначчи, не превышающие limit.
    public static IReadOnlyList<long> FibonacciUpTo(int limit)
    {
        if (limit < 0)
            throw new ArgumentOutOfRangeException(nameof(limit), "Предел не может быть отрицательным.");

        var result = new List<long>();
        long a = 0;
        long b = 1;

        while (a <= limit)
        {
            result.Add(a);
            long next = a + b;
            a = b;
            b = next;
        }

        return result;
    }

    // Лабораторная №1, вариант 12:
    // A = e^(cos(x)) / (1 + x^2) + arctg(sqrt(x + 2)).
    public static double Variant12(double x)
    {
        if (!double.IsFinite(x) || x < -2)
            throw new ArgumentOutOfRangeException(nameof(x), "Для функции требуется конечное x >= -2.");

        return Math.Exp(Math.Cos(x)) / (1 + x * x)
               + Math.Atan(Math.Sqrt(x + 2));
    }

    // Лабораторная №1, задание 4. Ряд Тейлора для cos(x).
    public static double CosTaylor(double x, double epsilon = 1e-6)
    {
        if (!double.IsFinite(x))
            throw new ArgumentOutOfRangeException(nameof(x), "x должен быть конечным числом.");
        if (!double.IsFinite(epsilon) || epsilon <= 0)
            throw new ArgumentOutOfRangeException(nameof(epsilon), "Точность должна быть положительной.");

        double sum = 1.0;
        double term = 1.0;

        for (int n = 1; n < 10000; n++)
        {
            term *= -x * x / ((2.0 * n - 1) * (2.0 * n));
            sum += term;

            if (Math.Abs(term) <= epsilon)
                return sum;
        }

        throw new ArithmeticException("Не удалось достичь заданной точности.");
    }
}
