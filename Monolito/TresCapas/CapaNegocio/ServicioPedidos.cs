using System;
using System.Collections.Generic;
using CapaDatos; 

namespace CapaNegocio
{
    public class ServicioPedidos
    {
        private readonly RepositorioPedidos _repo = new RepositorioPedidos();

        public void CrearPedido(string plato)
        {
            if (string.IsNullOrWhiteSpace(plato)) throw new Exception("Plato inválido");
            _repo.Guardar(plato);
        }

        public List<string> ListarPedidos() => _repo.ObtenerTodos();
    }
}