#nullable disable
namespace TiendaDI
{
    partial class FrmMantenimientoProductos
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMantenimientoProductos));
            idLabel = new Label();
            codigoLabel = new Label();
            nombreLabel = new Label();
            descripcionLabel = new Label();
            categoriaIdLabel = new Label();
            precioLabel = new Label();
            stockLabel = new Label();
            fechaAltaLabel = new Label();
            activoLabel = new Label();
            productosBindingSource = new BindingSource(components);
            productosBindingNavigator = new BindingNavigator(components);
            bindingNavigatorAddNewItem = new ToolStripButton();
            bindingNavigatorCountItem = new ToolStripLabel();
            bindingNavigatorMoveFirstItem = new ToolStripButton();
            bindingNavigatorMovePreviousItem = new ToolStripButton();
            bindingNavigatorSeparator = new ToolStripSeparator();
            bindingNavigatorPositionItem = new ToolStripTextBox();
            bindingNavigatorSeparator1 = new ToolStripSeparator();
            bindingNavigatorMoveNextItem = new ToolStripButton();
            bindingNavigatorMoveLastItem = new ToolStripButton();
            bindingNavigatorSeparator2 = new ToolStripSeparator();
            bindingNavigatorDeleteItem = new ToolStripButton();
            productosBindingNavigatorSaveItem = new ToolStripButton();
            btnVentasClientes = new ToolStripButton();
            idTextBox = new TextBox();
            codigoTextBox = new TextBox();
            nombreTextBox = new TextBox();
            descripcionTextBox = new TextBox();
            categoriaIdComboBox = new ComboBox();
            precioTextBox = new TextBox();
            stockNumericUpDown = new NumericUpDown();
            fechaAltaDateTimePicker = new DateTimePicker();
            activoCheckBox = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)productosBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)productosBindingNavigator).BeginInit();
            productosBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)stockNumericUpDown).BeginInit();
            SuspendLayout();
            // 
            // idLabel
            // 
            idLabel.AutoSize = true;
            idLabel.Location = new Point(28, 56);
            idLabel.Margin = new Padding(4, 0, 4, 0);
            idLabel.Name = "idLabel";
            idLabel.Size = new Size(20, 15);
            idLabel.TabIndex = 1;
            idLabel.Text = "Id:";
            // 
            // codigoLabel
            // 
            codigoLabel.AutoSize = true;
            codigoLabel.Location = new Point(28, 90);
            codigoLabel.Margin = new Padding(4, 0, 4, 0);
            codigoLabel.Name = "codigoLabel";
            codigoLabel.Size = new Size(49, 15);
            codigoLabel.TabIndex = 3;
            codigoLabel.Text = "Código:";
            // 
            // nombreLabel
            // 
            nombreLabel.AutoSize = true;
            nombreLabel.Location = new Point(28, 124);
            nombreLabel.Margin = new Padding(4, 0, 4, 0);
            nombreLabel.Name = "nombreLabel";
            nombreLabel.Size = new Size(54, 15);
            nombreLabel.TabIndex = 5;
            nombreLabel.Text = "Nombre:";
            // 
            // descripcionLabel
            // 
            descripcionLabel.AutoSize = true;
            descripcionLabel.Location = new Point(28, 159);
            descripcionLabel.Margin = new Padding(4, 0, 4, 0);
            descripcionLabel.Name = "descripcionLabel";
            descripcionLabel.Size = new Size(72, 15);
            descripcionLabel.TabIndex = 7;
            descripcionLabel.Text = "Descripción:";
            // 
            // categoriaIdLabel
            // 
            categoriaIdLabel.AutoSize = true;
            categoriaIdLabel.Location = new Point(28, 228);
            categoriaIdLabel.Margin = new Padding(4, 0, 4, 0);
            categoriaIdLabel.Name = "categoriaIdLabel";
            categoriaIdLabel.Size = new Size(61, 15);
            categoriaIdLabel.TabIndex = 9;
            categoriaIdLabel.Text = "Categoría:";
            // 
            // precioLabel
            // 
            precioLabel.AutoSize = true;
            precioLabel.Location = new Point(28, 263);
            precioLabel.Margin = new Padding(4, 0, 4, 0);
            precioLabel.Name = "precioLabel";
            precioLabel.Size = new Size(43, 15);
            precioLabel.TabIndex = 11;
            precioLabel.Text = "Precio:";
            // 
            // stockLabel
            // 
            stockLabel.AutoSize = true;
            stockLabel.Location = new Point(28, 298);
            stockLabel.Margin = new Padding(4, 0, 4, 0);
            stockLabel.Name = "stockLabel";
            stockLabel.Size = new Size(39, 15);
            stockLabel.TabIndex = 13;
            stockLabel.Text = "Stock:";
            // 
            // fechaAltaLabel
            // 
            fechaAltaLabel.AutoSize = true;
            fechaAltaLabel.Location = new Point(28, 332);
            fechaAltaLabel.Margin = new Padding(4, 0, 4, 0);
            fechaAltaLabel.Name = "fechaAltaLabel";
            fechaAltaLabel.Size = new Size(79, 15);
            fechaAltaLabel.TabIndex = 15;
            fechaAltaLabel.Text = "Fecha de alta:";
            // 
            // activoLabel
            // 
            activoLabel.AutoSize = true;
            activoLabel.Location = new Point(28, 367);
            activoLabel.Margin = new Padding(4, 0, 4, 0);
            activoLabel.Name = "activoLabel";
            activoLabel.Size = new Size(44, 15);
            activoLabel.TabIndex = 17;
            activoLabel.Text = "Activo:";
            // 
            // productosBindingSource
            // 
            productosBindingSource.AddingNew += productosBindingSource_AddingNew;
            // 
            // productosBindingNavigator
            // 
            productosBindingNavigator.AddNewItem = bindingNavigatorAddNewItem;
            productosBindingNavigator.BindingSource = productosBindingSource;
            productosBindingNavigator.CountItem = bindingNavigatorCountItem;
            productosBindingNavigator.DeleteItem = null;
            productosBindingNavigator.ImageScalingSize = new Size(28, 28);
            productosBindingNavigator.Items.AddRange(new ToolStripItem[] { bindingNavigatorMoveFirstItem, bindingNavigatorMovePreviousItem, bindingNavigatorSeparator, bindingNavigatorPositionItem, bindingNavigatorCountItem, bindingNavigatorSeparator1, bindingNavigatorMoveNextItem, bindingNavigatorMoveLastItem, bindingNavigatorSeparator2, bindingNavigatorAddNewItem, bindingNavigatorDeleteItem, productosBindingNavigatorSaveItem, btnVentasClientes });
            productosBindingNavigator.Location = new Point(0, 0);
            productosBindingNavigator.MoveFirstItem = bindingNavigatorMoveFirstItem;
            productosBindingNavigator.MoveLastItem = bindingNavigatorMoveLastItem;
            productosBindingNavigator.MoveNextItem = bindingNavigatorMoveNextItem;
            productosBindingNavigator.MovePreviousItem = bindingNavigatorMovePreviousItem;
            productosBindingNavigator.Name = "productosBindingNavigator";
            productosBindingNavigator.Padding = new Padding(0, 0, 2, 0);
            productosBindingNavigator.PositionItem = bindingNavigatorPositionItem;
            productosBindingNavigator.Size = new Size(681, 35);
            productosBindingNavigator.TabIndex = 0;
            productosBindingNavigator.Text = "bindingNavigator1";
            productosBindingNavigator.RefreshItems += productosBindingNavigator_RefreshItems;
            // 
            // bindingNavigatorAddNewItem
            // 
            bindingNavigatorAddNewItem.DisplayStyle = ToolStripItemDisplayStyle.Image;
            bindingNavigatorAddNewItem.Image = (Image)resources.GetObject("bindingNavigatorAddNewItem.Image");
            bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            bindingNavigatorAddNewItem.Size = new Size(32, 32);
            bindingNavigatorAddNewItem.Text = "Agregar nuevo";
            // 
            // bindingNavigatorCountItem
            // 
            bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            bindingNavigatorCountItem.Size = new Size(37, 32);
            bindingNavigatorCountItem.Text = "de {0}";
            bindingNavigatorCountItem.ToolTipText = "Número total de elementos";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            bindingNavigatorMoveFirstItem.DisplayStyle = ToolStripItemDisplayStyle.Image;
            bindingNavigatorMoveFirstItem.Image = (Image)resources.GetObject("bindingNavigatorMoveFirstItem.Image");
            bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            bindingNavigatorMoveFirstItem.Size = new Size(32, 32);
            bindingNavigatorMoveFirstItem.Text = "Mover primero";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            bindingNavigatorMovePreviousItem.DisplayStyle = ToolStripItemDisplayStyle.Image;
            bindingNavigatorMovePreviousItem.Image = (Image)resources.GetObject("bindingNavigatorMovePreviousItem.Image");
            bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            bindingNavigatorMovePreviousItem.Size = new Size(32, 32);
            bindingNavigatorMovePreviousItem.Text = "Mover anterior";
            // 
            // bindingNavigatorSeparator
            // 
            bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            bindingNavigatorSeparator.Size = new Size(6, 35);
            // 
            // bindingNavigatorPositionItem
            // 
            bindingNavigatorPositionItem.AccessibleName = "Posición";
            bindingNavigatorPositionItem.AutoSize = false;
            bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            bindingNavigatorPositionItem.Size = new Size(58, 23);
            bindingNavigatorPositionItem.Text = "0";
            bindingNavigatorPositionItem.ToolTipText = "Posición actual";
            // 
            // bindingNavigatorSeparator1
            // 
            bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            bindingNavigatorSeparator1.Size = new Size(6, 35);
            // 
            // bindingNavigatorMoveNextItem
            // 
            bindingNavigatorMoveNextItem.DisplayStyle = ToolStripItemDisplayStyle.Image;
            bindingNavigatorMoveNextItem.Image = (Image)resources.GetObject("bindingNavigatorMoveNextItem.Image");
            bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            bindingNavigatorMoveNextItem.Size = new Size(32, 32);
            bindingNavigatorMoveNextItem.Text = "Mover siguiente";
            // 
            // bindingNavigatorMoveLastItem
            // 
            bindingNavigatorMoveLastItem.DisplayStyle = ToolStripItemDisplayStyle.Image;
            bindingNavigatorMoveLastItem.Image = (Image)resources.GetObject("bindingNavigatorMoveLastItem.Image");
            bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            bindingNavigatorMoveLastItem.Size = new Size(32, 32);
            bindingNavigatorMoveLastItem.Text = "Mover último";
            // 
            // bindingNavigatorSeparator2
            // 
            bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            bindingNavigatorSeparator2.Size = new Size(6, 35);
            // 
            // bindingNavigatorDeleteItem
            // 
            bindingNavigatorDeleteItem.DisplayStyle = ToolStripItemDisplayStyle.Image;
            bindingNavigatorDeleteItem.Image = (Image)resources.GetObject("bindingNavigatorDeleteItem.Image");
            bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            bindingNavigatorDeleteItem.Size = new Size(32, 32);
            bindingNavigatorDeleteItem.Text = "Eliminar";
            bindingNavigatorDeleteItem.Click += bindingNavigatorDeleteItem_Click;
            // 
            // productosBindingNavigatorSaveItem
            // 
            productosBindingNavigatorSaveItem.DisplayStyle = ToolStripItemDisplayStyle.Image;
            productosBindingNavigatorSaveItem.Image = (Image)resources.GetObject("productosBindingNavigatorSaveItem.Image");
            productosBindingNavigatorSaveItem.Name = "productosBindingNavigatorSaveItem";
            productosBindingNavigatorSaveItem.Size = new Size(32, 32);
            productosBindingNavigatorSaveItem.Text = "Guardar datos";
            productosBindingNavigatorSaveItem.Click += productosBindingNavigatorSaveItem_Click;
            // 
            // btnVentasClientes
            // 
            btnVentasClientes.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnVentasClientes.Image = (Image)resources.GetObject("btnVentasClientes.Image");
            btnVentasClientes.ImageTransparentColor = Color.Magenta;
            btnVentasClientes.Name = "btnVentasClientes";
            btnVentasClientes.Size = new Size(104, 32);
            btnVentasClientes.Text = "Ventas por cliente";
            btnVentasClientes.Click += btnVentasClientes_Click;
            // 
            // idTextBox
            // 
            idTextBox.Location = new Point(152, 52);
            idTextBox.Margin = new Padding(4);
            idTextBox.Name = "idTextBox";
            idTextBox.ReadOnly = true;
            idTextBox.Size = new Size(93, 23);
            idTextBox.TabIndex = 2;
            idTextBox.TabStop = false;
            // 
            // codigoTextBox
            // 
            codigoTextBox.CharacterCasing = CharacterCasing.Upper;
            codigoTextBox.Location = new Point(152, 86);
            codigoTextBox.Margin = new Padding(4);
            codigoTextBox.MaxLength = 20;
            codigoTextBox.Name = "codigoTextBox";
            codigoTextBox.Size = new Size(139, 23);
            codigoTextBox.TabIndex = 4;
            // 
            // nombreTextBox
            // 
            nombreTextBox.Location = new Point(152, 121);
            nombreTextBox.Margin = new Padding(4);
            nombreTextBox.MaxLength = 100;
            nombreTextBox.Name = "nombreTextBox";
            nombreTextBox.Size = new Size(466, 23);
            nombreTextBox.TabIndex = 6;
            // 
            // descripcionTextBox
            // 
            descripcionTextBox.Location = new Point(152, 156);
            descripcionTextBox.Margin = new Padding(4);
            descripcionTextBox.MaxLength = 500;
            descripcionTextBox.Multiline = true;
            descripcionTextBox.Name = "descripcionTextBox";
            descripcionTextBox.ScrollBars = ScrollBars.Vertical;
            descripcionTextBox.Size = new Size(466, 57);
            descripcionTextBox.TabIndex = 8;
            // 
            // categoriaIdComboBox
            // 
            categoriaIdComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            categoriaIdComboBox.FormattingEnabled = true;
            categoriaIdComboBox.Location = new Point(152, 225);
            categoriaIdComboBox.Margin = new Padding(4);
            categoriaIdComboBox.Name = "categoriaIdComboBox";
            categoriaIdComboBox.Size = new Size(233, 23);
            categoriaIdComboBox.TabIndex = 10;
            // 
            // precioTextBox
            // 
            precioTextBox.Location = new Point(152, 260);
            precioTextBox.Margin = new Padding(4);
            precioTextBox.Name = "precioTextBox";
            precioTextBox.Size = new Size(116, 23);
            precioTextBox.TabIndex = 12;
            precioTextBox.TextAlign = HorizontalAlignment.Right;
            // 
            // stockNumericUpDown
            // 
            stockNumericUpDown.Location = new Point(152, 294);
            stockNumericUpDown.Margin = new Padding(4);
            stockNumericUpDown.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            stockNumericUpDown.Name = "stockNumericUpDown";
            stockNumericUpDown.Size = new Size(117, 23);
            stockNumericUpDown.TabIndex = 14;
            stockNumericUpDown.TextAlign = HorizontalAlignment.Right;
            // 
            // fechaAltaDateTimePicker
            // 
            fechaAltaDateTimePicker.Format = DateTimePickerFormat.Short;
            fechaAltaDateTimePicker.Location = new Point(152, 329);
            fechaAltaDateTimePicker.Margin = new Padding(4);
            fechaAltaDateTimePicker.Name = "fechaAltaDateTimePicker";
            fechaAltaDateTimePicker.Size = new Size(116, 23);
            fechaAltaDateTimePicker.TabIndex = 16;
            // 
            // activoCheckBox
            // 
            activoCheckBox.Location = new Point(152, 361);
            activoCheckBox.Margin = new Padding(4);
            activoCheckBox.Name = "activoCheckBox";
            activoCheckBox.Size = new Size(233, 28);
            activoCheckBox.TabIndex = 18;
            activoCheckBox.Text = "Se puede vender";
            activoCheckBox.UseVisualStyleBackColor = true;
            // 
            // FrmMantenimientoProductos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(681, 350);
            Controls.Add(activoLabel);
            Controls.Add(activoCheckBox);
            Controls.Add(fechaAltaLabel);
            Controls.Add(fechaAltaDateTimePicker);
            Controls.Add(stockLabel);
            Controls.Add(stockNumericUpDown);
            Controls.Add(precioLabel);
            Controls.Add(precioTextBox);
            Controls.Add(categoriaIdLabel);
            Controls.Add(categoriaIdComboBox);
            Controls.Add(descripcionLabel);
            Controls.Add(descripcionTextBox);
            Controls.Add(nombreLabel);
            Controls.Add(nombreTextBox);
            Controls.Add(codigoLabel);
            Controls.Add(codigoTextBox);
            Controls.Add(idLabel);
            Controls.Add(idTextBox);
            Controls.Add(productosBindingNavigator);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "FrmMantenimientoProductos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ejemplo 5 · Mantenimiento de productos (Detalles + BindingNavigator)";
            FormClosed += FrmMantenimientoProductos_FormClosed;
            Load += FrmMantenimientoProductos_Load;
            ((System.ComponentModel.ISupportInitialize)productosBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)productosBindingNavigator).EndInit();
            productosBindingNavigator.ResumeLayout(false);
            productosBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)stockNumericUpDown).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.BindingSource productosBindingSource;
        private System.Windows.Forms.BindingNavigator productosBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton productosBindingNavigatorSaveItem;
        private System.Windows.Forms.TextBox idTextBox;
        private System.Windows.Forms.TextBox codigoTextBox;
        private System.Windows.Forms.TextBox nombreTextBox;
        private System.Windows.Forms.TextBox descripcionTextBox;
        private System.Windows.Forms.ComboBox categoriaIdComboBox;
        private System.Windows.Forms.TextBox precioTextBox;
        private System.Windows.Forms.NumericUpDown stockNumericUpDown;
        private System.Windows.Forms.DateTimePicker fechaAltaDateTimePicker;
        private System.Windows.Forms.CheckBox activoCheckBox;
        private Label idLabel;
        private Label codigoLabel;
        private Label nombreLabel;
        private Label descripcionLabel;
        private Label categoriaIdLabel;
        private Label precioLabel;
        private Label stockLabel;
        private Label fechaAltaLabel;
        private Label activoLabel;
        private ToolStripButton btnVentasClientes;
    }
}
