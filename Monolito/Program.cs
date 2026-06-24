using System;
using System.Collections.Generic;

namespace Monolito
{
    class Program
    {
        static List<string> baseDeDatosPedidos = new List<string>();

        static void Main(string[] args)
        {
            Console.WriteLine("--- RESTAURANTE: SISTEMA MONOLÍTICO ---");
            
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