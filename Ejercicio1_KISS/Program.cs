using System;
using System.Linq;

namespace Ejercicio1_KISS
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese los precios de los platos (separados por comas):");
            string input = Console.ReadLine();

            // Convertir a numeros y sumar
            var precios = input.Split(',').Select(decimal.Parse).ToList();
            decimal subtotal = precios.Sum();

            // Preguntar propina
            Console.WriteLine("¿Desea agregar una propina personalizada? (s/n):");
            string opcion = Console.ReadLine().ToLower();

            decimal propina;
            if (opcion == "s")
            {
                Console.WriteLine("Ingrese el porcentaje de propina:");
                propina = subtotal * (decimal.Parse(Console.ReadLine()) / 100);
            }
            else
            {
                propina = subtotal * 0.10m; // 10% por defecto
            }

            decimal total = subtotal + propina;
            Console.WriteLine($"Total a pagar: {total}");
        }
    }
}

