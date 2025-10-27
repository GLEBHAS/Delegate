using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeMachineSystem
{
    public delegate void CoffeeMachineDelegate(string message);
    public class CoffeeMachine 
    {
        bool IsWater = true;

        public event CoffeeMachineDelegate IsOn; //Включение
        public event CoffeeMachineDelegate OnHeating; //Нагревание воды
        public event CoffeeMachineDelegate OnProcesses; // Приготовление кофе
        public event CoffeeMachineDelegate OnCompleted; //Завершение работы
        public event CoffeeMachineDelegate OnError; //Ошибки (нет воды, перегрев)

        public void PowerOn() => IsOn?.Invoke("Включено");
        public void StartHeating() => OnHeating?.Invoke("Нагревание воды");
        public void BrewCoffee() => OnProcesses?.Invoke("В работе...");

        public void CheckWater()
        {
            if (!IsWater) 
            {
                OnError?.Invoke("Нет воды");
                return;
            }
        }
        public void FinishWork() 
        {
            OnCompleted?.Invoke("Успешно!");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            CoffeeMachine coffeeMachine = new CoffeeMachine();  
              
            coffeeMachine.IsOn += (msg) => Console.WriteLine($"⚡ {msg}");
            coffeeMachine.OnHeating += (msg) => Console.WriteLine($"🔥 {msg}");
            coffeeMachine.OnProcesses += (msg) => Console.WriteLine($"☕ {msg}");
            coffeeMachine.OnCompleted += (msg) => Console.WriteLine($"✅ {msg}");
            coffeeMachine.OnError += (msg) => Console.WriteLine($"❌ {msg}");

            // 1. Включаем кофеварку
            coffeeMachine.PowerOn();           // → OnPoweredOn

            // 2. Начинаем нагрев  
            coffeeMachine.StartHeating();      // → OnHeating

            // 3. Готовим кофе
            coffeeMachine.BrewCoffee();        // → OnCoffeeReady

            // 4. Завершаем работу
            coffeeMachine.FinishWork();        // → OnFinished
        }
    }
}
