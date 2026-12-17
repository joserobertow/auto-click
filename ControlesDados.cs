using System.Drawing.Drawing2D;

namespace AutoClick;

/// <summary>Campo de intervalo em ms: caixa arredondada com borda que destaca ao focar.</summary>
internal sealed class EntradaNumero : Control
{
    public TextBox Campo { get; } = new();
    private bool _foco;

    public EntradaNumero()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.ResizeRedraw, true);
        BackColor = Color.White;
        TabStop = false;

        Campo.BorderStyle = BorderStyle.None;
        Campo.BackColor = Color.White;
        Campo.ForeColor = Cores.TextoEscuro;
        Campo.Font = new Font("Segoe UI", 11.25f, FontStyle.Bold);
        Campo.AccessibleName = "Intervalo entre cliques em milissegundos";
        Campo.GotFocus += (_, _) => { _foco = true; Invalidate(); };
        Campo.LostFocus += (_, _) => { _foco = false; Invalidate(); };
        Controls.Add(Campo);
        PosicionarCampo();
    }

    private void PosicionarCampo()
    {
        var altura = Campo.PreferredHeight;
        var largura = Math.Max(20, Width - 24);
        Campo.SetBounds(12, Math.Max(0, (Height - altura) / 2), largura, altura);
    }

    protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); PosicionarCampo(); }
    protected override void OnResize(EventArgs e) { base.OnResize(e); PosicionarCampo(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        var r = new RectangleF(0.75f, 0.75f, Width - 1.5f, Height - 1.5f);
        using var path = Desenho.Arredondado(r, 9f);
        using (var branco = new SolidBrush(Color.White)) g.FillPath(branco, path);
        using (var caneta = new Pen(_foco ? Cores.Foco : Cores.BordaInput, _foco ? 1.8f : 1.4f))
            g.DrawPath(caneta, path);
        if (_foco)
        {
            using var p2 = Desenho.Arredondado(RectangleF.Inflate(r, -1.5f, -1.5f), 8f);
            using var brilho = new Pen(Color.FromArgb(45, Cores.Foco), 3f);
            g.DrawPath(brilho, p2);
        }
    }
}

/// <summary>Barra de status: bolinha + texto à esquerda e contador de cliques à direita.</summary>
internal sealed class BarraStatus : Control
{
    private bool _rodando;
    private string _texto = "";
    private long _contador;

    public bool Rodando { get => _rodando; set { _rodando = value; Invalidate(); } }
    public string Texto { get => _texto; set { _texto = value ?? ""; Invalidate(); } }
    public long Contador { get => _contador; set { _contador = value; Invalidate(); } }

    public BarraStatus()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        using (var path = Desenho.Arredondado(new RectangleF(0, 0, Width, Height), 12f))
        using (var fundo = new SolidBrush(Cores.FundoStatus))
            g.FillPath(fundo, path);

        // bolinha de status
        var corPonto = _rodando ? Color.FromArgb(31, 184, 127) : Color.FromArgb(198, 205, 201);
        using (var ponto = new SolidBrush(corPonto))
            g.FillEllipse(ponto, 16f, Height / 2f - 4f, 8f, 8f);
        if (_rodando)
        {
            using var halo = new Pen(Color.FromArgb(70, 31, 184, 127), 2f);
            g.DrawEllipse(halo, 13f, Height / 2f - 7f, 14f, 14f);
        }

        // textos
        using var fonte = new Font("Segoe UI", 9.4f);
        using var fonteForte = new Font("Segoe UI", 9.4f, FontStyle.Bold);
        using var fmt = new StringFormat { LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap, Trimming = StringTrimming.EllipsisCharacter };
        var contador = $"{_contador:N0} {(_contador == 1 ? "clique" : "cliques")}";
        var larguraContador = g.MeasureString(contador, fonteForte, 1000, fmt).Width;
        var xContador = Width - 16f - larguraContador;
        using (var brush = new SolidBrush(Cores.TextoMedio))
        {
            g.DrawString(contador, fonteForte, brush, new RectangleF(xContador, 0, larguraContador + 2, Height), fmt);
            var larguraTexto = Math.Max(10f, xContador - 10f - 32f);
            g.DrawString(_texto, fonte, brush, new RectangleF(32f, 0, larguraTexto, Height), fmt);
        }
    }
}

/// <summary>Checkbox com quadradinho arredondado verde e marca branca.</summary>
internal sealed class CheckBoxVerde : CheckBox
{
    public CheckBoxVerde()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Font = new Font("Segoe UI", 9.75f);
        ForeColor = Color.FromArgb(59, 69, 63);
        Cursor = Cursors.Hand;
        CheckedChanged += (_, _) => Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        base.OnPaintBackground(e);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        float cy = Height / 2f;
        var caixa = new RectangleF(0.75f, cy - 8.25f, 16f, 16f);
        using (var path = Desenho.Arredondado(caixa, 4.2f))
        {
            if (Checked)
            {
                using var fundo = new SolidBrush(Cores.Foco);
                g.FillPath(fundo, path);
                using var marca = new Pen(Color.White, 2.1f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
                g.DrawLines(marca, new[] { new PointF(4.4f, cy + 0.3f), new PointF(7.4f, cy + 3.1f), new PointF(12.2f, cy - 2.7f) });
            }
            else
            {
                using var fundo = new SolidBrush(Color.White);
                g.FillPath(fundo, path);
                using var borda = new Pen(Color.FromArgb(203, 213, 208), 1.5f);
                g.DrawPath(borda, path);
            }
        }
        TextRenderer.DrawText(g, Text, Font, new Rectangle(25, 0, Width - 25, Height), ForeColor,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
    }
}
