using System;
using System.Collections.Generic;
using System.Text;

namespace TiendaDI.Informes
{
    public class LineaVentaCliente
    {
        public int PedidoId { get; set; }
        public DateTime Fecha { get; set; }
        public string Estado { get; set; } = "";
        public string Cliente { get; set; } = "";
        public string? Ciudad { get; set; }
        public string Producto { get; set; } = "";
        public string Categoria { get; set; } = "";
        public int Cantidad { get; set; }
        public decimal Importe { get; set; }
    }
}
