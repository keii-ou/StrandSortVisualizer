namespace StrandSortVisualizer;

public partial class BenchmarkForm : Form
{
    private const int MaxElementos = 10000;

    private readonly List<BenchmarkCaseResult> _results = new();
    private CancellationTokenSource? _cts;

    public BenchmarkForm()
    {
        InitializeComponent();
        pnlGrafica.SetDoubleBuffered();
        cmbOrden.SelectedIndex = 0;
        cmbTipo.SelectedIndex = 0;
    }

    // Copia el tipo de dato y el orden que se eligieron en la ventana principal.
    public void Configurar(DataKind kind, bool ascending)
    {
        cmbTipo.SelectedIndex = (int)kind;
        cmbOrden.SelectedIndex = ascending ? 0 : 1;
    }

    private void cmbTipo_SelectedIndexChanged(object? sender, EventArgs e)
    {
        bool letras = cmbTipo.SelectedIndex == (int)DataKind.Letras;
        nudCantidad.Maximum = letras ? 26 : MaxElementos;
        lblRango.Text = letras ? "(2 – 26 letras distintas)" : "(mín. 2 – máx. 10 000)";
    }

    private async void btnEjecutar_Click(object? sender, EventArgs e)
    {
        int n = (int)nudCantidad.Value;
        int reps = (int)nudRepeticiones.Value;
        var kind = (DataKind)Math.Max(0, cmbTipo.SelectedIndex);
        bool ascending = cmbOrden.SelectedIndex != 1;

        _cts = new CancellationTokenSource();
        CancellationToken token = _cts.Token;

        SetBusy(true);
        _results.Clear();
        lvwResultados.Items.Clear();
        pnlGrafica.Invalidate();

        progressBar.Maximum = reps * 3;
        progressBar.Value = 0;
        tslEstado.Text = $"Ejecutando... n = {n:N0}, repeticiones = {reps}";

        var progress = new Progress<int>(v =>
        {
            if (!IsDisposed) progressBar.Value = Math.Min(v, progressBar.Maximum);
        });

        try
        {
            List<BenchmarkCaseResult> list = await Task.Run(
                () => BenchmarkRunner.Run(kind, n, ascending, reps, progress, token), token);

            if (IsDisposed) return;

            _results.AddRange(list);
            foreach (BenchmarkCaseResult r in list)
            {
                var item = new ListViewItem(new[]
                {
                    r.Name,
                    r.Description,
                    r.Milliseconds.ToString("N4"),
                    r.Comparisons.ToString("N0"),
                    r.Moves.ToString("N0"),
                    r.Strands.ToString("N0"),
                    r.Verified ? "Sí" : "NO"
                });
                lvwResultados.Items.Add(item);
            }

            tslEstado.Text = $"Completado: n = {Math.Min(n, kind == DataKind.Letras ? 26 : n):N0}, repeticiones = {reps}.";
            pnlGrafica.Invalidate();
        }
        catch (OperationCanceledException)
        {
            if (!IsDisposed) tslEstado.Text = "Benchmark cancelado.";
        }
        catch (Exception ex)
        {
            if (!IsDisposed) MessageBox.Show(this, ex.Message, "Error en el benchmark", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed) SetBusy(false);
        }
    }

    private void btnCancelar_Click(object? sender, EventArgs e) => _cts?.Cancel();

    private void chkEscalaLog_CheckedChanged(object? sender, EventArgs e) => pnlGrafica.Invalidate();

    private void pnlGrafica_Resize(object? sender, EventArgs e) => pnlGrafica.Invalidate();

    private void BenchmarkForm_FormClosing(object? sender, FormClosingEventArgs e) => _cts?.Cancel();

    private void SetBusy(bool busy)
    {
        cmbTipo.Enabled = !busy;
        cmbOrden.Enabled = !busy;
        nudCantidad.Enabled = !busy;
        nudRepeticiones.Enabled = !busy;
        btnEjecutar.Enabled = !busy;
        btnCancelar.Enabled = busy;
    }

    // Gráfica de barras con el tiempo promedio de cada caso.
    private void pnlGrafica_Paint(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.Clear(pnlGrafica.BackColor);

        using var fontTitle = new Font("Segoe UI", 10f, FontStyle.Bold);
        using var fontText = new Font("Segoe UI", 9f);

        if (_results.Count == 0)
        {
            g.DrawString("Elige los parámetros y presiona \"Ejecutar benchmark\".", fontText, Brushes.DimGray, 16, 16);
            return;
        }

        bool log = chkEscalaLog.Checked;
        double Scale(double ms) => log ? Math.Log10(1 + ms * 1000) : ms;     // con escala log se pasa a microsegundos

        string title = log ? "Tiempo promedio por caso (escala logarítmica)" : "Tiempo promedio por caso (ms)";
        g.DrawString(title, fontTitle, Brushes.DimGray, 16, 8);

        double max = 0;
        foreach (BenchmarkCaseResult r in _results)
        {
            double valor = Scale(r.Milliseconds);
            if (valor > max) max = valor;
        }
        if (max <= 0) max = 1;

        const int top = 50;
        int bottom = pnlGrafica.Height - 40;
        int areaW = (pnlGrafica.Width - 32) / _results.Count;
        int barW = Math.Max(20, Math.Min(150, areaW - 40));
        Color[] colors = { Color.SeaGreen, Color.SteelBlue, Color.Crimson };

        using var axisPen = new Pen(Color.Gray);
        g.DrawLine(axisPen, 16, bottom, pnlGrafica.Width - 16, bottom);

        for (int i = 0; i < _results.Count; i++)
        {
            BenchmarkCaseResult r = _results[i];
            float h = (float)(Scale(r.Milliseconds) / max * (bottom - top));
            h = Math.Max(2f, h);

            float x = 16 + i * areaW + (areaW - barW) / 2f;
            var rect = new RectangleF(x, bottom - h, barW, h);

            using (var brush = new SolidBrush(colors[i % colors.Length]))
            {
                g.FillRectangle(brush, rect);
            }

            string value = $"{r.Milliseconds:N4} ms";
            SizeF vs = g.MeasureString(value, fontText);
            g.DrawString(value, fontText, Brushes.Black, x + (barW - vs.Width) / 2f, bottom - h - vs.Height - 2);

            SizeF ns = g.MeasureString(r.Name, fontText);
            g.DrawString(r.Name, fontText, Brushes.Black, x + (barW - ns.Width) / 2f, bottom + 6);
        }
    }
}
