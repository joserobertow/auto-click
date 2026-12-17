using System.Drawing.Drawing2D;

namespace AutoClick;

/// <summary>Logo do cabeçalho: quadrado verde em gradiente com mouse branco e selo de play.</summary>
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
        var espessura = s < 0.5f ? 1.6f * (0.5f / s) : 1.6f;
        using (var caneta = new Pen(Color.White, espessura) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            Desenho.Mouse(g, caneta, 3.5f, 2.5f, 9f, 19f, 4.5f, true);
        using (var branco = new SolidBrush(Color.White))
            g.FillEllipse(branco, 13.2f, 11.2f, 8.6f, 8.6f);
        using (var verde = new SolidBrush(Color.FromArgb(12, 122, 81)))
            g.FillPolygon(verde, new[] { new PointF(15.5f, 13f), new PointF(19.5f, 15.6f), new PointF(15.5f, 18.2f) });
        g.Restore(estado);
    }
}

/// <summary>Botãozinho de seta (aumentar/diminuir intervalo).</summary>
internal sealed class BotaoSeta : Control
{
    private bool _hover, _pressionado;
    public bool ParaCima { get; set; }
    public bool Compacto { get; set; }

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
        var margem = Compacto ? 0.4f : 0.5f;
        var r = new RectangleF(margem, margem, Width - margem * 2, Height - margem * 2);
        using var path = Desenho.Arredondado(r, Compacto ? 3f : 5f);
        using (var fundo = new SolidBrush(_pressionado ? Color.FromArgb(226, 232, 229) : _hover ? Color.FromArgb(238, 242, 240) : Color.FromArgb(250, 251, 250)))
            g.FillPath(fundo, path);
        using (var borda = new Pen(Cores.BordaInput, Compacto ? 0.8f : 1f))
            g.DrawPath(borda, path);
        using var caneta = new Pen(Cores.TextoSuave, Compacto ? 1.3f : 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        float cx = Width / 2f, cy = Height / 2f;
        var dx = Compacto ? 2.6f : 3.5f;
        var dy = Compacto ? 1.2f : 1.6f;
        var dy2 = Compacto ? 1.4f : 1.8f;
        if (ParaCima)
            g.DrawLines(caneta, new[] { new PointF(cx - dx, cy + dy), new PointF(cx, cy - dy2), new PointF(cx + dx, cy + dy) });
        else
            g.DrawLines(caneta, new[] { new PointF(cx - dx, cy - dy), new PointF(cx, cy + dy2), new PointF(cx + dx, cy - dy) });
    }
}
