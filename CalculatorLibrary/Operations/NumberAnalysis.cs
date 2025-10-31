using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorLibrary.Operations
{
    public class PrimeCheckOperation : IMathOperation
    {
        public string OperationName => "Проверка на простое число";
        public double Calculate(params double[] operands)
        {
            ValidateOperandsCount(operands, 1);

            int number = (int)operands[0];
            return IsPrime(number) ? 1 : 0;
        }

        public static bool IsPrime(int number)
        {
            if (number <= 1) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            var boundary = (int)Math.Floor(Math.Sqrt(number));

            for (int i = 3; i <= boundary; i += 2)
                if (number % i == 0)
                    return false;

            return true;
        }

        private void ValidateOperandsCount(double[] operands, int expectedCount)
        {
            if (operands.Length != expectedCount)
                throw new ArgumentException($"Ожидается {expectedCount} операнд, получено {operands.Length}");
        }
    }
}