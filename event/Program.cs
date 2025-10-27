using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace @event
{
    public delegate void TaxiEventHandler(string message);
    public class Taxi
    {
        private string _driverName;
        private string _carNumber;
        private bool _isOrderAssigned;
        private bool _hasArrived;
        private bool _isRiding;

        public event TaxiEventHandler OrderAssigned;    // Заказ назначен
        public event TaxiEventHandler CarArrived;       // Машина прибыла
        public event TaxiEventHandler RideStarted;      // Поездка началась
        public event TaxiEventHandler RideCompleted;    // Поездка завершена
        public event TaxiEventHandler ProblemOccurred;  // Возникла проблема

        // Методы, которые ВЫЗЫВАЮТ события
        public Taxi(string driverName, string carNumber)
        {
            _driverName = driverName;
            _carNumber = carNumber;
        }

        // ШАГ 3.2: Переделываем методы с настоящей логикой
        public bool AssignOrder()
        {
            if (_isOrderAssigned)
            {
                ProblemOccurred?.Invoke("Такси уже занято!"); //Вызов события
                return false;
            }

            _isOrderAssigned = true;
            OrderAssigned?.Invoke($"Вам назначен водитель {_driverName}"); //Вызов события
            return true;
        }

        public void Arrive()
        {
            if (!_isOrderAssigned)
            {
                ProblemOccurred?.Invoke("Сначала назначьте заказ!"); //Вызов события
                return;
            }

            _hasArrived = true;
            CarArrived?.Invoke($"Машина подана, номер {_carNumber}"); //Вызов события
        }
        class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("Система такси запущена!");
            }
        }
    }
}
