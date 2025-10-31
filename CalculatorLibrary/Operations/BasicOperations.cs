using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorLibrary.Operations
{
    public class AddOperation : IMathOperation
    {
        public string OperationName => "Сложение";
        public double Calculate(params double[] operands)
        {
            ValidateOperandsCount(operands, 2);
            return operands[0] + operands[1];
        }

        private void ValidateOperandsCount(double[] operands, int expectedCount)
        {
            if (operands.Length != expectedCount)
                throw new ArgumentException($"Ожидается {expectedCount} операнда, получено {operands.Length}");
        }
    }

    public class SubtractOperation : IMathOperation
    {
        public string OperationName => "Вычитание";
        public double Calculate(params double[] operands)
        {
            ValidateOperandsCount(operands, 2);
            return operands[0] - operands[1];
        }

        private void ValidateOperandsCount(double[] operands, int expectedCount)
        {
            if (operands.Length != expectedCount)
                throw new ArgumentException($"Ожидается {expectedCount} операнда, получено {operands.Length}");
        }
    }

    public class MultiplyOperation : IMathOperation
    {
        public string OperationName => "Умножение";
        public double Calculate(params double[] operands)
        {
            ValidateOperandsCount(operands, 2);
            return operands[0] * operands[1];
        }

        private void ValidateOperandsCount(double[] operands, int expectedCount)
        {
            if (operands.Length != expectedCount)
                throw new ArgumentException($"Ожидается {expectedCount} операнда, получено {operands.Length}");
        }
    }

    public class DivideOperation : IMathOperation
    {
        public string OperationName => "Деление";
        public double Calculate(params double[] operands)
        {
            ValidateOperandsCount(operands, 2);

            if (operands[1] == 0)
                throw new DivideByZeroException("Деление на ноль невозможно");

            return operands[0] / operands[1];
        }

        private void ValidateOperandsCount(double[] operands, int expectedCount)
        {
            if (operands.Length != expectedCount)
                throw new ArgumentException($"Ожидается {expectedCount} операнда, получено {operands.Length}");
        }
    }
}
