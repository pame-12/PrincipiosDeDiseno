using System;

namespace Ejercicio4_SOLID
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Seleccione el tipo de notificación:");
            Console.WriteLine("1. Email");
            Console.WriteLine("2. SMS");

            string opcion = Console.ReadLine();

            Console.Write("Ingrese el mensaje: ");
            string mensaje = Console.ReadLine();

            INotifier notifier = opcion == "1" ? new EmailNotifier() : new SmsNotifier();
            Logger logger = new Logger();

            notifier.Send(mensaje);
            logger.Log($"Notificación enviada: {mensaje}");
        }
    }

    interface INotifier
    {
        void Send(string message);
    }

    class EmailNotifier : INotifier
    {
        public void Send(string message)
        {
            Console.WriteLine($"Enviando Email: {message}");
        }
    }

    class SmsNotifier : INotifier
    {
        public void Send(string message)
        {
            Console.WriteLine($"Enviando SMS: {message}");
        }
    }

    class Logger
    {
        public void Log(string info)
        {
            Console.WriteLine($"[LOG] {info}");
        }
    }
}

