using System.Globalization;
using System.Runtime.InteropServices;

namespace AutoClick;

public sealed class MainForm : Form
{
    private static readonly CultureInfo CulturaBr = new("pt-BR");

    private const int Largura = 125;
    private const int Altura = 86;
    private const int MinMinutos = 1;
    private const int MaxMinutos = 1440;
    private const int PassoMinutos = 1;
    private const int MsPorMinuto = 60000;
    private const int HOTKEY_ID = 1;
    private const int WM_HOTKEY = 0x0312;
    private const int WM_GETMINMAXINFO = 0x0024;
    private const int VK_F6 = 0x75;

    private readonly EntradaNumero _entrada = new();
    private readonly BotaoGradiente _btnToggle = new();
    private readonly ContextMenuStrip _menu = new();

    private CancellationTokenSource? _cts;
    private volatile int _intervaloMs = MsPorMinuto;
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
        var logo = new LogoAutoClick { Location = new Point(7, 5), Size = new Size(16, 16) };
        logo.MouseDown += (_, e) => ArrastarJanela(e);
        Controls.Add(logo);

        var lblTitulo = new Label
        {
            Text = "Auto Click", Location = new Point(27, 4), AutoSize = true,
            Font = new Font("Segoe UI", 9.75f, FontStyle.Bold), ForeColor = Cores.TextoEscuro, BackColor = Color.Transparent
        };
        lblTitulo.MouseDown += (_, e) => ArrastarJanela(e);
        Controls.Add(lblTitulo);

        // ----- Campo de intervalo -----
        _entrada.Compacto = true;
        _entrada.Location = new Point(7, 26);
        _entrada.Size = new Size(72, 24);
        _entrada.Campo.Text = 1.ToString("N0", CulturaBr);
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
        Controls.Add(_entrada);

        var lblUnidade = new Label
        {
            Text = "m", Location = new Point(86, 31), AutoSize = true,
            Font = new Font("Segoe UI", 7.5f), ForeColor = Cores.TextoSuave, BackColor = Color.Transparent
        };
        lblUnidade.MouseDown += (_, e) => ArrastarJanela(e);
        Controls.Add(lblUnidade);

        var btnMais = new BotaoSeta { ParaCima = true, Compacto = true, Location = new Point(103, 27), Size = new Size(15, 10) };
        btnMais.Click += (_, _) => AjustarIntervalo(PassoMinutos);
        Controls.Add(btnMais);
        var btnMenos = new BotaoSeta { ParaCima = false, Compacto = true, Location = new Point(103, 39), Size = new Size(15, 10) };
        btnMenos.Click += (_, _) => AjustarIntervalo(-PassoMinutos);
        Controls.Add(btnMenos);

        // ----- Botão principal (controle com folga para o halo) -----
        _btnToggle.Compacto = true;
        _btnToggle.Location = new Point(5, 54);
        _btnToggle.Size = new Size(115, 30);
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
        using var path = Desenho.Arredondado(new RectangleF(0, 0, Width, Height), 10f);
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
        if (m.Msg == WM_GETMINMAXINFO && m.LParam != IntPtr.Zero)
        {
            // O Windows impõe largura mínima (~136 px) às janelas; reduz o mínimo rastreado para caber 125 px.
            var info = Marshal.PtrToStructure<MinMaxInfo>(m.LParam);
            info.ptMinTrackSize.X = 1;
            info.ptMinTrackSize.Y = 1;
            Marshal.StructureToPtr(info, m.LParam, false);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct PontoNativo
    {
        public int X;
        public int Y;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MinMaxInfo
    {
        public PontoNativo ptReserved;
        public PontoNativo ptMaxSize;
        public PontoNativo ptMaxPosition;
        public PontoNativo ptMinTrackSize;
        public PontoNativo ptMaxTrackSize;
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

                var espera = Math.Max(1, _intervaloMs);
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
        if (TentarLerMinutos(texto, out var minutos))
            _intervaloMs = minutos * MsPorMinuto;
    }

    private static bool TentarLerMinutos(string texto, out int minutos)
    {
        minutos = 0;
        var digitos = new string((texto ?? "").Where(char.IsDigit).ToArray());
        if (digitos.Length == 0 || digitos.Length > 7) return false;
        if (!int.TryParse(digitos, NumberStyles.None, CultureInfo.InvariantCulture, out var v)) return false;
        if (v < MinMinutos || v > MaxMinutos) return false;
        minutos = v;
        return true;
    }

    private void NormalizarIntervalo()
    {
        var digitos = new string((_entrada.Campo.Text ?? "").Where(char.IsDigit).ToArray());
        var minutos = _intervaloMs / MsPorMinuto;
        if (int.TryParse(digitos, NumberStyles.None, CultureInfo.InvariantCulture, out var v)) minutos = v;
        minutos = Math.Clamp(minutos, MinMinutos, MaxMinutos);
        _intervaloMs = minutos * MsPorMinuto;
        var formatado = minutos.ToString("N0", CulturaBr);
        if (_entrada.Campo.Text != formatado) _entrada.Campo.Text = formatado;
    }

    private void AjustarIntervalo(int deltaMinutos)
    {
        if (!TentarLerMinutos(_entrada.Campo.Text, out var atual)) atual = _intervaloMs / MsPorMinuto;
        var minutos = Math.Clamp(atual + deltaMinutos, MinMinutos, MaxMinutos);
        _intervaloMs = minutos * MsPorMinuto;
        _entrada.Campo.Text = minutos.ToString("N0", CulturaBr);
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
