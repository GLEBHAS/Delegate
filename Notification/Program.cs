using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification
{
    delegate void NotifierDelegate(NotificationBody notificationBody);
    class NotificationBody
    {
        public string user { get; set; }
        public string message { get; set; }
    }
    class NotificationService
    {
        public List<NotifierDelegate> notifierDelegates = new List<NotifierDelegate>();

        public void EmailNotify(NotificationBody notificationBody) => Console.WriteLine($"Email: {notificationBody.user}" +
            $" - {notificationBody.message}");
        public void SmsNotify(NotificationBody notificationBody) => Console.WriteLine($"SMS: {notificationBody.user}" +
            $" - {notificationBody.message}");
        public void PushNotify(NotificationBody notificationBody) => Console.WriteLine($"PUSH: {notificationBody.user}" +
            $" - {notificationBody.message}");
        
        //Добавили в список все методы
        public void AddNotifier(NotifierDelegate notify)
        {
            notifierDelegates.Add(notify);
        }

        //Выводим всё (отправляем)
        public void SendToAll(NotificationBody notificationBody)
        {
            foreach (NotifierDelegate notifier in notifierDelegates)
            {
                notifier(notificationBody);
            }
            Console.WriteLine();
        }
        internal class Program
        {
            static void Main(string[] args)
            {
                NotificationService notificationService = new NotificationService();

                notificationService.AddNotifier(notificationService.EmailNotify);
                notificationService.AddNotifier(notificationService.SmsNotify);
                notificationService.AddNotifier(notificationService.PushNotify);

                //UI
                SendMessage(notificationService, "user1@mail.com", "Скидка 20%!");
                SendMessage(notificationService, "user2@mail.com", "Скидка 30%!");
            }
            static void SendMessage(NotificationService service, string user, string message)//Модифицировать метод SendToAll
            {
                NotificationBody body = new NotificationBody { user = user, message = message };
                service.SendToAll(body); // Используем переданный сервис
            }
        }
    }
}
