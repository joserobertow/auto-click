using System.Drawing.Drawing2D;

namespace AutoClick;

internal static class Cores
{
    public static readonly Color Fundo = Color.FromArgb(243, 245, 244);
    public static readonly Color BordaCartao = Color.FromArgb(231, 235, 233);
    public static readonly Color BordaInput = Color.FromArgb(223, 229, 226);
    public static readonly Color Foco = Color.FromArgb(21, 153, 107);
    public static readonly Color TextoEscuro = Color.FromArgb(21, 32, 26);
    public static readonly Color TextoTitulo = Color.FromArgb(28, 36, 32);
    public static readonly Color TextoSuave = Color.FromArgb(115, 130, 122);
    public static readonly Color TextoMudo = Color.FromArgb(154, 166, 160);
    public static readonly Color TextoMedio = Color.FromArgb(81, 97, 90);
    public static readonly Color FundoStatus = Color.FromArgb(238, 242, 240);
    public static readonly Color VerdeInicio = Color.FromArgb(31, 192, 136);
    public static readonly Color VerdeFim = Color.FromArgb(13, 138, 90);
    public static readonly Color VermelhoInicio = Color.FromArgb(240, 82, 82);
    public static readonly Color VermelhoFim = Color.FromArgb(190, 30, 30);
}

internal enum AcentoBotao { Verde, Vermelho }
internal enum IconeBotao { Play, Stop }
internal enum TipoBotaoTitulo { Minimizar, Fechar }

/// <summary>Funções auxiliares de desenho vetorial (cantos arredondados, logo, cores).</summary>
internal static class Desenho
{
    public static GraphicsPath Arredondado(RectangleF r, float raio)
    {
        var p = new GraphicsPath();
        var d = raio * 2f;
        if (d <= 0f) { p.AddRectangle(r); return p; }
        if (d > r.Width) d = r.Width;
        if (d > r.Height) d = r.Height;
        p.AddArc(r.X, r.Y, d, d, 180f, 90f);
        p.AddArc(r.Right - d, r.Y, d, d, 270f, 90f);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0f, 90f);
        p.AddArc(r.X, r.Bottom - d, d, d, 90f, 90f);
        p.CloseFigure();
        return p;
    }

    public static Color Clarear(Color c, float f) => Color.FromArgb(c.A,
        (int)Math.Round(c.R + (255 - c.R) * f),
        (int)Math.Round(c.G + (255 - c.G) * f),
        (int)Math.Round(c.B + (255 - c.B) * f));

    public static Color Escurecer(Color c, float f) => Color.FromArgb(c.A,
        (int)Math.Round(c.R * (1f - f)),
        (int)Math.Round(c.G * (1f - f)),
        (int)Math.Round(c.B * (1f - f)));

    /// <summary>Contorno de mouse em forma de pílula, com divisória dos botões (coordenadas do chamador).</summary>
    public static void Mouse(Graphics g, Pen caneta, float x, float y, float w, float h, float raio, bool divisoria)
    {
        using var p = new GraphicsPath();
        var d = raio * 2f;
        p.AddArc(x, y, d, d, 180f, 180f);
        p.AddLine(x + w, y + raio, x + w, y + h - raio);
        p.AddArc(x, y + h - d, d, d, 0f, 180f);
        p.AddLine(x, y + h - raio, x, y + raio);
        p.CloseFigure();
        g.DrawPath(caneta, p);
        if (divisoria)
        {
            var cx = x + w / 2f;
            g.DrawLine(caneta, cx, y, cx, y + raio * 1.25f);
        }
    }

    /// <summary>Ícone pequeno (18px) da barra de título: quadradinho verde com mouse branco.</summary>
    public static void IconeMini(Graphics g, float x, float y, float tamanho)
    {
        var s = tamanho / 24f;
        var estado = g.Save();
        g.TranslateTransform(x, y);
        g.ScaleTransform(s, s);
        using (var p = Arredondado(new RectangleF(0, 0, 24, 24), 6.5f))
        using (var grad = new LinearGradientBrush(new RectangleF(0, 0, 24, 24), Color.FromArgb(28, 170, 116), Color.FromArgb(13, 122, 82), 45f))
            g.FillPath(grad, p);
        using (var caneta = new Pen(Color.White, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            Mouse(g, caneta, 6.5f, 3f, 11f, 17.5f, 5.5f, true);
        g.Restore(estado);
    }
}
