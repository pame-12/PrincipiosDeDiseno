using System;

namespace Ejercicio2_DRY
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Seleccione el tipo de empleado (1: Tiempo completo, 2: Medio tiempo):");
            int tipo = int.Parse(Console.ReadLine());

            decimal salarioBruto = 0;

            if (tipo == 1) // Tiempo completo
            {
                Console.WriteLine("Ingrese el salario base:");
                salarioBruto = decimal.Parse(Console.ReadLine());
            }
            else if (tipo == 2) // Medio tiempo
            {
                Console.WriteLine("Ingrese el sueldo por hora:");
                decimal sueldoHora = decimal.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese las horas trabajadas:");
                int horas = int.Parse(Console.ReadLine());
                salarioBruto = sueldoHora * horas;
            }

            decimal salarioNeto = CalcularSalarioNeto(salarioBruto);
            Console.WriteLine($"Salario neto después de impuestos y bono: {salarioNeto}");
        }

        static decimal CalcularSalarioNeto(decimal salarioBruto)
        {
            decimal impuestos = salarioBruto * 0.18m;
            decimal bono = salarioBruto * 0.05m;
            return salarioBruto - impuestos + bono;
        }
    }
}
