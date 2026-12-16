using System;

namespace GameLab6
{
    public class MathFunctions
    {
        private const double CmInInch = 2.54;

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

        public bool isEven(int n)
        {
            return n % 2 == 0;
        }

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
