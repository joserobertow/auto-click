# Changelog — Auto Click

## [1.0.3] — 2026-12-17

- Intervalo agora é configurado em **minutos** (unidade "m" no lugar de "ms"): padrão 1 minuto, faixa de 1 a 1.440 minutos (24 h).
- Setas ▲▼ ajustam de 1 em 1 minuto; digitação aceita minutos inteiros com formatação pt-BR (`1.440`).
- Conversão interna para milissegundos (`min × 60.000`) mantém o loop de clique inalterado.

## [1.0.2] — 2026-12-17

- Mini widget: janela reduzida para 125×86 (30% do tamanho da 1.0.1).
- Layout mínimo: cabeçalho compacto (logo + título), campo de intervalo com "ms" e setas ▲▼, e botão principal "Ligar (F6)" / "Desligar (F6)".
- Fontes, bordas, setas e botão adaptados para o tamanho reduzido.
- Contorno da largura mínima do Windows via `WM_GETMINMAXINFO`.

## [1.0.1] — 2026-12-17

- Interface compacta (416×288): mantém apenas o cabeçalho, o cartão de intervalo e o botão principal.
- Removidos a barra de título própria, o painel de status/contador, o checkbox de topo e o rodapé.
- Menu de contexto (botão direito) com "Manter sempre no topo", "Minimizar" e "Fechar".

## [1.0.0] — 2026-12-17

- Versão inicial pública.
- Clique automático com o botão esquerdo no intervalo configurável (10 ms a 600.000 ms), sem mover o mouse.
- Botão Ligar/Desligar, atalho global F6, contador de cliques e barra de status.
- Opção "Manter esta janela sempre no topo".
- Proteção: não clica quando o cursor está sobre a própria janela.
- Nova interface baseada em mockup: janela sem borda 420×620 com cantos arredondados, logo personalizado, cartão de intervalo, campo com setas ▲▼, botão em gradiente (verde/vermelho) e checkbox estilizado.
- Ícone próprio (`app.ico`) no executável, na barra de título e na barra de tarefas.
