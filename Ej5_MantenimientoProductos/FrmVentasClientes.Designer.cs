namespace TiendaDI
{
    partial class FrmVentasClientes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmVentasClientes));
            pnlFiltros = new Panel();
            btnImprimir = new Button();
            btnExcel = new Button();
            btnPdf = new Button();
            btnVer = new Button();
            cmbEstado = new ComboBox();
            dtpHasta = new DateTimePicker();
            dtpDesde = new DateTimePicker();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            pnlFiltros.SuspendLayout();
            SuspendLayout();
            // 
            // pnlFiltros
            // 
            pnlFiltros.Controls.Add(btnImprimir);
            pnlFiltros.Controls.Add(btnExcel);
            pnlFiltros.Controls.Add(btnPdf);
            pnlFiltros.Controls.Add(btnVer);
            pnlFiltros.Controls.Add(cmbEstado);
            pnlFiltros.Controls.Add(dtpHasta);
            pnlFiltros.Controls.Add(dtpDesde);
            pnlFiltros.Controls.Add(label3);
            pnlFiltros.Controls.Add(label2);
            pnlFiltros.Controls.Add(label1);
            pnlFiltros.Dock = DockStyle.Top;
            pnlFiltros.Location = new Point(0, 0);
            pnlFiltros.Name = "pnlFiltros";
            pnlFiltros.Size = new Size(964, 48);
            pnlFiltros.TabIndex = 0;
            // 
            // btnImprimir
            // 
            btnImprimir.Location = new Point(877, 15);
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(75, 23);
            btnImprimir.TabIndex = 10;
            btnImprimir.Text = "Imprimir";
            btnImprimir.UseVisualStyleBackColor = true;
            btnImprimir.Click += btnImprimir_Click;
            // 
            // btnExcel
            // 
            btnExcel.Location = new Point(776, 14);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(95, 23);
            btnExcel.TabIndex = 9;
            btnExcel.Text = "Exportar Excel";
            btnExcel.UseVisualStyleBackColor = true;
            btnExcel.Click += btnExcel_Click;
            // 
            // btnPdf
            // 
            btnPdf.Location = new Point(638, 14);
            btnPdf.Name = "btnPdf";
            btnPdf.Size = new Size(132, 23);
            btnPdf.TabIndex = 8;
            btnPdf.Text = "Exportar PDF";
            btnPdf.UseVisualStyleBackColor = true;
            btnPdf.Click += btnPdf_Click;
            // 
            // btnVer
            // 
            btnVer.Location = new Point(553, 14);
            btnVer.Name = "btnVer";
            btnVer.Size = new Size(79, 23);
            btnVer.TabIndex = 7;
            btnVer.Text = "Ver informe";
            btnVer.UseVisualStyleBackColor = true;
            btnVer.Click += btnVer_Click;
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Items.AddRange(new object[] { "Todos", "Pendiente", "Enviado", "Entregado", "Cancelado" });
            cmbEstado.Location = new Point(426, 15);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(121, 23);
            cmbEstado.TabIndex = 6;
            // 
            // dtpHasta
            // 
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(234, 12);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(89, 23);
            dtpHasta.TabIndex = 5;
            // 
            // dtpDesde
            // 
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(60, 9);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(101, 23);
            dtpDesde.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(375, 17);
            label3.Name = "label3";
            label3.Size = new Size(45, 15);
            label3.TabIndex = 3;
            label3.Text = "Estado:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(188, 15);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 2;
            label2.Text = "Hasta:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 1;
            label1.Text = "Desde:";
            // 
            // FrmVentasClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(964, 450);
            Controls.Add(pnlFiltros);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmVentasClientes";
            Text = "Ventas por cliente";
            Load += FrmVentasClientes_Load;
            pnlFiltros.ResumeLayout(false);
            pnlFiltros.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlFiltros;
        private Label label3;
        private Label label2;
        private Label label1;
        private ComboBox cmbEstado;
        private DateTimePicker dtpHasta;
        private DateTimePicker dtpDesde;
        private Button btnVer;
        private Button btnPdf;
        private Button btnImprimir;
        private Button btnExcel;
    }
}