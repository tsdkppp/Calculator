using System;
using NUnit.Framework;
using CalculatorApp;

namespace CalculatorApp.Tests
{
    public class CalculatorTests
    {
        [Test]
        public void Add_TwoPositiveNumbers_ReturnsCorrectSum()
        {
            var calc = new Calculator(3, 4, '+');
            Assert.That(calc.Calculate(), Is.EqualTo(7));
        }

        [Test]
        public void Subtract_TwoPositiveNumbers_ReturnsCorrectDifference()
        {
            var calc = new Calculator(10, 3, '-');
            Assert.That(calc.Calculate(), Is.EqualTo(7));
        }

        [Test]
        public void Multiply_TwoPositiveNumbers_ReturnsCorrectProduct()
        {
            var calc = new Calculator(3, 5, '*');
            Assert.That(calc.Calculate(), Is.EqualTo(15));
        }

        [Test]
        public void Divide_TwoPositiveNumbers_ReturnsCorrectQuotient()
        {
            var calc = new Calculator(21, 3, '/');
            Assert.That(calc.Calculate(), Is.EqualTo(7));
        }

        [Test]
        public void Divide_ByZero_ThrowsDivideByZeroException()
        {
            var calc = new Calculator(10, 0, '/');
            Assert.That(() => calc.Calculate(), Throws.TypeOf<DivideByZeroException>());
        }

        [Test]
        public void InvalidOperation_ThrowsArgumentException()
        {
            var calc = new Calculator(1, 2, '?');
            Assert.That(() => calc.Calculate(), Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void Add_WithZero_ReturnsOriginalNumber()
        {
            var calc = new Calculator(5, 0, '+');
            Assert.That(calc.Calculate(), Is.EqualTo(5));
        }

        [Test]
        public void Subtract_SameNumbers_ReturnsZero()
        {
            var calc = new Calculator(9, 9, '-');
            Assert.That(calc.Calculate(), Is.EqualTo(0));
        }

        [Test]
        public void Divide_NegativeByPositive_ReturnsNegativeResult()
        {
            var calc = new Calculator(-14, 2, '/');
            Assert.That(calc.Calculate(), Is.EqualTo(-7));
        }
    }
}