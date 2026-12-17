using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace AutoClick;

/// <summary>Botão principal em gradiente (verde = ligar, vermelho = desligar) com ícone, atalho e halo.</summary>
internal sealed class BotaoGradiente : Control
{
    private bool _hover, _pressionado;
    private AcentoBotao _acento = AcentoBotao.Verde;
    private IconeBotao _icone = IconeBotao.Play;
    private string _texto = "Ligar";
    private string _atalho = "(F6)";

    public string Texto { get => _texto; set { _texto = value; Invalidate(); } }
    public string Atalho { get => _atalho; set { _atalho = value; Invalidate(); } }
    public AcentoBotao Acento { get => _acento; set { _acento = value; Invalidate(); } }
    public IconeBotao Icone { get => _icone; set { _icone = value; Invalidate(); } }

    public BotaoGradiente()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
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
        g.TextRenderingHint = TextRenderingHint.AntiAlias;

        var vermelho = _acento == AcentoBotao.Vermelho;
        var c1 = vermelho ? Cores.VermelhoInicio : Cores.VerdeInicio;
        var c2 = vermelho ? Cores.VermelhoFim : Cores.VerdeFim;
        if (_hover) { c1 = Desenho.Clarear(c1, 0.10f); c2 = Desenho.Clarear(c2, 0.10f); }
        if (_pressionado) { c1 = Desenho.Escurecer(c1, 0.10f); c2 = Desenho.Escurecer(c2, 0.10f); }

        // O controle tem 4px de folga lateral e 10px embaixo para o halo/sombra.
        var corpo = new RectangleF(4f, 2f, Width - 8f, Height - 12f);
        for (int i = 4; i >= 1; i--)
        {
            var sr = RectangleF.Inflate(corpo, i * 0.9f, i * 0.9f);
            sr.Offset(0, 3f);
            using var sp = Desenho.Arredondado(sr, 14f + i * 0.9f);
            using var sb = new SolidBrush(Color.FromArgb(22, c2));
            g.FillPath(sb, sp);
        }

        using var path = Desenho.Arredondado(corpo, 14f);
        using (var grad = new LinearGradientBrush(RectangleF.Inflate(corpo, 1f, 1f), c1, c2, 45f))
            g.FillPath(grad, path);

        // Realce sutil no topo
        var estadoClipe = g.Save();
        using (var p2 = Desenho.Arredondado(corpo, 14f))
        {
            g.SetClip(p2);
            var rectBrilho = new RectangleF(corpo.X, corpo.Y, corpo.Width, corpo.Height * 0.55f);
            using var brilho = new LinearGradientBrush(rectBrilho, Color.FromArgb(38, 255, 255, 255), Color.FromArgb(0, 255, 255, 255), 90f);
            g.FillRectangle(brilho, rectBrilho);
        }
        g.Restore(estadoClipe);

        // Conteúdo centralizado: ícone + texto + atalho
        using var fonte = new Font("Segoe UI", 12f, FontStyle.Bold);
        using var fonteAtalho = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        using var fmt = new StringFormat(StringFormat.GenericTypographic) { LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap };
        const float tamIcone = 16f;
        const float gapIcone = 10f;
        var larguraTexto = g.MeasureString(_texto, fonte, 1000, fmt).Width;
        var larguraAtalho = g.MeasureString(_atalho, fonteAtalho, 1000, fmt).Width;
        var total = tamIcone + gapIcone + larguraTexto + 5f + larguraAtalho;
        var x0 = corpo.X + (corpo.Width - total) / 2f;
        var cy = corpo.Y + corpo.Height / 2f;
        var yIcone = cy - tamIcone / 2f;

        using (var branco = new SolidBrush(Color.White))
        {
            if (_icone == IconeBotao.Play)
            {
                g.FillPolygon(branco, new[]
                {
                    new PointF(x0 + 2f, yIcone + 0.5f),
                    new PointF(x0 + 14.5f, yIcone + 8f),
                    new PointF(x0 + 2f, yIcone + 15.5f)
                });
            }
            else
            {
                using var pStop = Desenho.Arredondado(new RectangleF(x0 + 1f, yIcone + 1f, 14f, 14f), 3f);
                g.FillPath(branco, pStop);
            }
            g.DrawString(_texto, fonte, branco, new RectangleF(x0 + tamIcone + gapIcone, corpo.Y, larguraTexto + 6f, corpo.Height), fmt);
        }
        using (var atalhoBrush = new SolidBrush(Color.FromArgb(190, 255, 255, 255)))
            g.DrawString(_atalho, fonteAtalho, atalhoBrush, new RectangleF(x0 + tamIcone + gapIcone + larguraTexto + 5f, corpo.Y + 1f, larguraAtalho + 6f, corpo.Height), fmt);
    }
}
