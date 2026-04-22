using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaApisFactory
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Sistema de APIs (Jennifer Ruiz) ---");
            Console.WriteLine("Seleccione el tipo de API a usar:");
            Console.WriteLine("1. REST");
            Console.WriteLine("2. SOAP");
            Console.WriteLine("3. GraphQL");

            Console.Write("\nIngrese el número de su opción: ");
            string opcion = Console.ReadLine();

            ApiFactory factory = null;

            switch (opcion)
            {
                case "1":
                    factory = new RestFactory();
                    break;
                case "2":
                    factory = new SoapFactory();
                    break;
                case "3":
                    factory = new GraphQlFactory();
                    break;
                default:
                    Console.WriteLine("Opción no válida. Saliendo del programa...");
                    return;
            }

            Console.WriteLine("\nProcesando...");
            factory.EjecutarConexion();

            Console.WriteLine("\nPresione cualquier tecla para salir.");
            Console.ReadKey();
        }
    }
}