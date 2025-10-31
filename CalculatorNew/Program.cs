using CalculatorLibrary;
using CalculatorLibrary.Operations;

class Program
{
    static void Main()
    {
        Console.WriteLine("Демонстрация работы рефакторированного MathLibrary");

        var calculator = new MathCalculator();
        calculator.RegisterDefaultOperations();

        // Демонстрация работы
        DemoBasicOperations(calculator);
        DemoAdvancedOperations(calculator);
        DemoEquationSolving();
    }

    static void DemoBasicOperations(MathCalculator calculator)
    {
        Console.WriteLine("\n=== Базовые операции ===");

        double x = 10, y = 4;

        Console.WriteLine($"Сложение: {x} + {y} = {calculator.ExecuteOperation("Сложение", x, y)}");
        Console.WriteLine($"Вычитание: {x} - {y} = {calculator.ExecuteOperation("Вычитание", x, y)}");
        Console.WriteLine($"Умножение: {x} * {y} = {calculator.ExecuteOperation("Умножение", x, y)}");
        Console.WriteLine($"Деление: {x} / {y} = {calculator.ExecuteOperation("Деление", x, y)}");
    }

    static void DemoAdvancedOperations(MathCalculator calculator)
    {
        Console.WriteLine("\n=== Продвинутые операции ===");

        Console.WriteLine($"Степень: 6^3 = {calculator.ExecuteOperation("Возведение в степень", 6, 3)}");
        Console.WriteLine($"Факториал: 5! = {calculator.ExecuteOperation("Факториал", 5)}");

        int[] numbersToCheck = { 1, 2, 3, 4, 17, 25, 97 };
        foreach (int num in numbersToCheck)
        {
            bool isPrime = calculator.ExecuteOperation("Проверка на простое число", num) == 1;
            Console.WriteLine($"Число {num} является простым? -> {isPrime}");
        }
    }

    static void DemoEquationSolving()
    {
        Console.WriteLine("\n=== Решение уравнений ===");

        var solver = new QuadraticEquationSolver();

        var solution1 = solver.Solve(1, -4, 4);
        Console.WriteLine($"Уравнение: x² - 4x + 4 = 0");
        Console.WriteLine($"Корни: x1 = {solution1.Root1}, x2 = {solution1.Root2}, Тип: {solution1.Type}");

        var solution2 = solver.Solve(1, -3, 2);
        Console.WriteLine($"Уравнение: x² - 3x + 2 = 0");
        Console.WriteLine($"Корни: x1 = {solution2.Root1}, x2 = {solution2.Root2}, Тип: {solution2.Type}");
    }
}