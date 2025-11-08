
namespace CalculatorApp.Tests
{
    public class CalculatorTests
    {
        private const double Tolerance = 0.0001;

        [Test]
        public void Addition_Works()
        {
            var calc = new Calculator(10, 5, '+');
            Assert.That(calc.Calculate(), Is.EqualTo(15.0).Within(Tolerance));
        }

        [Test]
        public void Subtraction_Works()
        {
            var calc = new Calculator(10, 5, '-');
            Assert.That(calc.Calculate(), Is.EqualTo(5.0).Within(Tolerance));
        }

        [Test]
        public void Multiplication_Works()
        {
            var calc = new Calculator(10, 5, '*');
            Assert.That(calc.Calculate(), Is.EqualTo(50.0).Within(Tolerance));
        }

        [Test]
        public void Division_Works()
        {
            var calc = new Calculator(10, 4, '/');
            Assert.That(calc.Calculate(), Is.EqualTo(2.5).Within(Tolerance));
        }

        [Test]
        public void DivisionByZero_Throws()
        {
            var calc = new Calculator(10, 0, '/');
            Assert.Throws<DivideByZeroException>(() => calc.Calculate());
        }

        [Test]
        public void UnsupportedOperation_Throws()
        {
            var calc = new Calculator(10, 5, '%');
            Assert.Throws<InvalidOperationException>(() => calc.Calculate());
        }

        [Test]
        public void HandlesNegativeNumbers()
        {
            var calc = new Calculator(-3, -7, '+');
            Assert.That(calc.Calculate(), Is.EqualTo(-10.0).Within(Tolerance));
        }

        [Test]
        public void AdditionWithZero_ReturnsSameNumber()
        {
            var calc = new Calculator(5, 0, '+');
            Assert.That(calc.Calculate(), Is.EqualTo(5.0).Within(Tolerance));
        }

        [Test]
        public void SubtractionResultCanBeNegative()
        {
            var calc = new Calculator(3, 10, '-');
            Assert.That(calc.Calculate(), Is.EqualTo(-7.0).Within(Tolerance));
        }

        [Test]
        public void PropertiesAreExposedCorrectly()
        {
            var calc = new Calculator(1.5, 2.5, '*');
            Assert.That(calc.A, Is.EqualTo(1.5));
            Assert.That(calc.B, Is.EqualTo(2.5));
            Assert.That(calc.Operation, Is.EqualTo('*'));
        }
    }
}
