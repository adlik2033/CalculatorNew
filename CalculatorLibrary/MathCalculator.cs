using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorLibrary
{
    public class MathCalculator
    {
        private readonly Dictionary<string, IMathOperation> _operations;

        public MathCalculator()
        {
            _operations = new Dictionary<string, IMathOperation>();
        }

        public void RegisterOperation(IMathOperation operation)
        {
            if (operation == null)
                throw new ArgumentNullException(nameof(operation));

            _operations[operation.OperationName] = operation;
            Console.WriteLine($"Операция '{operation.OperationName}' зарегистрирована");
        }

        public double ExecuteOperation(string operationName, params double[] operands)
        {
            if (string.IsNullOrEmpty(operationName))
                throw new ArgumentException("Название операции не может быть пустым");

            if (!_operations.ContainsKey(operationName))
                throw new InvalidOperationException($"Операция '{operationName}' не найдена. Доступные операции: {string.Join(", ", GetAvailableOperations())}");

            try
            {
                Console.WriteLine($"Выполнение операции '{operationName}' с параметрами: {string.Join(", ", operands)}");
                var result = _operations[operationName].Calculate(operands);
                Console.WriteLine($"Результат: {result}");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при выполнении операции '{operationName}': {ex.Message}");
                throw;
            }
        }

        public IEnumerable<string> GetAvailableOperations() => _operations.Keys.OrderBy(x => x);

        public void RegisterDefaultOperations()
        {
            RegisterOperation(new Operations.AddOperation());
            RegisterOperation(new Operations.SubtractOperation());
            RegisterOperation(new Operations.MultiplyOperation());
            RegisterOperation(new Operations.DivideOperation());
            RegisterOperation(new Operations.PowerOperation());
            RegisterOperation(new Operations.FactorialOperation());
            RegisterOperation(new Operations.PrimeCheckOperation());
            RegisterOperation(new Operations.QuadraticEquationSolver());
        }
    }
}