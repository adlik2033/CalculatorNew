using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorLibrary.Operations
{
    public class PowerOperation : IMathOperation
    {
        public string OperationName => "Возведение в степень";
        public double Calculate(params double[] operands)
        {
            ValidateOperandsCount(operands, 2);
            return Math.Pow(operands[0], operands[1]);
        }

        private void ValidateOperandsCount(double[] operands, int expectedCount)
        {
            if (operands.Length != expectedCount)
                throw new ArgumentException($"Ожидается {expectedCount} операнда, получено {operands.Length}");
        }
    }

    public class FactorialOperation : IMathOperation
    {
        public string OperationName => "Факториал";
        public double Calculate(params double[] operands)
        {
            ValidateOperandsCount(operands, 1);

            int n = (int)operands[0];
            if (n < 0)
                throw new ArgumentException("Факториал определен только для неотрицательных чисел");

            if (n > 20)
                throw new ArgumentException("Факториал чисел больше 20 может вызвать переполнение");

            long result = 1;
            for (int i = 2; i <= n; i++)
                result *= i;

            return result;
        }

        private void ValidateOperandsCount(double[] operands, int expectedCount)
        {
            if (operands.Length != expectedCount)
                throw new ArgumentException($"Ожидается {expectedCount} операнд, получено {operands.Length}");
        }
    }
}
