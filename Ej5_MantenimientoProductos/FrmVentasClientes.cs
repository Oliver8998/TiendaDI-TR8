using Microsoft.EntityFrameworkCore;
using Microsoft.Reporting.WinForms;
using System.Diagnostics;
using TiendaDI.Informes;
using TiendaDI.Modelo;

namespace TiendaDI
{
    public partial class FrmVentasClientes : Form
    {
        private ReportViewer rvInforme = new ReportViewer();
        private List<LineaVentaCliente> datos = new List<LineaVentaCliente>();
        private string periodo = "";
        private string textoEstado = "";
        private string nombreFichero = "";

        public FrmVentasClientes()
        {
            InitializeComponent();
            rvInforme.Dock = DockStyle.Fill;
            Controls.Add(rvInforme);
            rvInforme.BringToFront();
        }

        private void FrmVentasClientes_Load(object sender, EventArgs e)
        {
            dtpDesde.Value = new DateTime(2026, 9, 1);
            dtpHasta.Value = new DateTime(2026, 10, 31);
            cmbEstado.SelectedIndex = 0;

            rvInforme.LocalReport.ReportEmbeddedResource =
            "TiendaDI.Informes.InformeClientes.rdlc";
            rvInforme.SetDisplayMode(DisplayMode.PrintLayout);
            rvInforme.ZoomMode = ZoomMode.PageWidth;

            btnVer_Click(this, EventArgs.Empty);
        }

        private void btnVer_Click(object sender, EventArgs e)
        {
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                MessageBox.Show("la fecha desde no puede ser posterior a la fecha hasta");
                return;
            }

            DateOnly desde = DateOnly.FromDateTime(dtpDesde.Value);
            DateOnly hasta = DateOnly.FromDateTime(dtpHasta.Value);

            using (var db = new TiendaDIContext())
            {
                var consulta = from p in db.Pedidos
                               join c in db.Clientes on p.ClienteId equals c.Id
                               join lp in db.LineasPedido on p.Id equals lp.PedidoId
                               join pr in db.Productos on lp.ProductoId equals pr.Id
                               join cat in db.Categorias on pr.CategoriaId equals cat.Id
                               where p.Fecha >= desde && p.Fecha <= hasta
                               orderby c.Nombre, c.Apellidos, p.Fecha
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
                                   Importe = lp.Cantidad * lp.PrecioUnitario
                               };

                if (cmbEstado.SelectedIndex > 0)
                {
                    string estado = cmbEstado.Text;
                    consulta = consulta.Where(x => x.Estado == estado);
                }

                Debug.WriteLine(consulta.ToQueryString());

                datos = consulta.ToList()
                .Select(x => new LineaVentaCliente
                {
                    PedidoId = x.PedidoId,
                    Fecha = x.Fecha.ToDateTime(TimeOnly.MinValue),
                    Estado = x.Estado,
                    Cliente = x.Cliente,
                    Ciudad = x.Ciudad,
                    Producto = x.Producto,
                    Categoria = x.Categoria,
                    Cantidad = x.Cantidad,
                    Importe = x.Importe
                })
                .ToList();
            }

            periodo = desde.ToString("dd/MM/yyyy") + " al " + hasta.ToString("dd/MM/yyyy");
            textoEstado = cmbEstado.Text;
            nombreFichero = "VentasClientes_" + desde.ToString("yyyyMMdd") + "_" + hasta.ToString("yyyyMMdd");

            rvInforme.LocalReport.DataSources.Clear();
            rvInforme.LocalReport.DataSources.Add(new ReportDataSource("dsClientes", datos));
            rvInforme.LocalReport.SetParameters(new[]
            {
                new ReportParameter("pPeriodo", periodo),
                new ReportParameter("pEstado", textoEstado)
            });
            rvInforme.RefreshReport();
        }

        private void btnPdf_Click(object sender, EventArgs e)
        {
            Exportar("PDF", "Documento PDF|*.pdf", ".pdf");
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            Exportar("EXCELOPENXML", "Libro de Excel|*.xlsx", ".xlsx");
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            rvInforme.PrintDialog();
        }

        private void Exportar(string formato, string filtro, string extension)
        {
            using (var dlg = new SaveFileDialog())
            {
                dlg.Filter = filtro;
                dlg.FileName = nombreFichero + extension;
                if (dlg.ShowDialog() != DialogResult.OK) return;

                var informe = new LocalReport();
                informe.ReportEmbeddedResource = "TiendaDI.Informes.InformeClientes.rdlc";
                informe.DataSources.Add(new ReportDataSource("dsClientes", datos));
                informe.SetParameters(new[]
                {
                    new ReportParameter("pPeriodo", periodo),
                    new ReportParameter("pEstado", textoEstado)
                });
                File.WriteAllBytes(dlg.FileName, informe.Render(formato));

                if (MessageBox.Show("informe exportado, ¿quieres abrirlo?", "Exportar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    Process.Start(new ProcessStartInfo(dlg.FileName) { UseShellExecute = true });
            }
        }
    }
}
    