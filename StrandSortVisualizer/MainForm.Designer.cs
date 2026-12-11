#nullable disable
namespace StrandSortVisualizer
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            grpConfiguracion = new GroupBox();
            lblTipo = new Label();
            cmbTipo = new ComboBox();
            lblCantidad = new Label();
            nudCantidad = new NumericUpDown();
            lblRango = new Label();
            lblOrden = new Label();
            cmbOrden = new ComboBox();
            lblVelocidad = new Label();
            trkVelocidad = new TrackBar();
            lblVelocidadValor = new Label();
            btnGenerar = new Button();
            btnIniciar = new Button();
            btnPausar = new Button();
            btnPaso = new Button();
            btnDetener = new Button();
            btnBenchmark = new Button();
            pnlVisual = new Panel();
            pnlMensaje = new Panel();
            lblMensaje = new Label();
            lblLeyenda = new Label();
            statusStrip1 = new StatusStrip();
            tslEstado = new ToolStripStatusLabel();
            tslHebra = new ToolStripStatusLabel();
            tslComparaciones = new ToolStripStatusLabel();
            tslMovimientos = new ToolStripStatusLabel();
            tmrAnimacion = new System.Windows.Forms.Timer(components);
            grpConfiguracion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkVelocidad).BeginInit();
            pnlMensaje.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // grpConfiguracion
            // 
            grpConfiguracion.Controls.Add(lblTipo);
            grpConfiguracion.Controls.Add(cmbTipo);
            grpConfiguracion.Controls.Add(lblCantidad);
            grpConfiguracion.Controls.Add(nudCantidad);
            grpConfiguracion.Controls.Add(lblRango);
            grpConfiguracion.Controls.Add(lblOrden);
            grpConfiguracion.Controls.Add(cmbOrden);
            grpConfiguracion.Controls.Add(lblVelocidad);
            grpConfiguracion.Controls.Add(trkVelocidad);
            grpConfiguracion.Controls.Add(lblVelocidadValor);
            grpConfiguracion.Controls.Add(btnGenerar);
            grpConfiguracion.Controls.Add(btnIniciar);
            grpConfiguracion.Controls.Add(btnPausar);
            grpConfiguracion.Controls.Add(btnPaso);
            grpConfiguracion.Controls.Add(btnDetener);
            grpConfiguracion.Controls.Add(btnBenchmark);
            grpConfiguracion.Dock = DockStyle.Top;
            grpConfiguracion.Location = new Point(0, 0);
            grpConfiguracion.Name = "grpConfiguracion";
            grpConfiguracion.Size = new Size(1100, 116);
            grpConfiguracion.TabIndex = 0;
            grpConfiguracion.TabStop = false;
            grpConfiguracion.Text = "Configuración";
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(12, 31);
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
            cmbTipo.Location = new Point(105, 27);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(110, 23);
            cmbTipo.TabIndex = 1;
            cmbTipo.SelectedIndexChanged += cmbTipo_SelectedIndexChanged;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(232, 31);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(58, 15);
            lblCantidad.TabIndex = 2;
            lblCantidad.Text = "Cantidad:";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(297, 27);
            nudCantidad.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(70, 23);
            nudCantidad.TabIndex = 3;
            nudCantidad.Value = new decimal(new int[] { 20, 0, 0, 0 });
            nudCantidad.ValueChanged += nudCantidad_ValueChanged;
            // 
            // lblRango
            // 
            lblRango.AutoSize = true;
            lblRango.ForeColor = SystemColors.GrayText;
            lblRango.Location = new Point(374, 31);
            lblRango.Name = "lblRango";
            lblRango.Size = new Size(117, 15);
            lblRango.TabIndex = 4;
            lblRango.Text = "(mín. 2 – máx. 100)";
            // 
            // lblOrden
            // 
            lblOrden.AutoSize = true;
            lblOrden.Location = new Point(510, 31);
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
            cmbOrden.Location = new Point(556, 27);
            cmbOrden.Name = "cmbOrden";
            cmbOrden.Size = new Size(125, 23);
            cmbOrden.TabIndex = 6;
            // 
            // lblVelocidad
            // 
            lblVelocidad.AutoSize = true;
            lblVelocidad.Location = new Point(700, 31);
            lblVelocidad.Name = "lblVelocidad";
            lblVelocidad.Size = new Size(62, 15);
            lblVelocidad.TabIndex = 7;
            lblVelocidad.Text = "Velocidad:";
            // 
            // trkVelocidad
            // 
            trkVelocidad.LargeChange = 1;
            trkVelocidad.Location = new Point(768, 22);
            trkVelocidad.Maximum = 10;
            trkVelocidad.Minimum = 1;
            trkVelocidad.Name = "trkVelocidad";
            trkVelocidad.Size = new Size(150, 45);
            trkVelocidad.TabIndex = 8;
            trkVelocidad.Value = 5;
            trkVelocidad.Scroll += trkVelocidad_Scroll;
            // 
            // lblVelocidadValor
            // 
            lblVelocidadValor.AutoSize = true;
            lblVelocidadValor.Location = new Point(924, 31);
            lblVelocidadValor.Name = "lblVelocidadValor";
            lblVelocidadValor.Size = new Size(26, 15);
            lblVelocidadValor.TabIndex = 9;
            lblVelocidadValor.Text = "5/10";
            // 
            // btnGenerar
            // 
            btnGenerar.Location = new Point(12, 72);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(115, 32);
            btnGenerar.TabIndex = 10;
            btnGenerar.Text = "Generar datos";
            btnGenerar.UseVisualStyleBackColor = true;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // btnIniciar
            // 
            btnIniciar.Location = new Point(132, 72);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(115, 32);
            btnIniciar.TabIndex = 11;
            btnIniciar.Text = "Iniciar";
            btnIniciar.UseVisualStyleBackColor = true;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // btnPausar
            // 
            btnPausar.Enabled = false;
            btnPausar.Location = new Point(252, 72);
            btnPausar.Name = "btnPausar";
            btnPausar.Size = new Size(115, 32);
            btnPausar.TabIndex = 12;
            btnPausar.Text = "Pausar";
            btnPausar.UseVisualStyleBackColor = true;
            btnPausar.Click += btnPausar_Click;
            // 
            // btnPaso
            // 
            btnPaso.Location = new Point(372, 72);
            btnPaso.Name = "btnPaso";
            btnPaso.Size = new Size(115, 32);
            btnPaso.TabIndex = 13;
            btnPaso.Text = "Paso a paso";
            btnPaso.UseVisualStyleBackColor = true;
            btnPaso.Click += btnPaso_Click;
            // 
            // btnDetener
            // 
            btnDetener.Enabled = false;
            btnDetener.Location = new Point(492, 72);
            btnDetener.Name = "btnDetener";
            btnDetener.Size = new Size(115, 32);
            btnDetener.TabIndex = 14;
            btnDetener.Text = "Detener";
            btnDetener.UseVisualStyleBackColor = true;
            btnDetener.Click += btnDetener_Click;
            // 
            // btnBenchmark
            // 
            btnBenchmark.Location = new Point(612, 72);
            btnBenchmark.Name = "btnBenchmark";
            btnBenchmark.Size = new Size(115, 32);
            btnBenchmark.TabIndex = 15;
            btnBenchmark.Text = "Benchmark...";
            btnBenchmark.UseVisualStyleBackColor = true;
            btnBenchmark.Click += btnBenchmark_Click;
            // 
            // pnlVisual
            // 
            pnlVisual.BackColor = Color.White;
            pnlVisual.BorderStyle = BorderStyle.FixedSingle;
            pnlVisual.Dock = DockStyle.Fill;
            pnlVisual.Location = new Point(0, 116);
            pnlVisual.Name = "pnlVisual";
            pnlVisual.Size = new Size(1100, 502);
            pnlVisual.TabIndex = 1;
            pnlVisual.Paint += pnlVisual_Paint;
            pnlVisual.Resize += pnlVisual_Resize;
            // 
            // pnlMensaje
            // 
            pnlMensaje.BackColor = SystemColors.ControlLight;
            pnlMensaje.Controls.Add(lblMensaje);
            pnlMensaje.Controls.Add(lblLeyenda);
            pnlMensaje.Dock = DockStyle.Bottom;
            pnlMensaje.Location = new Point(0, 618);
            pnlMensaje.Name = "pnlMensaje";
            pnlMensaje.Size = new Size(1100, 60);
            pnlMensaje.TabIndex = 2;
            // 
            // lblMensaje
            // 
            lblMensaje.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblMensaje.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMensaje.Location = new Point(12, 6);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(1076, 22);
            lblMensaje.TabIndex = 0;
            lblMensaje.Text = "Presiona \"Generar datos\" o \"Iniciar\".";
            // 
            // lblLeyenda
            // 
            lblLeyenda.AutoSize = true;
            lblLeyenda.ForeColor = SystemColors.GrayText;
            lblLeyenda.Location = new Point(12, 34);
            lblLeyenda.Name = "lblLeyenda";
            lblLeyenda.Size = new Size(623, 15);
            lblLeyenda.TabIndex = 1;
            lblLeyenda.Text = "Azul = entrada  |  Naranja = hebra  |  Dorado = último de la hebra  |  Verde = resultado  |  Rojo = elementos en comparación";
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { tslEstado, tslHebra, tslComparaciones, tslMovimientos });
            statusStrip1.Location = new Point(0, 678);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1100, 22);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // tslEstado
            // 
            tslEstado.Name = "tslEstado";
            tslEstado.Size = new Size(722, 17);
            tslEstado.Spring = true;
            tslEstado.Text = "Estado: listo";
            tslEstado.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tslHebra
            // 
            tslHebra.Name = "tslHebra";
            tslHebra.Size = new Size(46, 17);
            tslHebra.Text = "Hebra: 0";
            // 
            // tslComparaciones
            // 
            tslComparaciones.Name = "tslComparaciones";
            tslComparaciones.Size = new Size(106, 17);
            tslComparaciones.Text = "Comparaciones: 0";
            // 
            // tslMovimientos
            // 
            tslMovimientos.Name = "tslMovimientos";
            tslMovimientos.Size = new Size(94, 17);
            tslMovimientos.Text = "Movimientos: 0";
            // 
            // tmrAnimacion
            // 
            tmrAnimacion.Interval = 300;
            tmrAnimacion.Tick += tmrAnimacion_Tick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 700);
            Controls.Add(pnlVisual);
            Controls.Add(pnlMensaje);
            Controls.Add(grpConfiguracion);
            Controls.Add(statusStrip1);
            MinimumSize = new Size(1000, 600);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Strand Sort - Visualizador y Benchmark";
            Load += MainForm_Load;
            grpConfiguracion.ResumeLayout(false);
            grpConfiguracion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkVelocidad).EndInit();
            pnlMensaje.ResumeLayout(false);
            pnlMensaje.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpConfiguracion;
        private Label lblTipo;
        private ComboBox cmbTipo;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;
        private Label lblRango;
        private Label lblOrden;
        private ComboBox cmbOrden;
        private Label lblVelocidad;
        private TrackBar trkVelocidad;
        private Label lblVelocidadValor;
        private Button btnGenerar;
        private Button btnIniciar;
        private Button btnPausar;
        private Button btnPaso;
        private Button btnDetener;
        private Button btnBenchmark;
        private Panel pnlVisual;
        private Panel pnlMensaje;
        private Label lblMensaje;
        private Label lblLeyenda;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel tslEstado;
        private ToolStripStatusLabel tslHebra;
        private ToolStripStatusLabel tslComparaciones;
        private ToolStripStatusLabel tslMovimientos;
        private System.Windows.Forms.Timer tmrAnimacion;
    }
}
