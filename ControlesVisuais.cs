using System.Drawing.Drawing2D;

namespace AutoClick;

/// <summary>Cartão branco com cantos arredondados e borda suave.</summary>
internal sealed class PainelCartao : Control
{
    public float Raio { get; set; } = 14f;
    public Color CorFundo { get; set; } = Color.White;
    public Color CorBorda { get; set; } = Cores.BordaCartao;

    public PainelCartao()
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
        var r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
        using var path = Desenho.Arredondado(r, Raio);
        using var pincel = new SolidBrush(CorFundo);
        g.FillPath(pincel, path);
        using var caneta = new Pen(CorBorda, 1f);
        g.DrawPath(caneta, path);
    }
}

/// <summary>Logo 52x52 do cabeçalho: quadrado verde em gradiente com mouse branco e selo de play.</summary>
internal sealed class LogoAutoClick : Control
{
    public LogoAutoClick()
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
        var s = Width / 52f;
        var r = new RectangleF(0, 0, 52f * s, 52f * s);
        using (var path = Desenho.Arredondado(r, 14f * s))
        using (var grad = new LinearGradientBrush(RectangleF.Inflate(r, 1, 1), Color.FromArgb(31, 184, 127), Color.FromArgb(12, 122, 81), 55f))
            g.FillPath(grad, path);

        var estado = g.Save();
        g.TranslateTransform(13f * s, 13f * s);
        g.ScaleTransform(1.0833f * s, 1.0833f * s);
        using (var caneta = new Pen(Color.White, 1.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            Desenho.Mouse(g, caneta, 3.5f, 2.5f, 9f, 19f, 4.5f, true);
        using (var branco = new SolidBrush(Color.White))
            g.FillEllipse(branco, 13.2f, 11.2f, 8.6f, 8.6f);
        using (var verde = new SolidBrush(Color.FromArgb(12, 122, 81)))
            g.FillPolygon(verde, new[] { new PointF(15.5f, 13f), new PointF(19.5f, 15.6f), new PointF(15.5f, 18.2f) });
        g.Restore(estado);
    }
}

/// <summary>Botão da barra de título (minimizar / fechar) com estado de hover.</summary>
internal sealed class BotaoTitulo : Control
{
    private bool _hover;
    public TipoBotaoTitulo Tipo { get; set; }

    public BotaoTitulo()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.ResizeRedraw, true);
        BackColor = Color.White;
        Cursor = Cursors.Hand;
        TabStop = false;
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        var fechar = Tipo == TipoBotaoTitulo.Fechar;
        if (_hover)
        {
            using var p = Desenho.Arredondado(new RectangleF(2, 2, Width - 4, Height - 4), 7f);
            using var b = new SolidBrush(fechar ? Color.FromArgb(253, 232, 232) : Color.FromArgb(238, 242, 240));
            g.FillPath(b, p);
        }
        using var caneta = new Pen(_hover ? (fechar ? Color.FromArgb(200, 30, 30) : Cores.TextoTitulo) : Color.FromArgb(154, 166, 160), 1.6f)
        {
            StartCap = LineCap.Round, EndCap = LineCap.Round
        };
        float cx = Width / 2f, cy = Height / 2f;
        if (fechar)
        {
            g.DrawLine(caneta, cx - 4.5f, cy - 4.5f, cx + 4.5f, cy + 4.5f);
            g.DrawLine(caneta, cx + 4.5f, cy - 4.5f, cx - 4.5f, cy + 4.5f);
        }
        else
        {
            g.DrawLine(caneta, cx - 5f, cy, cx + 5f, cy);
        }
    }
}

/// <summary>Botãozinho de seta (aumentar/diminuir intervalo).</summary>
internal sealed class BotaoSeta : Control
{
    private bool _hover, _pressionado;
    public bool ParaCima { get; set; }

    public BotaoSeta()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.ResizeRedraw, true);
        BackColor = Color.White;
        Cursor = Cursors.Hand;
        TabStop = false;
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressionado = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _pressionado = true; Invalidate(); } base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _pressionado = false; Invalidate(); base.OnMouseUp(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        var r = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
        using var path = Desenho.Arredondado(r, 5f);
        using (var fundo = new SolidBrush(_pressionado ? Color.FromArgb(226, 232, 229) : _hover ? Color.FromArgb(238, 242, 240) : Color.FromArgb(250, 251, 250)))
            g.FillPath(fundo, path);
        using (var borda = new Pen(Cores.BordaInput, 1f))
            g.DrawPath(borda, path);
        using var caneta = new Pen(Cores.TextoSuave, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        float cx = Width / 2f, cy = Height / 2f;
        if (ParaCima)
            g.DrawLines(caneta, new[] { new PointF(cx - 3.5f, cy + 1.6f), new PointF(cx, cy - 1.8f), new PointF(cx + 3.5f, cy + 1.6f) });
        else
            g.DrawLines(caneta, new[] { new PointF(cx - 3.5f, cy - 1.6f), new PointF(cx, cy + 1.8f), new PointF(cx + 3.5f, cy - 1.6f) });
    }
}
