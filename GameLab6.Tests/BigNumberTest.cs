using System;
using GameLab2;
using NUnit.Framework;

namespace GameLab6.Tests
{
    // Задание №3. Тесты для BigNumber из Лабы 2.
    // Результаты сравниваются через ToString(), потому что у BigNumber нет своего Equals.
    [TestFixture]
    public class BigNumberTest
    {
        // ---------- Сложение ----------

        [TestCase("2", "3", "5")]
        [TestCase("0", "0", "0")]
        [TestCase("999", "1", "1000")]                              // перенос в новый разряд
        [TestCase("3712117", "15512900", "19225017")]               // перенос через два разряда
        [TestCase("999999999", "1", "1000000000")]                  // перенос через все разряды
        [TestCase("1000000000", "999999999", "1999999999")]         // числа разной длины
        public void AddTest(string a, string b, string expected)
        {
            var result = new BigNumber(a) + new BigNumber(b);
            Assert.AreEqual(expected, result.ToString());
        }

        // ---------- Вычитание ----------

        [TestCase("5", "3", "2")]
        [TestCase("1234", "1234", "0")]                             // одинаковые числа
        [TestCase("3712117", "1911900", "1800217")]                 // заём через два разряда подряд
        [TestCase("1000000", "1", "999999")]                        // заём через все разряды
        public void SubTest(string a, string b, string expected)
        {
            var result = new BigNumber(a) - new BigNumber(b);
            Assert.AreEqual(expected, result.ToString());
        }

        // В Лабе 2 отрицательный результат запрещён: вместо него выбрасывается исключение.
        [TestCase("3", "5")]
        [TestCase("999", "1000")]
        public void SubTest_ThrowsOnNegativeResult(string a, string b)
        {
            var n1 = new BigNumber(a);
            var n2 = new BigNumber(b);
            var exception = Assert.Throws<InvalidOperationException>(() => { var r = n1 - n2; });
            Assert.That(exception!.Message, Is.EqualTo("Результат вычитания не может быть отрицательным."));
        }

        // ---------- Умножение (второй множитель в Лабе 2 имеет тип double) ----------

        [TestCase("7135654", 23, "164120042")]                      // перенос через все разряды
        [TestCase("999", 999, "998001")]                            // перенос в новый разряд
        [TestCase("123456789", 1, "123456789")]
        [TestCase("123456789", 0, "0")]
        [TestCase("1001", 0.5, "500")]                              // дробная часть отбрасывается
        public void MulTest(string a, double b, string expected)
        {
            var result = new BigNumber(a) * b;
            Assert.AreEqual(expected, result.ToString());
        }

        [Test]
        public void MulTest_ThrowsOnNegativeMultiplier()
        {
            var n = new BigNumber("10");
            var exception = Assert.Throws<ArgumentException>(() => { var r = n * -2; });
            Assert.That(exception!.Message, Is.EqualTo("Множитель не должен быть отрицательным."));
        }

        // ---------- Деление ----------

        [TestCase("10014217", 3, "3338072")]                        // остаток переходит между разрядами
        [TestCase("1000000", 1000, "1000")]                         // делится нацело
        [TestCase("100", 3, "33")]                                  // последний остаток отбрасывается
        [TestCase("5", 10, "0")]                                    // делимое меньше делителя
        public void DivTest(string a, double b, string expected)
        {
            var result = new BigNumber(a) / b;
            Assert.AreEqual(expected, result.ToString());
        }

        [TestCase(0)]
        [TestCase(-3)]
        public void DivTest_ThrowsOnBadDivisor(double b)
        {
            var n = new BigNumber("10");
            var exception = Assert.Throws<DivideByZeroException>(() => { var r = n / b; });
            Assert.That(exception!.Message, Is.EqualTo("Деление на ноль или отрицательное число."));
        }

        // ---------- Создание числа и сравнение ----------

        [TestCase("000123", "123")]
        [TestCase("1 000 000", "1000000")]
        [TestCase("", "0")]
        public void ConstructorTest(string text, string expected)
        {
            Assert.AreEqual(expected, new BigNumber(text).ToString());
        }

        [TestCase("12a")]
        [TestCase("-5")]
        public void ConstructorTest_ThrowsOnWrongText(string text)
        {
            var exception = Assert.Throws<ArgumentException>(() => new BigNumber(text));
            Assert.That(exception!.Message, Is.EqualTo("Строка должна содержать только цифры."));
        }

        // Показывает, почему нельзя сравнивать объекты напрямую:
        // числа одинаковые, но это два разных объекта в памяти.
        [Test]
        public void EqualNumbers_AreDifferentObjects()
        {
            var n1 = new BigNumber("1000000000");
            var n2 = new BigNumber("1000000000");

            Assert.AreNotEqual(n1, n2);
            Assert.AreEqual(n1.ToString(), n2.ToString());
        }
    }
}
