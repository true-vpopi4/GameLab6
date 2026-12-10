using System;

namespace GameLab6
{
    // Задание №1. Обо всех ошибках функции сообщают одинаково: через ArgumentException.
    public class MathFunctions
    {
        private const double CmInInch = 2.54;

        // Дюймы в сантиметры. Длина не может быть отрицательной.
        public double inchesToCm(double inches)
        {
            if (!double.IsFinite(inches))
            {
                throw new ArgumentException("Длина должна быть обычным числом");
            }

            if (inches < 0)
            {
                throw new ArgumentException("Длина не может быть отрицательной");
            }

            return inches * CmInInch;
        }

        // Проверка на чётность. Любое целое число подходит, поэтому ошибочных данных здесь нет.
        public bool isEven(int n)
        {
            return n % 2 == 0;
        }

        // Наибольшее значение в массиве целых чисел.
        public int maxValue(int[]? numbers)
        {
            if (numbers == null || numbers.Length == 0)
            {
                throw new ArgumentException("Массив не должен быть пустым");
            }

            int max = numbers[0];

            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] > max)
                {
                    max = numbers[i];
                }
            }

            return max;
        }

        // Остаток от деления a на b.
        public int mod(int a, int b)
        {
            if (b <= 0)
            {
                throw new ArgumentException("Делитель должен быть положительным числом");
            }

            return a % b;
        }
    }
}
