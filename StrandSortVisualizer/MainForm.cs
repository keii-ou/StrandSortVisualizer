namespace StrandSortVisualizer;

public partial class MainForm : Form
{
    // Velocidad de 1 a 10: intervalo del temporizador (ms) y pasos que se avanzan por tick.
    private static readonly int[] Intervalos = { 1000, 700, 450, 300, 200, 120, 60, 30, 15, 15 };
    private static readonly int[] PasosPorTick = { 1, 1, 1, 1, 1, 1, 1, 1, 3, 10 };

    private static readonly Color InputColor = Color.SteelBlue;
    private static readonly Color StrandColor = Color.DarkOrange;
    private static readonly Color LastColor = Color.DarkGoldenrod;
    private static readonly Color HighlightColor = Color.Crimson;
    private static readonly Color MergedColor = Color.ForestGreen;
    private static readonly Color OldResultColor = Color.CadetBlue;
    private static readonly Color ResultColor = Color.SeaGreen;

    private readonly Random _rng = new();

    private List<SortItem> _items = new();
    private StrandState<SortItem>? _state;
    private StrandSorter<SortItem>? _sorter;
    private IEnumerator<StrandState<SortItem>>? _enumerator;
    private bool _running;          // hay una ejecución en curso, aunque esté en pausa
    private int _stepsPerTick = 1;

    private DataKind Kind => (DataKind)Math.Max(0, cmbTipo.SelectedIndex);
    private bool Ascending => cmbOrden.SelectedIndex != 1;

    public MainForm()
    {
        InitializeComponent();
        pnlVisual.SetDoubleBuffered();
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        cmbOrden.SelectedIndex = 0;
        cmbTipo.SelectedIndex = 0;      // esto dispara GenerateData()
        UpdateSpeed();
        SetUiRunning(false);
    }

    private void cmbTipo_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_running) GenerateData();
    }

    private void nudCantidad_ValueChanged(object? sender, EventArgs e)
    {
        if (!_running) GenerateData();
    }

    private void trkVelocidad_Scroll(object? sender, EventArgs e) => UpdateSpeed();

    private void btnGenerar_Click(object? sender, EventArgs e) => GenerateData();

    private void btnIniciar_Click(object? sender, EventArgs e) => StartRun(autoPlay: true);

    private void btnPausar_Click(object? sender, EventArgs e)
    {
        if (!_running) return;

        if (tmrAnimacion.Enabled)
        {
            tmrAnimacion.Stop();
            btnPausar.Text = "Continuar";
        }
        else
        {
            tmrAnimacion.Start();
            btnPausar.Text = "Pausar";
        }
    }

    private void btnPaso_Click(object? sender, EventArgs e)
    {
        if (!_running)
        {
            StartRun(autoPlay: false);      // deja ver el estado inicial
        }
        else
        {
            tmrAnimacion.Stop();
            btnPausar.Text = "Continuar";
        }
        Advance();
    }

    private void btnDetener_Click(object? sender, EventArgs e) => StopRun(resetDisplay: true);

    private void btnBenchmark_Click(object? sender, EventArgs e)
    {
        bool wasPlaying = tmrAnimacion.Enabled;
        tmrAnimacion.Stop();

        using (var form = new BenchmarkForm())
        {
            form.Configurar(Kind, Ascending);
            form.ShowDialog(this);
        }

        if (wasPlaying && _running) tmrAnimacion.Start();
    }

    private void tmrAnimacion_Tick(object? sender, EventArgs e)
    {
        for (int i = 0; i < _stepsPerTick; i++)
        {
            if (!Advance()) break;
        }
    }

    private void pnlVisual_Resize(object? sender, EventArgs e) => pnlVisual.Invalidate();

    private void GenerateData()
    {
        StopRun(resetDisplay: false);

        int n = (int)nudCantidad.Value;
        _items = DataFactory.CreateRandom(Kind, n, _rng);
        DataFactory.AssignHeights(_items);

        ShowInitialState("Datos generados. Presiona Iniciar para ordenar con Strand Sort.");
    }

    private void ShowInitialState(string message)
    {
        _sorter = null;
        _state = new StrandState<SortItem>(new LinkedList<SortItem>(_items)) { Message = message };
        UpdateStatus();
        pnlVisual.Invalidate();
    }

    private void StartRun(bool autoPlay)
    {
        if (_items.Count == 0) GenerateData();

        CloseEnumerator();
        _sorter = new StrandSorter<SortItem>(new SortItemComparer(Ascending), x => x.Label);
        _enumerator = _sorter.SortSteps(_items).GetEnumerator();
        _running = true;

        SetUiRunning(true);
        UpdateSpeed();
        btnPausar.Text = autoPlay ? "Pausar" : "Continuar";

        Advance();                  // primer estado, con los datos sin tocar
        if (autoPlay && _running) tmrAnimacion.Start();
    }

    private bool Advance()
    {
        if (_enumerator is null) return false;

        if (!_enumerator.MoveNext())
        {
            FinishRun();
            return false;
        }

        _state = _enumerator.Current;
        UpdateStatus();
        pnlVisual.Invalidate();

        if (_state.Phase == StrandPhase.Terminado)
        {
            FinishRun();
            return false;
        }
        return true;
    }

    private void FinishRun()
    {
        tmrAnimacion.Stop();
        CloseEnumerator();
        _running = false;
        btnPausar.Text = "Pausar";
        SetUiRunning(false);
    }

    private void StopRun(bool resetDisplay)
    {
        tmrAnimacion.Stop();
        CloseEnumerator();
        _running = false;
        btnPausar.Text = "Pausar";
        SetUiRunning(false);

        if (resetDisplay) ShowInitialState("Ejecución detenida. Los datos volvieron a su estado inicial.");
    }

    private void CloseEnumerator()
    {
        _enumerator?.Dispose();
        _enumerator = null;
    }

    private void SetUiRunning(bool running)
    {
        cmbTipo.Enabled = !running;
        nudCantidad.Enabled = !running;
        cmbOrden.Enabled = !running;
        btnGenerar.Enabled = !running;
        btnIniciar.Enabled = !running;
        btnPausar.Enabled = running;
        btnDetener.Enabled = running;
        btnPaso.Enabled = true;
    }

    private void UpdateSpeed()
    {
        int s = Math.Clamp(trkVelocidad.Value, 1, 10);
        tmrAnimacion.Interval = Intervalos[s - 1];
        _stepsPerTick = PasosPorTick[s - 1];
        lblVelocidadValor.Text = $"{s}/10";
    }

    private void UpdateStatus()
    {
        if (_state is null) return;

        tslEstado.Text = "Estado: " + _state.Phase switch
        {
            StrandPhase.Inicio => "listo",
            StrandPhase.ExtrayendoHebra => "extrayendo hebra",
            StrandPhase.HebraCompleta => "hebra completa",
            StrandPhase.Fusionando => "fusionando",
            StrandPhase.Terminado => "ordenado",
            _ => ""
        };
        tslHebra.Text = $"Hebra: {_state.StrandNumber}";
        tslComparaciones.Text = $"Comparaciones: {(_sorter?.Comparisons ?? 0):N0}";
        tslMovimientos.Text = $"Movimientos: {(_sorter?.Moves ?? 0):N0}";
        lblMensaje.Text = _state.Message;
    }

    // Dibujo de la animación: tres carriles (entrada, hebra y resultado).
    private void pnlVisual_Paint(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.Clear(pnlVisual.BackColor);

        StrandState<SortItem>? st = _state;
        int total = _items.Count;
        if (st is null || total == 0) return;

        const int margin = 12;
        float blockH = (pnlVisual.Height - 2 * margin) / 3f;
        float slotW = (pnlVisual.Width - 2 * margin) / (float)total;
        float gap = slotW >= 6 ? 1f : 0f;
        float barW = Math.Max(1f, slotW - 2 * gap);

        using var fontTitle = new Font("Segoe UI", 9f, FontStyle.Bold);
        using var fontLabel = new Font("Segoe UI", 8f);
        using var vertical = new StringFormat(StringFormatFlags.DirectionVertical)
        {
            LineAlignment = StringAlignment.Center
        };
        using var linePen = new Pen(Color.Gainsboro);

        RectangleF Lane(int i) => new(margin, margin + i * blockH + 20, pnlVisual.Width - 2 * margin, blockH - 26);

        void Title(int i, string text)
        {
            if (i > 0)
            {
                float y = margin + i * blockH - 4;
                g.DrawLine(linePen, margin, y, pnlVisual.Width - margin, y);
            }
            g.DrawString(text, fontTitle, Brushes.DimGray, margin, margin + i * blockH);
        }

        void Bar(RectangleF lane, int index, SortItem item, Color color)
        {
            float h = Math.Max(2f, lane.Height * (float)item.Height);
            var rect = new RectangleF(lane.Left + index * slotW + gap, lane.Bottom - h, barW, h);

            using (var brush = new SolidBrush(color))
            {
                g.FillRectangle(brush, rect);
            }

            if (barW < 12f) return;     // la barra es muy angosta para escribir encima

            SizeF size = g.MeasureString(item.Label, fontLabel);
            g.SetClip(rect);
            if (size.Width - 4f <= barW)
            {
                g.DrawString(item.Label, fontLabel, Brushes.White, rect.X + (barW - size.Width) / 2f, rect.Y + 1f);
            }
            else
            {
                g.DrawString(item.Label, fontLabel, Brushes.White, new RectangleF(rect.X, rect.Y + 2f, rect.Width, rect.Height), vertical);
            }
            g.ResetClip();
        }

        bool extracting = st.Phase == StrandPhase.ExtrayendoHebra;
        bool merging = st.Phase == StrandPhase.Fusionando;
        bool comparingHeads = merging && st.ResultIndex < st.Result.Count && st.StrandIndex < st.Strand.Count;

        // Carril 1: la lista de entrada
        Title(0, $"Lista de entrada ({st.Input.Count})");
        RectangleF lane0 = Lane(0);
        int idx = 0;
        for (var node = st.Input.First; node is not null; node = node.Next, idx++)
        {
            Bar(lane0, idx, node.Value, node == st.Current ? HighlightColor : InputColor);
        }

        // Carril 2: la hebra
        int strandLeft = st.Strand.Count - st.StrandIndex;
        Title(1, $"Hebra actual ({strandLeft})");
        RectangleF lane1 = Lane(1);
        for (int i = st.StrandIndex, k = 0; i < st.Strand.Count; i++, k++)
        {
            Color c = StrandColor;
            if (comparingHeads && k == 0) c = HighlightColor;
            else if (extracting && i == st.Strand.Count - 1) c = LastColor;
            Bar(lane1, k, st.Strand[i], c);
        }

        // Carril 3: el resultado (en plena fusión: lo ya fusionado más lo que queda del resultado anterior)
        int resultCount = st.Merged.Count + (st.Result.Count - st.ResultIndex);
        Title(2, merging ? $"Resultado en fusión ({resultCount})" : $"Lista resultado ({st.Result.Count})");
        RectangleF lane2 = Lane(2);
        int pos = 0;
        foreach (SortItem item in st.Merged)
        {
            Bar(lane2, pos++, item, MergedColor);
        }
        for (int i = st.ResultIndex; i < st.Result.Count; i++, pos++)
        {
            Color c = merging ? OldResultColor : ResultColor;
            if (comparingHeads && i == st.ResultIndex) c = HighlightColor;
            Bar(lane2, pos, st.Result[i], c);
        }
    }
}
