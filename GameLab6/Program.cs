using System;
using System.Text;
using GameLab2;

namespace GameLab6
{
    // Небольшая демонстрация. Настоящая проверка кода находится в проекте GameLab6.Tests.
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            MathFunctions math = new MathFunctions();

            Console.WriteLine($"10 дюймов = {math.inchesToCm(10)} см");
            Console.WriteLine($"Число 4 чётное: {math.isEven(4)}");
            Console.WriteLine($"Максимум из 3, 9, 5: {math.maxValue(new int[] { 3, 9, 5 })}");
            Console.WriteLine($"Остаток 10 / 3: {math.mod(10, 3)}");
            Console.WriteLine($"1000000000 + 999999999 = {new BigNumber("1000000000") + new BigNumber("999999999")}");

            try
            {
                math.mod(10, 0);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка при делении на 0: {ex.Message}");
            }
        }
    }
}
