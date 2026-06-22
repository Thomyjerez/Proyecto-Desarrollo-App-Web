using System;
using System.Collections.Generic;

namespace Monolito
{
    // Todo (Datos, Lógica y Presentación) está acoplado aquí.
    class Program
    {
        // 1. Simulación de Base de Datos
        static List<string> baseDeDatosPedidos = new List<string>();

        static void Main(string[] args)
        {
            Console.WriteLine("--- RESTAURANTE: SISTEMA MONOLÍTICO ---");
            
            // 2. Lógica y Presentación juntas
            AgregarPedido("Milanesa con papas");
            AgregarPedido("Pizza Margarita");
            
            Console.WriteLine("\nPedidos actuales:");
            foreach (var pedido in baseDeDatosPedidos)
            {
                Console.WriteLine($"- {pedido}");
            }
        }

        static void AgregarPedido(string plato)
        {
            if (string.IsNullOrWhiteSpace(plato)) 
            {
                Console.WriteLine("Error: El plato no puede estar vacío.");
                return;
            }
            baseDeDatosPedidos.Add(plato);
            Console.WriteLine($"[Éxito] {plato} guardado en la base de datos.");
        }
    }
}