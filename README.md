# Auto Click — clique automático para Windows

Aplicativo desktop simples para Windows 10/11 que **clica sozinho com o botão esquerdo do mouse** no intervalo que você escolher, **sem mover o cursor**. Ideal para jogos, formulários ou tarefas repetitivas.

## Baixar

Baixe o executável na página de releases:

**[⬇️ Baixar Auto Click.exe](https://github.com/joserobertow/auto-click/releases/latest)**

> O arquivo é um `.exe` único e autocontido (não precisa instalar .NET). Por não ter assinatura digital, o Windows pode exibir o aviso do SmartScreen: clique em **Mais informações → Executar assim mesmo**.

## Como usar

1. Abra o **Auto Click**.
2. Escolha o **intervalo entre cliques** em milissegundos (`1000 ms = 1 segundo`, mínimo `10 ms`). Use as setas ▲▼ (passo de 100 ms) ou digite o valor.
3. Posicione o cursor onde deseja clicar e clique em **▶ Ligar** — ou aperte **F6** de qualquer janela/programa.
4. Para parar, clique em **⏹ Desligar** ou aperte **F6** novamente.
5. Para fechar, clique com o **botão direito** na janela → **Fechar** (ou use `Alt+F4`).

O clique é enviado para a **posição atual do cursor**; o app não move o mouse. Se o cursor estiver em cima da própria janela do Auto Click, ele **não clica** (proteção para não acionar os próprios botões).

## Recursos

- **Clique só do botão esquerdo** (pressiona e solta), sem deslocar o cursor.
- **Atalho global F6** para ligar/desligar com qualquer programa em foco.
- **Intervalo ajustável ao vivo** (10 ms a 600.000 ms), com formatação pt-BR (`1.000`).
- Interface compacta: janela 416×288 sem borda, cantos arredondados, logo/ícone personalizado, botão em gradiente (verde ligar / vermelho desligar) e cartão de intervalo estilizado.
- Arrastar pela janela (cabeçalho ou cartão).
- Menu de contexto (botão direito): **Manter sempre no topo**, **Minimizar** e **Fechar**.
- **Não move o mouse** e ignora cliques quando o cursor está sobre a janela do app.

## Tecnologia

- **C# / .NET 8 + Windows Forms** (WinForms) — executável único `win-x64` autocontido, publicado com `PublishSingleFile`.
- **SendInput** (Win32) para enviar `MOUSEEVENTF_LEFTDOWN` / `MOUSEEVENTF_LEFTUP` com `dx = dy = 0`.
- **RegisterHotKey** para o atalho global F6.
- **GDI+** para o desenho vetorial da interface e do logo (`app.ico` / `app.png`).

## Compilar

Pré-requisito: [.NET SDK 8](https://dotnet.microsoft.com/download/dotnet/8.0).

```powershell
# Executar em desenvolvimento
dotnet run --project AutoClick.csproj -c Release

# Publicar executável único para distribuir
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -p:DebugSymbols=false -o publish
```

O executável gerado é `publish\AutoClick.exe` (distribuído na release como `Auto Click.exe`).

## Estrutura do projeto

```text
.
├── AutoClick.csproj       # projeto .NET 8 WinForms (gera AutoClick.exe)
├── Program.cs             # ponto de entrada (DPI, estilos visuais)
├── MainForm.cs            # janela compacta sem borda 416x288, lógica do clique, F6, intervalo e menu de contexto
├── MouseHelper.cs         # SendInput (clique esquerdo) + detecção de cursor sobre o próprio app
├── Desenho.cs             # paleta de cores, caminhos arredondados e mouse vetorial
├── ControlesVisuais.cs    # cartão arredondado, logo 52px e botão seta
├── ControlesDados.cs      # campo de intervalo estilizado
├── BotaoGradiente.cs      # botão principal em gradiente (Ligar/Desligar) com halo e ícone
├── app.ico / app.png      # ícone do executável/janela e logo exibido no cabeçalho
├── README.md
├── CHANGELOG.md
└── LICENSE
```

## Limitações conhecidas

- Apenas Windows 10/11 64 bits.
- Clica somente com o **botão esquerdo** (não há opção de botão direito/duplo clique).
- Cliques em programas executados como **administrador** podem ser bloqueados pelo Windows (UIPI) se o Auto Click não estiver elevado.
- O executável não é assinado digitalmente.

## Licença

MIT — veja [`LICENSE`](LICENSE).
