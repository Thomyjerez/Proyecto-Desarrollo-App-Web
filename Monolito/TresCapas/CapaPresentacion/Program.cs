using System;
using CapaNegocio; 

namespace CapaPresentacion
{
    class Program
    {
        static void Main()
        {
            ServicioPedidos servicio = new ServicioPedidos();
            servicio.CrearPedido("Hamburguesa");
            
            Console.WriteLine("Total pedidos en BD: " + servicio.ListarPedidos().Count);
        }
    }
}