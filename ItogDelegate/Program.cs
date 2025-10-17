using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ItogDelegate
{
    class DataProcessor
    {
        public List<Func<int, int>> func = new List<Func<int, int>>();
        public List<Predicate<int>> predicates = new List<Predicate<int>>();
        public List<Action<int>> actions = new List<Action<int>>();

        public int TotalProcessed { get; private set; }
        public int PassedFilters { get; private set; }
        public int FailedFilters { get; private set; }

        public void AddTransformer(Func<int, int> transform)
        {
            func.Add(transform);
        }
        public void AddFilter(Predicate<int> filter) 
        {
            predicates.Add(filter);
        }
        public void AddOutput(Action<int> output) 
        {
            actions.Add(output);
        }
        public void ProcessData(int number) 
        {
            int currentNum = number;
            bool passedAllFilters = true;

            foreach (var item in func) 
            {
                currentNum = item(currentNum);
            }

            foreach (var item in predicates) 
            {
                if (item(currentNum) == false) 
                {
                    passedAllFilters = false;
                    break;                    
                }
            }

            if (passedAllFilters)
            {
                PassedFilters++;
                foreach (var item in actions)
                {
                    item(currentNum);
                }
            }
            else
            {
                FailedFilters++;
            }
        }
        public void ProcessDataArray(int[] arr)
        {
            foreach (int number in arr)
            {
                ProcessData(number);
                TotalProcessed++;
            }
        }
        public void PrintStatistics(int[] numbers)
        {
            Console.WriteLine($"Обрабатываем числа: {string.Join(", ", numbers)}");
            Console.WriteLine();
            Console.WriteLine("Статистика:");
            Console.WriteLine($"Всего обработано: {TotalProcessed}");
            Console.WriteLine($"Прошли фильтры: {PassedFilters}");
            Console.WriteLine($"Не прошли фильтры: {FailedFilters}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            DataProcessor processor = new DataProcessor();
            int[] array = new int[5] { 1, 2, 3, 4, 5 };

            processor.AddTransformer(x => x + 2);     // +2
            processor.AddTransformer(x => x * 3);     // ×3  
            processor.AddFilter(x => x > 10);         // >10
            processor.AddFilter(x => x % 2 == 0);     // чётное
            /*processor.AddOutput(x => Console.WriteLine($"Result: {x}"));
            processor.AddOutput(x => Console.WriteLine($"Data: {x}"));*/

            processor.ProcessDataArray(array);

            processor.PrintStatistics(array);

            //processor.ProcessData(5);
            // 5 → +2=7 → ×3=21 → фильтры: 21>10=true, 21%2=false → STOP

            //processor.ProcessData(4);
            // 4 → +2=6 → ×3=18 → фильтры: 18>10=true, 18%2=true → 
            // Выводы: "Result: 18", "Data: 18"

        
        }
    }
}
