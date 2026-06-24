using System.Collections.Generic;

namespace CapaDatos
{
    public class RepositorioPedidos
    {
        private List<string> _db = new List<string>();
        public void Guardar(string pedido) => _db.Add(pedido);
        public List<string> ObtenerTodos() => _db;
    }
}