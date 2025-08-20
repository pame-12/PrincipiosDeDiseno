using System;
using System.Collections.Generic;

namespace Ejercicio3_YAGNI
{
    class Program
    {
        static Dictionary<int, (string nombre, decimal precio)> productos = new();
        static int contador = 1;

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Seleccione una opción:");
                Console.WriteLine("1. Agregar producto");
                Console.WriteLine("2. Eliminar producto");
                Console.WriteLine("3. Salir");

                string opcion = Console.ReadLine();

                if (opcion == "1")
                {
                    Console.Write("Ingrese el nombre del producto: ");
                    string nombre = Console.ReadLine();

                    Console.Write("Ingrese el precio: ");
                    decimal precio = decimal.Parse(Console.ReadLine());

                    productos.Add(contador, (nombre, precio));
                    Console.WriteLine($"Producto '{nombre}' agregado con éxito con ID {contador}.");
                    contador++;
                }
                else if (opcion == "2")
                {
                    Console.Write("Ingrese el ID del producto a eliminar: ");
                    int id = int.Parse(Console.ReadLine());

                    if (productos.Remove(id))
                        Console.WriteLine("Producto eliminado con éxito.");
                    else
                        Console.WriteLine("ID no encontrado.");
                }
                else if (opcion == "3")
                {
                    break;
                }
            }
        }
    }
}
