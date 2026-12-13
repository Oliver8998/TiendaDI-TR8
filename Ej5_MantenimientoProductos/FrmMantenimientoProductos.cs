using Microsoft.EntityFrameworkCore;
using TiendaDI.Modelo;

namespace TiendaDI
{
    // Los controles y la barra son los mismos que generó Visual Studio con TableAdapters.
    // Cambia el origen de datos: un contexto que vive mientras el formulario está abierto.
    public partial class FrmMantenimientoProductos : Form
    {
        // Un único contexto para todo el formulario: recuerda los cambios hasta pulsar Guardar
        private TiendaDIContext db = new TiendaDIContext();

        public FrmMantenimientoProductos()
        {
            InitializeComponent();
        }

        private void FrmMantenimientoProductos_Load(object sender, EventArgs e)
        {
            // 1. Las categorías para el ComboBox: primero las opciones…
            categoriaIdComboBox.DisplayMember = "Nombre";
            categoriaIdComboBox.ValueMember = "Id";
            categoriaIdComboBox.DataSource = db.Categorias.OrderBy(c => c.Nombre).ToList();

            // 2. Los productos se cargan en el contexto y se enlaza su vista «Local»
            db.Productos.OrderBy(p => p.Nombre).Load();
            productosBindingSource.DataSource = db.Productos.Local.ToBindingList();

            // 3. Cada control, enlazado con una propiedad del producto actual
            //    (con TableAdapters estas líneas las escribía el diseñador)
            idTextBox.DataBindings.Add("Text", productosBindingSource, "Id");
            codigoTextBox.DataBindings.Add("Text", productosBindingSource, "Codigo");
            nombreTextBox.DataBindings.Add("Text", productosBindingSource, "Nombre");
            descripcionTextBox.DataBindings.Add("Text", productosBindingSource, "Descripcion", true);
            precioTextBox.DataBindings.Add("Text", productosBindingSource, "Precio", true);
            stockNumericUpDown.DataBindings.Add("Value", productosBindingSource, "Stock", true);
            activoCheckBox.DataBindings.Add("Checked", productosBindingSource, "Activo");
            // …y después el enlace del ComboBox
            categoriaIdComboBox.DataBindings.Add("SelectedValue", productosBindingSource, "CategoriaId");

            // FechaAlta es DateOnly y el DateTimePicker trabaja con DateTime:
            // los eventos Format y Parse del enlace hacen la conversión en los dos sentidos
            Binding enlaceFecha = new Binding("Value", productosBindingSource, "FechaAlta", true);
            enlaceFecha.Format += enlaceFecha_Format;
            enlaceFecha.Parse += enlaceFecha_Parse;
            fechaAltaDateTimePicker.DataBindings.Add(enlaceFecha);
        }

        // DateOnly (producto) → DateTime (DateTimePicker)
        private void enlaceFecha_Format(object? sender, ConvertEventArgs e)
        {
            if (e.Value is DateOnly)
                e.Value = ((DateOnly)e.Value).ToDateTime(TimeOnly.MinValue);
        }

        // DateTime (DateTimePicker) → DateOnly (producto)
        private void enlaceFecha_Parse(object? sender, ConvertEventArgs e)
        {
            if (e.Value is DateTime)
                e.Value = DateOnly.FromDateTime((DateTime)e.Value);
        }

        // Botón Agregar: valores iniciales del producto nuevo. El Id lo pondrá SQL Server al guardar.
        private void productosBindingSource_AddingNew(object sender, System.ComponentModel.AddingNewEventArgs e)
        {
            Productos nuevo = new Productos();
            nuevo.FechaAlta = DateOnly.FromDateTime(DateTime.Today);
            nuevo.Activo = true;
            nuevo.CategoriaId = (int)categoriaIdComboBox.SelectedValue!;
            e.NewObject = nuevo;
        }

        // Botón Eliminar: DeleteItem = (ninguno) en el BindingNavigator, así que lo programamos nosotros
        private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        {
            if (productosBindingSource.Current == null) return;   // no hay ningún producto

            Productos producto = (Productos)productosBindingSource.Current;

            // Si el producto aparece en alguna línea de pedido, no se puede borrar
            int lineas = db.LineasPedido.Count(l => l.ProductoId == producto.Id);
            if (lineas > 0)
            {
                MessageBox.Show("No se puede eliminar: el producto aparece en " +
                                lineas + " línea(s) de pedido.");
                return;
            }

            if (MessageBox.Show("¿Está seguro de que quiere eliminar este producto?",
                "Eliminar producto", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                productosBindingSource.RemoveCurrent();   // se borra de verdad al Guardar
            }
        }

        // Botón Guardar: SaveChanges hace los INSERT, UPDATE y DELETE pendientes
        private void productosBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            Validate();
            productosBindingSource.EndEdit();
            try
            {
                db.SaveChanges();
                productosBindingSource.ResetBindings(false);   // para que se vea el Id de los nuevos
                MessageBox.Show("Cambios guardados.");
            }
            catch (DbUpdateException)
            {
                MessageBox.Show("No se han podido guardar los cambios. Revisa los datos (por ejemplo, un código repetido).");
            }
        }

        // Al cerrar el formulario se cierra también el contexto
        private void FrmMantenimientoProductos_FormClosed(object sender, FormClosedEventArgs e)
        {
            db.Dispose();
        }

        private void productosBindingNavigator_RefreshItems(object sender, EventArgs e)
        {

        }

        private void btnVentasClientes_Click(object sender, EventArgs e)
        {
            new FrmVentasClientes().Show();
        }
    }
}
