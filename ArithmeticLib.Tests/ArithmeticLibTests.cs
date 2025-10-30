using System;
using Xunit;
using ArithmeticLib;

namespace ArithmeticLib.Tests
{
    public class ArithmeticLibTests
    {
        private readonly ArithmeticOperations _ar;

        public ArithmeticLibTests()
        {
            _ar = new ArithmeticOperations();
        }

        [Fact]
        public void SumOfTwoNumbers_ShouldReturnCorrectResult()
        {
            int result = _ar.SumOfTwoNumbers(10, 20);
            Assert.Equal(30, result);
        }

        [Fact]
        public void DifferenceOfTwoNumbers_ShouldReturnCorrectResult()
        {
            int result = _ar.DifferenceOfTwoNumbers(50, 20);
            Assert.Equal(30, result);
        }

        [Fact]
        public void ProductOfTwoNumbers_ShouldReturnCorrectResult()
        {
            int result = _ar.ProductOfTwoNumbers(5, 4);
            Assert.Equal(20, result);
        }

        [Fact]
        public void DivisionOfTwoNumbers_ShouldReturnCorrectResult()
        {
            double result = _ar.DivisionOfTwoNumbers(10, 2);
            Assert.Equal(5.0, result, 2); // precision of 2 decimal places
        }
    }
}
