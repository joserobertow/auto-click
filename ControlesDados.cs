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


