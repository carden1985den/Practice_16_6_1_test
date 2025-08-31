using NUnit.Framework.Legacy;
using Practices;

namespace Practice_16_6_1_test
{
    public class CalculatorTest
    {
        Calculator calc = new Calculator();

        [Test]
        public void AdditionalMustReturnCorrectValue()
        {
            Assert.That(calc.Additional(5, 5), Is.EqualTo(10));
        }

        [Test]
        public void SubtractionMustReturnCorrectValue()
        {
            Assert.That(calc.Subtraction(10, 5), Is.EqualTo(5));
        }

        [Test]
        public void MiltiplicationMustReturnCorrectValue()
        {
            Assert.That(calc.Miltiplication(2, 5), Is.EqualTo(10));
        }


        [Test]
        public void DivisionMustReturnCorrectValue()
        {
            Assert.That(calc.Division(10, 2), Is.EqualTo(5));
        }

        [Test]
        public void DivisionByZeroMustReturnException()
        {
            Assert.Throws<MyException>(() => calc.Division(10, 0));
        }
    }
}