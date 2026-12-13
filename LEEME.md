# Ejemplo 5 · Mantenimiento con BindingNavigator y EF Core (apartado 7.6)

| Con TableAdapter | Con EF Core |
|---|---|
| `tiendaDIDataSet` + `productosTableAdapter.Fill` | Un contexto para todo el formulario (`db`) + `db.Productos.Load()` |
| `productosBindingSource` sobre la DataTable | `productosBindingSource.DataSource = db.Productos.Local.ToBindingList()` |
| Enlaces generados en el `.Designer.cs` | Enlaces por código en `Load` (`DataBindings.Add`) |
| Lookup arrastrando `Categorias` | `DataSource`, `DisplayMember`, `ValueMember` + enlace de `SelectedValue` |
| `FillByProducto` + `Count` antes de borrar | `db.LineasPedido.Count(l => l.ProductoId == producto.Id)` |
| `tableAdapterManager.UpdateAll(ds)` | `db.SaveChanges()` + `ResetBindings(false)` |

Los controles y la barra son los mismos que generó Visual Studio en la versión con TableAdapters (`DeleteItem = (ninguno)`).
Del diseñador se han quitado el DataSet, los TableAdapters y `categoriasBindingSource`. Además:
- `AddingNew` da valores iniciales a un producto nuevo (fecha de hoy, activo y la categoría que muestra el ComboBox).
- `FechaAlta` es `DateOnly`: se convierte en los eventos `Format` y `Parse` del enlace del `DateTimePicker`.
- Al cerrar el formulario se cierra el contexto (`FormClosed`).

## Pruebas
- Eliminar **PER-002 Teclado mecánico K2** → aparece en pedidos → no se borra.
- Eliminar **ALM-002 Disco externo 2 TB** (el único producto sin pedidos) → pide confirmación; al Guardar, se borra también en SQL Server (compruébalo en SSMS).
- Agregar un producto con código **PER-001** y Guardar → error por código repetido; la aplicación sigue abierta. Corregir y volver a guardar.
- Cambiar el precio de dos productos y Guardar → dos UPDATE en la misma transacción.

> Si se vuelve a ejecutar `TiendaDI.sql`, los datos vuelven a su estado inicial.
