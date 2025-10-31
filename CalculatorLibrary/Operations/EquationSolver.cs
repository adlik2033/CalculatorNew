using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorLibrary.Operations
{
    public class QuadraticEquationSolver : IMathOperation
    {
        public string OperationName => "Решение квадратного уравнения";

        public double Calculate(params double[] operands)
        {
            ValidateOperandsCount(operands, 3);

            double a = operands[0], b = operands[1], c = operands[2];
            double discriminant = b * b - 4 * a * c;

            return discriminant;
        }

        public EquationSolution Solve(double a, double b, double c)
        {
            if (a == 0)
                throw new ArgumentException("Коэффициент a не может быть нулем для квадратного уравнения");

            double discriminant = b * b - 4 * a * c;

            if (discriminant > 0)
            {
                double x1 = (-b + Math.Sqrt(discriminant)) / (2 * a);
                double x2 = (-b - Math.Sqrt(discriminant)) / (2 * a);
                return new EquationSolution(x1, x2, SolutionType.TwoRealRoots);
            }
            else if (discriminant == 0)
            {
                double x1 = -b / (2 * a);
                return new EquationSolution(x1, null, SolutionType.OneRealRoot);
            }
            else
            {
                return new EquationSolution(null, null, SolutionType.NoRealRoots);
            }
        }

        private void ValidateOperandsCount(double[] operands, int expectedCount)
        {
            if (operands.Length != expectedCount)
                throw new ArgumentException($"Ожидается {expectedCount} операнда, получено {operands.Length}");
        }
    }

    public class EquationSolution
    {
        public double? Root1 { get; }
        public double? Root2 { get; }
        public SolutionType Type { get; }

        public EquationSolution(double? root1, double? root2, SolutionType type)
        {
            Root1 = root1;
            Root2 = root2;
            Type = type;
        }
    }

    public enum SolutionType
    {
        TwoRealRoots,
        OneRealRoot,
        NoRealRoots
    }
}