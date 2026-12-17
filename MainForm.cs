using System.Drawing.Drawing2D;
using System.Globalization;
using System.Runtime.InteropServices;

namespace AutoClick;

public sealed class MainForm : Form
{
    private static readonly CultureInfo CulturaBr = new("pt-BR");

    private const int Largura = 420;
    private const int Altura = 620;
    private const int MinIntervalo = 10;
    private const int MaxIntervalo = 600000;
    private const int PassoIntervalo = 100;
    private const int HOTKEY_ID = 1;
    private const int WM_HOTKEY = 0x0312;
    private const int VK_F6 = 0x75;

    private readonly EntradaNumero _entrada = new();
    private readonly BotaoGradiente _btnToggle = new();
    private readonly BarraStatus _status = new();
    private readonly CheckBoxVerde _chkTopo = new();
    private readonly Label _lblRodape = new();
    private readonly System.Windows.Forms.Timer _timerUi = new();

    private CancellationTokenSource? _cts;
    private volatile int _intervaloMs = 1000;
    private long _cliques;
    private bool _rodando;
    private bool _hotkeyOk;

    public MainForm()
    {
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96F, 96F);
        Text = "Auto Click";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(Largura, Altura);
        BackColor = Cores.Fundo;
        Font = new Font("Segoe UI", 9.5f);
        DoubleBuffered = true;
        ResizeRedraw = true;
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? SystemIcons.Application; }
        catch { Icon = SystemIcons.Application; }

        MontarInterface();

        _timerUi.Interval = 200;
        _timerUi.Tick += (_, _) => AtualizarStatus();
        _timerUi.Start();

        AplicarEstado();
    }

    private void MontarInterface()
    {
        MouseDown += (_, e) => ArrastarJanela(e);

        // ----- Barra de título -----
        var barra = new Panel { Location = new Point(0, 0), Size = new Size(Largura, 40), BackColor = Color.White };
        barra.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            Desenho.IconeMini(g, 14f, 11f, 18f);
            TextRenderer.DrawText(g, "Auto Click", new Font("Segoe UI", 9.4f, FontStyle.Bold), new Rectangle(40, 0, 220, 40),
                Cores.TextoTitulo, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            using var linha = new SolidBrush(Cores.BordaCartao);
            g.FillRectangle(linha, 0, barra.Height - 1, barra.Width, 1);
        };
        barra.MouseDown += (_, e) => ArrastarJanela(e);

        var btnFechar = new BotaoTitulo { Tipo = TipoBotaoTitulo.Fechar, Location = new Point(Largura - 44, 6), Size = new Size(34, 28) };
        btnFechar.Click += (_, _) => Close();
        var btnMin = new BotaoTitulo { Tipo = TipoBotaoTitulo.Minimizar, Location = new Point(Largura - 80, 6), Size = new Size(34, 28) };
        btnMin.Click += (_, _) => WindowState = FormWindowState.Minimized;
        barra.Controls.Add(btnFechar);
        barra.Controls.Add(btnMin);
        Controls.Add(barra);

        // ----- Cabeçalho -----
        var logo = new LogoAutoClick { Location = new Point(28, 68), Size = new Size(52, 52) };
        logo.MouseDown += (_, e) => ArrastarJanela(e);
        Controls.Add(logo);

        var lblTitulo = new Label
        {
            Text = "Auto Click", Location = new Point(94, 67), AutoSize = true,
            Font = new Font("Segoe UI", 14.25f, FontStyle.Bold), ForeColor = Cores.TextoEscuro, BackColor = Color.Transparent
        };
        lblTitulo.MouseDown += (_, e) => ArrastarJanela(e);
        Controls.Add(lblTitulo);

        var lblSub = new Label
        {
            Text = "Clique automático com o botão esquerdo do mouse", Location = new Point(95, 98), AutoSize = true,
            Font = new Font("Segoe UI", 9.4f), ForeColor = Cores.TextoSuave, BackColor = Color.Transparent
        };
        lblSub.MouseDown += (_, e) => ArrastarJanela(e);
        Controls.Add(lblSub);

        // ----- Cartão do intervalo -----
        var card = new PainelCartao { Location = new Point(28, 142), Size = new Size(364, 124) };
        Controls.Add(card);

        card.Controls.Add(new Label
        {
            Text = "Intervalo entre cliques", Location = new Point(18, 14), AutoSize = true,
            Font = new Font("Segoe UI", 9.4f, FontStyle.Bold), ForeColor = Color.FromArgb(59, 69, 63), BackColor = Color.White
        });

        _entrada.Location = new Point(18, 43);
        _entrada.Size = new Size(266, 40);
        _entrada.Campo.Text = 1000.ToString("N0", CulturaBr);
        _entrada.Campo.KeyPress += (_, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true; };
        _entrada.Campo.TextChanged += (_, _) => IntervaloDigitado();
        _entrada.Campo.Leave += (_, _) => NormalizarIntervalo();
        _entrada.Campo.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            NormalizarIntervalo();
            _entrada.Campo.SelectAll();
        };
        card.Controls.Add(_entrada);

        card.Controls.Add(new Label
        {
            Text = "ms", Location = new Point(294, 52), AutoSize = true,
            Font = new Font("Segoe UI", 10f), ForeColor = Cores.TextoSuave, BackColor = Color.White
        });

        var btnMais = new BotaoSeta { ParaCima = true, Location = new Point(324, 44), Size = new Size(22, 17) };
        btnMais.Click += (_, _) => AjustarIntervalo(PassoIntervalo);
        card.Controls.Add(btnMais);
        var btnMenos = new BotaoSeta { ParaCima = false, Location = new Point(324, 65), Size = new Size(22, 17) };
        btnMenos.Click += (_, _) => AjustarIntervalo(-PassoIntervalo);
        card.Controls.Add(btnMenos);

        card.Controls.Add(new Label
        {
            Text = "1000 ms = 1 segundo  ·  mínimo 10 ms", Location = new Point(18, 92), AutoSize = true,
            Font = new Font("Segoe UI", 8.6f), ForeColor = Cores.TextoMudo, BackColor = Color.White
        });

        // ----- Botão principal (controle com folga para o halo) -----
        _btnToggle.Location = new Point(24, 283);
        _btnToggle.Size = new Size(372, 68);
        _btnToggle.Click += (_, _) => Alternar();
        Controls.Add(_btnToggle);

        // ----- Status, checkbox e rodapé -----
        _status.Location = new Point(28, 366);
        _status.Size = new Size(364, 42);
        Controls.Add(_status);

        _chkTopo.Text = "Manter esta janela sempre no topo";
        _chkTopo.Location = new Point(28, 430);
        _chkTopo.Size = new Size(364, 22);
        _chkTopo.CheckedChanged += (_, _) => TopMost = _chkTopo.Checked;
        Controls.Add(_chkTopo);

        _lblRodape.Text = "O clique vai para a posição atual do cursor. F6 liga/desliga de qualquer janela.\nO app não clica sobre ele mesmo.";
        _lblRodape.Location = new Point(28, 544);
        _lblRodape.Size = new Size(364, 56);
        _lblRodape.TextAlign = ContentAlignment.MiddleCenter;
        _lblRodape.Font = new Font("Segoe UI", 8.6f);
        _lblRodape.ForeColor = Cores.TextoMudo;
        _lblRodape.BackColor = Color.Transparent;
        _lblRodape.MouseDown += (_, e) => ArrastarJanela(e);
        Controls.Add(_lblRodape);
    }

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ClassStyle |= 0x20000; // CS_DROPSHADOW
            return cp;
        }
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (Width <= 0 || Height <= 0) return;
        using var path = Desenho.Arredondado(new RectangleF(0, 0, Width, Height), 18f);
        Region = new Region(path);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        _hotkeyOk = RegisterHotKey(Handle, HOTKEY_ID, 0, VK_F6);
        if (!_hotkeyOk)
            _lblRodape.Text = "O clique vai para a posição atual do cursor. Atalho F6 indisponível (outra janela usa a tecla).\nO app não clica sobre ele mesmo.";
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        UnregisterHotKey(Handle, HOTKEY_ID);
        base.OnHandleDestroyed(e);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
        {
            Alternar();
            return;
        }
        base.WndProc(ref m);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        Parar();
        _timerUi.Stop();
        base.OnFormClosing(e);
    }

    private void ArrastarJanela(MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        ReleaseCapture();
        SendMessage(Handle, 0xA1, (IntPtr)2, IntPtr.Zero); // WM_NCLBUTTONDOWN / HTCAPTION
    }

    private void Alternar()
    {
        if (_rodando) Parar();
        else Iniciar();
    }

    private void Iniciar()
    {
        if (_rodando) return;
        NormalizarIntervalo();
        _rodando = true;
        Interlocked.Exchange(ref _cliques, 0);
        _cts = new CancellationTokenSource();
        var token = _cts.Token;

        _ = Task.Run(async () =>
        {
            while (!token.IsCancellationRequested)
            {
                if (!MouseHelper.CursorSobreOProprioApp())
                {
                    MouseHelper.CliqueEsquerdo();
                    Interlocked.Increment(ref _cliques);
                }

                var espera = Math.Max(MinIntervalo, _intervaloMs);
                try { await Task.Delay(espera, token); }
                catch (TaskCanceledException) { break; }
            }
        }, token);

        AplicarEstado();
    }

    private void Parar()
    {
        if (!_rodando) return;
        _rodando = false;
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
        AplicarEstado();
    }

    private void AplicarEstado()
    {
        _btnToggle.Texto = _rodando ? "Desligar" : "Ligar";
        _btnToggle.Acento = _rodando ? AcentoBotao.Vermelho : AcentoBotao.Verde;
        _btnToggle.Icone = _rodando ? IconeBotao.Stop : IconeBotao.Play;
        AtualizarStatus();
    }

    private void AtualizarStatus()
    {
        _status.Rodando = _rodando;
        _status.Texto = _rodando ? $"Clicando a cada {_intervaloMs} ms…" : "Parado. Posicione o cursor e aperte F6.";
        _status.Contador = Interlocked.Read(ref _cliques);
    }

    private void IntervaloDigitado()
    {
        var texto = _entrada.Campo.Text;
        if (texto.Any(c => !char.IsDigit(c) && c != '.'))
        {
            var pos = _entrada.Campo.SelectionStart;
            var limpo = new string(texto.Where(c => char.IsDigit(c) || c == '.').ToArray());
            _entrada.Campo.Text = limpo;
            _entrada.Campo.SelectionStart = Math.Min(pos, limpo.Length);
            return;
        }
        if (TentarLerIntervalo(texto, out var valor))
        {
            _intervaloMs = valor;
            AtualizarStatus();
        }
    }

    private static bool TentarLerIntervalo(string texto, out int valor)
    {
        valor = 0;
        var digitos = new string((texto ?? "").Where(char.IsDigit).ToArray());
        if (digitos.Length == 0 || digitos.Length > 7) return false;
        if (!int.TryParse(digitos, NumberStyles.None, CultureInfo.InvariantCulture, out var v)) return false;
        if (v < MinIntervalo || v > MaxIntervalo) return false;
        valor = v;
        return true;
    }

    private void NormalizarIntervalo()
    {
        var digitos = new string((_entrada.Campo.Text ?? "").Where(char.IsDigit).ToArray());
        var valor = _intervaloMs;
        if (int.TryParse(digitos, NumberStyles.None, CultureInfo.InvariantCulture, out var v)) valor = v;
        valor = Math.Clamp(valor, MinIntervalo, MaxIntervalo);
        _intervaloMs = valor;
        var formatado = valor.ToString("N0", CulturaBr);
        if (_entrada.Campo.Text != formatado) _entrada.Campo.Text = formatado;
        AtualizarStatus();
    }

    private void AjustarIntervalo(int delta)
    {
        if (!TentarLerIntervalo(_entrada.Campo.Text, out var atual)) atual = _intervaloMs;
        var valor = Math.Clamp(atual + delta, MinIntervalo, MaxIntervalo);
        _intervaloMs = valor;
        _entrada.Campo.Text = valor.ToString("N0", CulturaBr);
        AtualizarStatus();
    }

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, int vk);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
}
