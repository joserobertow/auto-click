using System.Globalization;
using System.Runtime.InteropServices;

namespace AutoClick;

public sealed class MainForm : Form
{
    private static readonly CultureInfo CulturaBr = new("pt-BR");

    private const int Largura = 416;
    private const int Altura = 288;
    private const int MinIntervalo = 10;
    private const int MaxIntervalo = 600000;
    private const int PassoIntervalo = 100;
    private const int HOTKEY_ID = 1;
    private const int WM_HOTKEY = 0x0312;
    private const int VK_F6 = 0x75;

    private readonly EntradaNumero _entrada = new();
    private readonly BotaoGradiente _btnToggle = new();
    private readonly ContextMenuStrip _menu = new();

    private CancellationTokenSource? _cts;
    private volatile int _intervaloMs = 1000;
    private bool _rodando;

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

        MontarMenu();
        MontarInterface();
        AplicarMenuATodos(this);
        AplicarEstado();
    }

    private void MontarMenu()
    {
        var itemTopo = new ToolStripMenuItem("Manter sempre no topo") { CheckOnClick = true };
        itemTopo.CheckedChanged += (_, _) => TopMost = itemTopo.Checked;

        var itemMin = new ToolStripMenuItem("Minimizar");
        itemMin.Click += (_, _) => WindowState = FormWindowState.Minimized;

        var itemFechar = new ToolStripMenuItem("Fechar");
        itemFechar.Click += (_, _) => Close();

        _menu.Items.Add(itemTopo);
        _menu.Items.Add(new ToolStripSeparator());
        _menu.Items.Add(itemMin);
        _menu.Items.Add(itemFechar);
    }

    private void AplicarMenuATodos(Control raiz)
    {
        raiz.ContextMenuStrip = _menu;
        foreach (Control filho in raiz.Controls) AplicarMenuATodos(filho);
    }

    private void MontarInterface()
    {
        MouseDown += (_, e) => ArrastarJanela(e);

        // ----- Cabeçalho -----
        var logo = new LogoAutoClick { Location = new Point(16, 16), Size = new Size(52, 52) };
        logo.MouseDown += (_, e) => ArrastarJanela(e);
        Controls.Add(logo);

        var lblTitulo = new Label
        {
            Text = "Auto Click", Location = new Point(80, 15), AutoSize = true,
            Font = new Font("Segoe UI", 14.25f, FontStyle.Bold), ForeColor = Cores.TextoEscuro, BackColor = Color.Transparent
        };
        lblTitulo.MouseDown += (_, e) => ArrastarJanela(e);
        Controls.Add(lblTitulo);

        var lblSub = new Label
        {
            Text = "Clique automático com o botão esquerdo do mouse", Location = new Point(81, 46), AutoSize = true,
            Font = new Font("Segoe UI", 9.4f), ForeColor = Cores.TextoSuave, BackColor = Color.Transparent
        };
        lblSub.MouseDown += (_, e) => ArrastarJanela(e);
        Controls.Add(lblSub);

        // ----- Cartão do intervalo -----
        var card = new PainelCartao { Location = new Point(16, 84), Size = new Size(384, 110) };
        card.MouseDown += (_, e) => ArrastarJanela(e);
        Controls.Add(card);

        var lblIntervalo = new Label
        {
            Text = "Intervalo entre cliques", Location = new Point(17, 12), AutoSize = true,
            Font = new Font("Segoe UI", 9.4f, FontStyle.Bold), ForeColor = Color.FromArgb(59, 69, 63), BackColor = Color.White
        };
        lblIntervalo.MouseDown += (_, e) => ArrastarJanela(e);
        card.Controls.Add(lblIntervalo);

        _entrada.Location = new Point(17, 37);
        _entrada.Size = new Size(280, 40);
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

        var lblMs = new Label
        {
            Text = "ms", Location = new Point(314, 48), AutoSize = true,
            Font = new Font("Segoe UI", 10f), ForeColor = Cores.TextoSuave, BackColor = Color.White
        };
        lblMs.MouseDown += (_, e) => ArrastarJanela(e);
        card.Controls.Add(lblMs);

        var btnMais = new BotaoSeta { ParaCima = true, Location = new Point(346, 38), Size = new Size(22, 17) };
        btnMais.Click += (_, _) => AjustarIntervalo(PassoIntervalo);
        card.Controls.Add(btnMais);
        var btnMenos = new BotaoSeta { ParaCima = false, Location = new Point(346, 59), Size = new Size(22, 17) };
        btnMenos.Click += (_, _) => AjustarIntervalo(-PassoIntervalo);
        card.Controls.Add(btnMenos);

        var lblDica = new Label
        {
            Text = "1000 ms = 1 segundo  ·  mínimo 10 ms", Location = new Point(17, 85), AutoSize = true,
            Font = new Font("Segoe UI", 8.6f), ForeColor = Cores.TextoMudo, BackColor = Color.White
        };
        lblDica.MouseDown += (_, e) => ArrastarJanela(e);
        card.Controls.Add(lblDica);

        // ----- Botão principal (controle com folga para o halo) -----
        _btnToggle.Location = new Point(12, 204);
        _btnToggle.Size = new Size(392, 68);
        _btnToggle.AccessibleName = "Ligar ou desligar (F6)";
        _btnToggle.Click += (_, _) => Alternar();
        Controls.Add(_btnToggle);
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
        using var path = Desenho.Arredondado(new RectangleF(0, 0, Width, Height), 16f);
        Region = new Region(path);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        RegisterHotKey(Handle, HOTKEY_ID, 0, VK_F6);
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
        _cts = new CancellationTokenSource();
        var token = _cts.Token;

        _ = Task.Run(async () =>
        {
            while (!token.IsCancellationRequested)
            {
                if (!MouseHelper.CursorSobreOProprioApp())
                    MouseHelper.CliqueEsquerdo();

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
            _intervaloMs = valor;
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
    }

    private void AjustarIntervalo(int delta)
    {
        if (!TentarLerIntervalo(_entrada.Campo.Text, out var atual)) atual = _intervaloMs;
        var valor = Math.Clamp(atual + delta, MinIntervalo, MaxIntervalo);
        _intervaloMs = valor;
        _entrada.Campo.Text = valor.ToString("N0", CulturaBr);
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
