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
    public bool Compacto { get; set; }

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

        // O controle tem folga lateral em volta do corpo para o halo/sombra.
        var corpo = Compacto
            ? new RectangleF(2f, 1f, Width - 4f, Height - 7f)
            : new RectangleF(4f, 2f, Width - 8f, Height - 12f);
        var raio = Compacto ? 7f : 14f;

        var passos = Compacto ? 3 : 4;
        var fator = Compacto ? 0.6f : 0.9f;
        var desloc = Compacto ? 1.5f : 3f;
        var alfa = Compacto ? 30 : 22;
        for (int i = passos; i >= 1; i--)
        {
            var sr = RectangleF.Inflate(corpo, i * fator, i * fator);
            sr.Offset(0, desloc);
            using var sp = Desenho.Arredondado(sr, raio + i * fator);
            using var sb = new SolidBrush(Color.FromArgb(alfa, c2));
            g.FillPath(sb, sp);
        }

        using var path = Desenho.Arredondado(corpo, raio);
        using (var grad = new LinearGradientBrush(RectangleF.Inflate(corpo, 1f, 1f), c1, c2, 45f))
            g.FillPath(grad, path);

        // Realce sutil no topo
        var estadoClipe = g.Save();
        using (var p2 = Desenho.Arredondado(corpo, raio))
        {
            g.SetClip(p2);
            var rectBrilho = new RectangleF(corpo.X, corpo.Y, corpo.Width, corpo.Height * 0.55f);
            using var brilho = new LinearGradientBrush(rectBrilho, Color.FromArgb(Compacto ? 30 : 38, 255, 255, 255), Color.FromArgb(0, 255, 255, 255), 90f);
            g.FillRectangle(brilho, rectBrilho);
        }
        g.Restore(estadoClipe);

        // Conteúdo centralizado: ícone + texto + atalho
        using var fonte = new Font("Segoe UI", Compacto ? 8.25f : 12f, FontStyle.Bold);
        using var fonteAtalho = new Font("Segoe UI", Compacto ? 7.25f : 10.5f, FontStyle.Bold);
        using var fmt = new StringFormat(StringFormat.GenericTypographic) { LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap };
        var tamIcone = Compacto ? 8f : 16f;
        var gapIcone = Compacto ? 4f : 10f;
        var gapAtalho = Compacto ? 2.5f : 5f;
        var larguraTexto = g.MeasureString(_texto, fonte, 1000, fmt).Width;
        var larguraAtalho = g.MeasureString(_atalho, fonteAtalho, 1000, fmt).Width;
        var total = tamIcone + gapIcone + larguraTexto + gapAtalho + larguraAtalho;
        var x0 = corpo.X + (corpo.Width - total) / 2f;
        var cy = corpo.Y + corpo.Height / 2f;
        var yIcone = cy - tamIcone / 2f;
        var k = tamIcone / 16f;

        using (var branco = new SolidBrush(Color.White))
        {
            if (_icone == IconeBotao.Play)
            {
                g.FillPolygon(branco, new[]
                {
                    new PointF(x0 + 2f * k, yIcone + 0.5f * k),
                    new PointF(x0 + 14.5f * k, yIcone + 8f * k),
                    new PointF(x0 + 2f * k, yIcone + 15.5f * k)
                });
            }
            else
            {
                using var pStop = Desenho.Arredondado(new RectangleF(x0 + 1f * k, yIcone + 1f * k, 14f * k, 14f * k), 3f * k);
                g.FillPath(branco, pStop);
            }
            g.DrawString(_texto, fonte, branco, new RectangleF(x0 + tamIcone + gapIcone, corpo.Y, larguraTexto + 6f, corpo.Height), fmt);
        }
        using (var atalhoBrush = new SolidBrush(Color.FromArgb(190, 255, 255, 255)))
            g.DrawString(_atalho, fonteAtalho, atalhoBrush, new RectangleF(x0 + tamIcone + gapIcone + larguraTexto + gapAtalho, corpo.Y + (Compacto ? 0.5f : 1f), larguraAtalho + 6f, corpo.Height), fmt);
    }
}
