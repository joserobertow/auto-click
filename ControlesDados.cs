using System.Drawing.Drawing2D;

namespace AutoClick;

/// <summary>Campo de intervalo em ms: caixa arredondada com borda que destaca ao focar.</summary>
internal sealed class EntradaNumero : Control
{
    public TextBox Campo { get; } = new();
    private bool _foco;
    private bool _compacto;

    public bool Compacto
    {
        get => _compacto;
        set
        {
            _compacto = value;
            Campo.Font = new Font("Segoe UI", _compacto ? 9f : 11.25f, FontStyle.Bold);
            PosicionarCampo();
            Invalidate();
        }
    }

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
        var padEsq = _compacto ? 6 : 12;
        var padDir = _compacto ? 5 : 12;
        var largura = Math.Max(20, Width - padEsq - padDir);
        Campo.SetBounds(padEsq, Math.Max(0, (Height - altura) / 2), largura, altura);
    }

    protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); PosicionarCampo(); }
    protected override void OnResize(EventArgs e) { base.OnResize(e); PosicionarCampo(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        var margem = _compacto ? 0.6f : 0.75f;
        var raio = _compacto ? 6f : 9f;
        var r = new RectangleF(margem, margem, Width - margem * 2, Height - margem * 2);
        using var path = Desenho.Arredondado(r, raio);
        using (var branco = new SolidBrush(Color.White)) g.FillPath(branco, path);
        var espessura = _foco ? (_compacto ? 1.5f : 1.8f) : (_compacto ? 1.2f : 1.4f);
        using (var caneta = new Pen(_foco ? Cores.Foco : Cores.BordaInput, espessura))
            g.DrawPath(caneta, path);
        if (_foco)
        {
            var recuo = _compacto ? 1f : 1.5f;
            using var p2 = Desenho.Arredondado(RectangleF.Inflate(r, -recuo, -recuo), raio - recuo);
            using var brilho = new Pen(Color.FromArgb(_compacto ? 65 : 45, Cores.Foco), _compacto ? 1.6f : 3f);
            g.DrawPath(brilho, p2);
        }
    }
}


