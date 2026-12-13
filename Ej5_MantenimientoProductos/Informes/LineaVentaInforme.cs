using System;
using System.Collections.Generic;
using System.Text;

namespace TiendaDI.Informes
{
    // Una propiedad por cada campo del DataSet dsVentas del .rdlc,
    // con el mismo nombre y un tipo que el informe entienda
    public class LineaVentaInforme
    {
        public int PedidoId { get; set; }
        public DateTime Fecha { get; set; } // DateTime, no DateOnly
        public string Estado { get; set; } = "";
        public string Cliente { get; set; } = "";
        public string? Ciudad { get; set; }
        public string Producto { get; set; } = "";
        public string Categoria { get; set; } = "";
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Importe { get; set; }
    }
}
