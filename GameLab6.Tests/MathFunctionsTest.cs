using System;
using NUnit.Framework;

namespace GameLab6.Tests
{

    [TestFixture]
    public class InchesToCmTest
    {
        [TestCase(1, 2.54)]
        [TestCase(10, 25.4)]
        [TestCase(0.5, 1.27)]
        [TestCase(0, 0)]        
        public void InchesToCm_NormalCase(double inches, double expected)
        {
            var math = new MathFunctions();
            Assert.AreEqual(expected, math.inchesToCm(inches), 0.0001);
        }

        [TestCase(-1)]
        [TestCase(-0.001)]    
        public void InchesToCm_ThrowsOnNegative(double inches)
        {
            var math = new MathFunctions();
            var exception = Assert.Throws<ArgumentException>(() => math.inchesToCm(inches));
            Assert.That(exception!.Message, Is.EqualTo("Длина не может быть отрицательной"));
        }

        [TestCase(double.NaN)]
        [TestCase(double.PositiveInfinity)]
        [TestCase(double.NegativeInfinity)]
        public void InchesToCm_ThrowsOnNotANumber(double inches)
        {
            var math = new MathFunctions();
            var exception = Assert.Throws<ArgumentException>(() => math.inchesToCm(inches));
            Assert.That(exception!.Message, Is.EqualTo("Длина должна быть обычным числом"));
        }
    }

    [TestFixture]
    public class IsEvenTest
    {
        [TestCase(4)]
        [TestCase(0)]
        [TestCase(-2)]
        [TestCase(int.MinValue)]
        public void IsEven_EvenNumbers(int n)
        {
            var math = new MathFunctions();
            Assert.IsTrue(math.isEven(n));
        }

        [TestCase(3)]
        [TestCase(1)]
        [TestCase(-7)]
        [TestCase(int.MaxValue)]
        public void IsEven_OddNumbers(int n)
        {
            var math = new MathFunctions();
            Assert.IsFalse(math.isEven(n));
        }
    }

    [TestFixture]
    public class MaxValueTest
    {
        [TestCase(new int[] { 9, 3, 5 }, 9)]       
        [TestCase(new int[] { 3, 9, 5 }, 9)]        
        [TestCase(new int[] { 3, 5, 9 }, 9)]       
        [TestCase(new int[] { -8, -3, -5 }, -3)]    
        [TestCase(new int[] { 4, 4, 4 }, 4)]    
        [TestCase(new int[] { 7 }, 7)]             
        public void MaxValue_NormalCase(int[] numbers, int expected)
        {
            var math = new MathFunctions();
            Assert.AreEqual(expected, math.maxValue(numbers));
        }

        [TestCase(new int[] { })]
        [TestCase(null)]
        public void MaxValue_ThrowsOnEmptyArray(int[]? numbers)
        {
            var math = new MathFunctions();
            var exception = Assert.Throws<ArgumentException>(() => math.maxValue(numbers));
            Assert.That(exception!.Message, Is.EqualTo("Массив не должен быть пустым"));
        }
    }

    [TestFixture]
    public class ModTest
    {
        [TestCase(10, 3, 1)]    
        [TestCase(2, 5, 2)]     
        [TestCase(7, 7, 0)]     
        [TestCase(0, 4, 0)]
        [TestCase(9, 1, 0)]     
        [TestCase(-7, 3, -1)]   
        public void Mod_NormalCase(int a, int b, int expected)
        {
            var math = new MathFunctions();
            Assert.AreEqual(expected, math.mod(a, b));
        }

        [TestCase(10, 0)]
        [TestCase(10, -3)]
        public void Mod_ThrowsOnBadDivisor(int a, int b)
        {
            var math = new MathFunctions();
            var exception = Assert.Throws<ArgumentException>(() => math.mod(a, b));
            Assert.That(exception!.Message, Is.EqualTo("Делитель должен быть положительным числом"));
        }

        [Test]
        public void Mod_DoesNotThrowOnPositiveDivisor()
        {
            var math = new MathFunctions();
            Assert.DoesNotThrow(() => math.mod(10, 3));
        }
    }
}
