using System;
using System.Collections.Generic;

namespace Delegate
{
    delegate int MathDelegate(int value1, int value2);

    class Calculator 
    {
        private Dictionary<string, MathDelegate> operations;
        public Calculator()
        {
            operations = new Dictionary<string, MathDelegate>
            {
                {"сложить", Add},
                {"вычесть", Subtract},
                {"умножить", Multiply},
                {"степень", Power}
            };
        }
        public int Calculate(string operationName, int a, int b)
        {
            if (operations.ContainsKey(operationName))
            {
                MathDelegate op = operations[operationName];
                return op(a, b);
            }
            else 
            {
                Console.WriteLine($"Операция {operationName} не найдена");
                return 0;
            }
        }

        static int Add(int x, int y) => x + y;
        static int Subtract(int x , int y) => x - y;
        static int Multiply(int x, int y) => x * y;
        static int Power(int x, int y) => (int)Math.Pow(x, y);
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator calculator = new Calculator();

            Console.WriteLine("Доступные операции: сложить, вычесть, умножить, степень");

            Console.Write("Выберите операцию: ");
            string operation = Console.ReadLine();
            
            Console.Write("Введите первое число: ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Введите второе число: ");
            int b = int.Parse(Console.ReadLine());

            int result = calculator.Calculate(operation, a, b);
            Console.WriteLine($"Ответ: {result}");
        }
    }
}
