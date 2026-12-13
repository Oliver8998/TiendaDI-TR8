using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TiendaDI.Informes;
using TiendaDI.Modelo;

namespace TiendaDI
{
    public partial class FrmVisorVentas : Form
    {
        private ReportViewer rvInforme = new ReportViewer();

        public FrmVisorVentas()
        {
            InitializeComponent();
            rvInforme.Dock = DockStyle.Fill;
            Controls.Add(rvInforme);
            rvInforme.BringToFront();
        }

        private void FrmVisorVentas_Load(object sender, EventArgs e)
        {
            List<LineaVentaInforme> datos;
            using (var db = new TiendaDIContext())
            {
                // 1. Los datos: el mismo JOIN de cinco tablas del Formulario 4
                var consulta = from p in db.Pedidos
                               join c in db.Clientes on p.ClienteId equals c.Id
                               join lp in db.LineasPedido on p.Id equals lp.PedidoId
                               join pr in db.Productos on lp.ProductoId equals pr.Id
                               join cat in db.Categorias on pr.CategoriaId equals cat.Id
                               orderby p.Fecha descending, p.Id
                               select new
                               {
                                   PedidoId = p.Id,
                                   p.Fecha,
                                   p.Estado,
                                   Cliente = c.Nombre + " " + c.Apellidos,
                                   c.Ciudad,
                                   Producto = pr.Nombre,
                                   Categoria = cat.Nombre,
                                   lp.Cantidad,
                                   lp.PrecioUnitario,
                                   Importe = lp.Cantidad * lp.PrecioUnitario
                               };
                // Se ejecuta la consulta y, ya en memoria, se pasa a la clase
                // del informe convirtiendo la fecha (DateOnly → DateTime)
                datos = consulta.ToList()
                .Select(x => new LineaVentaInforme
                {
                    PedidoId = x.PedidoId,
                    Fecha = x.Fecha.ToDateTime(TimeOnly.MinValue),
                    Estado = x.Estado,
                    Cliente = x.Cliente,
                    Ciudad = x.Ciudad,
                    Producto = x.Producto,
                    Categoria = x.Categoria,
                    Cantidad = x.Cantidad,
                    PrecioUnitario = x.PrecioUnitario,
                    Importe = x.Importe
                })
                .ToList();
            }
            // 2 y 3. Diseño y enlace: igual que con el TableAdapter.
            // El espacio de nombres raíz de este proyecto es TiendaDI
            rvInforme.LocalReport.ReportEmbeddedResource =
            "TiendaDI.Informes.InformeVentas.rdlc";
            rvInforme.LocalReport.DataSources.Clear();
            rvInforme.LocalReport.DataSources.Add(new ReportDataSource("dsVentas", datos));
            rvInforme.SetDisplayMode(DisplayMode.PrintLayout);
            rvInforme.ZoomMode = ZoomMode.PageWidth;
            rvInforme.RefreshReport();
        }
    }
}
