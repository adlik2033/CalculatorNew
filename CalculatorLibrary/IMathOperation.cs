using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorLibrary
{
    public interface IMathOperation
    {
        string OperationName { get; }
        double Calculate(params double[] operands);
    }
}