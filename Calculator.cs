using System;

namespace CalculatorApp
{
    public class Calculator
    {
        public double A { get; }
        public double B { get; }
        public char Operation { get; }

        public Calculator(double a, double b, char operation)
        {
            A = a;
            B = b;
            Operation = operation;
        }

        public double Calculate()
        {
            switch (Operation)
            {
                case '+':
                    return A + B;
                case '-':
                    return A - B;
                case '*':
                    return A * B;
                case '/':
                    if (B == 0)
                        throw new DivideByZeroException("Division by zero is not allowed.");
                    return A / B;
                default:
                    throw new ArgumentException($"Unknown operation: {Operation}", nameof(Operation));
            }
        }
    }
}