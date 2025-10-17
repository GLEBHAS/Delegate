using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegateShop
{
    delegate bool OrderCheckDelegate(Order order);
    class Order
    {
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string CustomerEmail { get; set; }
    }
    class OrderProcessor
    {
        List<OrderCheckDelegate> checks = new List<OrderCheckDelegate>();

        public void AddCheck(OrderCheckDelegate check)
        {
            checks.Add(check);
        }

        public bool ProcessOrder(Order order) 
        {
            foreach (OrderCheckDelegate check in checks) 
            {
                if (check(order) == false)
                {
                    return false;
                }
            }
            return true;
        }

        public bool CheckPrice(Order order) => order.Price > 0;
        public bool CheckQuantity(Order order) => order.Quantity >= 1 && order.Quantity <= 100;
        public bool CheckEmail(Order order) => order.CustomerEmail.Contains("@");
        public bool CheckFraud(Order order) => order.Price <= 10000;

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Order order = new Order();

            OrderProcessor processor = new OrderProcessor();

            // Добавляем проверки
            processor.AddCheck(processor.CheckPrice);
            processor.AddCheck(processor.CheckQuantity);
            processor.AddCheck(processor.CheckEmail);
            processor.AddCheck(processor.CheckFraud);

            Console.Write("Введите навание товара: ");
            order.ProductName = Console.ReadLine();

            Console.Write("Какое количество нужно? ");
            order.Quantity = int.Parse(Console.ReadLine());

            Console.Write("Введите цену: ");
            order.Price = int.Parse(Console.ReadLine());

            Console.Write("Напишите вашу почту: ");
            order.CustomerEmail = Console.ReadLine();

            Console.WriteLine($"Создан заказ: {order.ProductName}  {order.Quantity}  {order.Price}  {order.CustomerEmail}");

            bool isValid = processor.ProcessOrder(order);
            Console.WriteLine(isValid ? "Заказ valid!" : "Заказ invalid!");
        }
    }
}
