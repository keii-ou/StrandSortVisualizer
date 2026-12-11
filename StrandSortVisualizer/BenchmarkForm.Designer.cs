#nullable disable
namespace StrandSortVisualizer
{
    partial class BenchmarkForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            grpParametros = new GroupBox();
            lblTipo = new Label();
            cmbTipo = new ComboBox();
            lblCantidad = new Label();
            nudCantidad = new NumericUpDown();
            lblRango = new Label();
            lblOrden = new Label();
            cmbOrden = new ComboBox();
            lblRepeticiones = new Label();
            nudRepeticiones = new NumericUpDown();
            btnEjecutar = new Button();
            btnCancelar = new Button();
            progressBar = new ProgressBar();
            chkEscalaLog = new CheckBox();
            lvwResultados = new ListView();
            colCaso = new ColumnHeader();
            colDescripcion = new ColumnHeader();
            colTiempo = new ColumnHeader();
            colComparaciones = new ColumnHeader();
            colMovimientos = new ColumnHeader();
            colHebras = new ColumnHeader();
            colVerificado = new ColumnHeader();
            lblTeorico = new Label();
            pnlGrafica = new Panel();
            statusStrip1 = new StatusStrip();
            tslEstado = new ToolStripStatusLabel();
            grpParametros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudRepeticiones).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // grpParametros
            // 
            grpParametros.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpParametros.Controls.Add(lblTipo);
            grpParametros.Controls.Add(cmbTipo);
            grpParametros.Controls.Add(lblCantidad);
            grpParametros.Controls.Add(nudCantidad);
            grpParametros.Controls.Add(lblRango);
            grpParametros.Controls.Add(lblOrden);
            grpParametros.Controls.Add(cmbOrden);
            grpParametros.Controls.Add(lblRepeticiones);
            grpParametros.Controls.Add(nudRepeticiones);
            grpParametros.Controls.Add(btnEjecutar);
            grpParametros.Controls.Add(btnCancelar);
            grpParametros.Controls.Add(progressBar);
            grpParametros.Controls.Add(chkEscalaLog);
            grpParametros.Location = new Point(12, 8);
            grpParametros.Name = "grpParametros";
            grpParametros.Size = new Size(860, 92);
            grpParametros.TabIndex = 0;
            grpParametros.TabStop = false;
            grpParametros.Text = "Parámetros del benchmark";
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(12, 30);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(87, 15);
            lblTipo.TabIndex = 0;
            lblTipo.Text = "Tipo de datos:";
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Items.AddRange(new object[] { "Enteros", "Decimales", "Letras", "Palabras" });
            cmbTipo.Location = new Point(105, 26);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(110, 23);
            cmbTipo.TabIndex = 1;
            cmbTipo.SelectedIndexChanged += cmbTipo_SelectedIndexChanged;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(232, 30);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(85, 15);
            lblCantidad.TabIndex = 2;
            lblCantidad.Text = "Elementos (n):";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(325, 26);
            nudCantidad.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(75, 23);
            nudCantidad.TabIndex = 3;
            nudCantidad.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            // 
            // lblRango
            // 
            lblRango.AutoSize = true;
            lblRango.ForeColor = SystemColors.GrayText;
            lblRango.Location = new Point(406, 30);
            lblRango.Name = "lblRango";
            lblRango.Size = new Size(129, 15);
            lblRango.TabIndex = 4;
            lblRango.Text = "(mín. 2 – máx. 10 000)";
            // 
            // lblOrden
            // 
            lblOrden.AutoSize = true;
            lblOrden.Location = new Point(570, 30);
            lblOrden.Name = "lblOrden";
            lblOrden.Size = new Size(40, 15);
            lblOrden.TabIndex = 5;
            lblOrden.Text = "Orden:";
            // 
            // cmbOrden
            // 
            cmbOrden.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOrden.FormattingEnabled = true;
            cmbOrden.Items.AddRange(new object[] { "Ascendente", "Descendente" });
            cmbOrden.Location = new Point(618, 26);
            cmbOrden.Name = "cmbOrden";
            cmbOrden.Size = new Size(125, 23);
            cmbOrden.TabIndex = 6;
            // 
            // lblRepeticiones
            // 
            lblRepeticiones.AutoSize = true;
            lblRepeticiones.Location = new Point(12, 62);
            lblRepeticiones.Name = "lblRepeticiones";
            lblRepeticiones.Size = new Size(77, 15);
            lblRepeticiones.TabIndex = 7;
            lblRepeticiones.Text = "Repeticiones:";
            // 
            // nudRepeticiones
            // 
            nudRepeticiones.Location = new Point(105, 58);
            nudRepeticiones.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            nudRepeticiones.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudRepeticiones.Name = "nudRepeticiones";
            nudRepeticiones.Size = new Size(60, 23);
            nudRepeticiones.TabIndex = 8;
            nudRepeticiones.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // btnEjecutar
            // 
            btnEjecutar.Location = new Point(190, 55);
            btnEjecutar.Name = "btnEjecutar";
            btnEjecutar.Size = new Size(140, 28);
            btnEjecutar.TabIndex = 9;
            btnEjecutar.Text = "Ejecutar benchmark";
            btnEjecutar.UseVisualStyleBackColor = true;
            btnEjecutar.Click += btnEjecutar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Enabled = false;
            btnCancelar.Location = new Point(338, 55);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(90, 28);
            btnCancelar.TabIndex = 10;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // progressBar
            // 
            progressBar.Location = new Point(440, 58);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(180, 22);
            progressBar.TabIndex = 11;
            // 
            // chkEscalaLog
            // 
            chkEscalaLog.AutoSize = true;
            chkEscalaLog.Location = new Point(635, 60);
            chkEscalaLog.Name = "chkEscalaLog";
            chkEscalaLog.Size = new Size(188, 19);
            chkEscalaLog.TabIndex = 12;
            chkEscalaLog.Text = "Escala logarítmica en la gráfica";
            chkEscalaLog.UseVisualStyleBackColor = true;
            chkEscalaLog.CheckedChanged += chkEscalaLog_CheckedChanged;
            // 
            // lvwResultados
            // 
            lvwResultados.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lvwResultados.Columns.AddRange(new ColumnHeader[] { colCaso, colDescripcion, colTiempo, colComparaciones, colMovimientos, colHebras, colVerificado });
            lvwResultados.FullRowSelect = true;
            lvwResultados.GridLines = true;
            lvwResultados.HideSelection = false;
            lvwResultados.Location = new Point(12, 108);
            lvwResultados.MultiSelect = false;
            lvwResultados.Name = "lvwResultados";
            lvwResultados.Size = new Size(860, 110);
            lvwResultados.TabIndex = 1;
            lvwResultados.UseCompatibleStateImageBehavior = false;
            lvwResultados.View = View.Details;
            // 
            // colCaso
            // 
            colCaso.Text = "Caso";
            colCaso.Width = 100;
            // 
            // colDescripcion
            // 
            colDescripcion.Text = "Datos de entrada";
            colDescripcion.Width = 240;
            // 
            // colTiempo
            // 
            colTiempo.Text = "Tiempo prom. (ms)";
            colTiempo.TextAlign = HorizontalAlignment.Right;
            colTiempo.Width = 125;
            // 
            // colComparaciones
            // 
            colComparaciones.Text = "Comparaciones";
            colComparaciones.TextAlign = HorizontalAlignment.Right;
            colComparaciones.Width = 115;
            // 
            // colMovimientos
            // 
            colMovimientos.Text = "Movimientos";
            colMovimientos.TextAlign = HorizontalAlignment.Right;
            colMovimientos.Width = 110;
            // 
            // colHebras
            // 
            colHebras.Text = "Hebras";
            colHebras.TextAlign = HorizontalAlignment.Right;
            colHebras.Width = 70;
            // 
            // colVerificado
            // 
            colVerificado.Text = "Ordenó bien";
            colVerificado.TextAlign = HorizontalAlignment.Center;
            colVerificado.Width = 90;
            // 
            // lblTeorico
            // 
            lblTeorico.AutoSize = true;
            lblTeorico.ForeColor = SystemColors.GrayText;
            lblTeorico.Location = new Point(12, 224);
            lblTeorico.Name = "lblTeorico";
            lblTeorico.Size = new Size(488, 15);
            lblTeorico.TabIndex = 2;
            lblTeorico.Text = "Complejidad teórica de Strand Sort:  mejor caso O(n)  |  caso promedio O(n²)  |  peor caso O(n²)";
            // 
            // pnlGrafica
            // 
            pnlGrafica.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlGrafica.BackColor = Color.White;
            pnlGrafica.BorderStyle = BorderStyle.FixedSingle;
            pnlGrafica.Location = new Point(12, 248);
            pnlGrafica.Name = "pnlGrafica";
            pnlGrafica.Size = new Size(860, 358);
            pnlGrafica.TabIndex = 3;
            pnlGrafica.Paint += pnlGrafica_Paint;
            pnlGrafica.Resize += pnlGrafica_Resize;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { tslEstado });
            statusStrip1.Location = new Point(0, 618);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(884, 22);
            statusStrip1.TabIndex = 4;
            statusStrip1.Text = "statusStrip1";
            // 
            // tslEstado
            // 
            tslEstado.Name = "tslEstado";
            tslEstado.Size = new Size(39, 17);
            tslEstado.Text = "Listo";
            // 
            // BenchmarkForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 640);
            Controls.Add(statusStrip1);
            Controls.Add(pnlGrafica);
            Controls.Add(lblTeorico);
            Controls.Add(lvwResultados);
            Controls.Add(grpParametros);
            MinimumSize = new Size(900, 600);
            Name = "BenchmarkForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Benchmark - Mejor, promedio y peor caso";
            FormClosing += BenchmarkForm_FormClosing;
            grpParametros.ResumeLayout(false);
            grpParametros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudRepeticiones).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpParametros;
        private Label lblTipo;
        private ComboBox cmbTipo;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;
        private Label lblRango;
        private Label lblOrden;
        private ComboBox cmbOrden;
        private Label lblRepeticiones;
        private NumericUpDown nudRepeticiones;
        private Button btnEjecutar;
        private Button btnCancelar;
        private ProgressBar progressBar;
        private CheckBox chkEscalaLog;
        private ListView lvwResultados;
        private ColumnHeader colCaso;
        private ColumnHeader colDescripcion;
        private ColumnHeader colTiempo;
        private ColumnHeader colComparaciones;
        private ColumnHeader colMovimientos;
        private ColumnHeader colHebras;
        private ColumnHeader colVerificado;
        private Label lblTeorico;
        private Panel pnlGrafica;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel tslEstado;
    }
}
