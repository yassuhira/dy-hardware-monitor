# Manual do usuário — DY Hardware Monitor

> Versão da Sprint 1: CPU, GPU, VRAM e RAM reais, com selo
> "SENSORES REAIS". Processos, armazenamento e peças ainda são exemplo
> identificado. Este manual cresce a cada sprint.

## Abrir e fechar
Execute o aplicativo e a barra aparece no topo da tela com uma entrada
suave. Feche pelo botão ✕ na barra. Arraste a barra para reposicioná-la.
Expandir, recolher e trocar de aba têm transições animadas; o ponto
colorido de estado pulsa discretamente.

## Ler a barra
Da esquerda para a direita: uso e temperatura da **CPU**, uso e temperatura
da **GPU**, **VRAM** usada/total e **RAM** em % e GB. A cor da temperatura
indica o estado: verde normal, âmbar atenção, vermelho crítico. O ponto
colorido resume o estado geral. Se uma temperatura aparecer como `N/D`,
execute o aplicativo como administrador: alguns sensores exigem essa
permissão.

## Painel expandido
Clique em **Expandir** para abrir o painel e **Recolher** para voltar só à
barra.

- **Monitoramento:** cartões de CPU, GPU, RAM e temperatura com gráfico dos
  últimos 60 segundos, cartão de rede com download, upload, ping e total
  da sessão, armazenamento atual por unidade (usado, livre e %) e os
  processos que mais consomem. A barra também mostra a velocidade atual de
  download e upload na métrica REDE.
- **Meu PC:** processador, placa de vídeo, memória RAM, placa-mãe e
  armazenamento detectados, com botão para copiar as especificações em
  texto. Nenhum número de série é exibido ou copiado.

## Alertas
Temperatura de CPU/GPU acima de 85 °C, RAM acima de 90% e armazenamento
acima de 85% geram alerta no painel, com histórico dos recentes. O mesmo
alerta não repete em menos de 5 minutos nem oscila quando o valor fica em
volta do limite.

## Overlay: travar, ocultar e posição
- **Cadeado 🔓/🔒:** trava a barra para o clique atravessar até o jogo ou
  aplicativo atrás dela. O cadeado continua clicável para destravar;
  **Ctrl+Shift+L** e o menu da bandeja também funcionam.
- **Ctrl+Shift+H:** mostra ou oculta a barra de qualquer aplicativo.
- **Bandeja do sistema:** clique duplo mostra/oculta; o menu traz as ações
  acima, centralizar no topo do monitor atual e sair.
- **Botão X:** apenas oculta a barra; o aplicativo continua na bandeja.
  Para fechar de verdade, menu da bandeja > **Sair**.
- A posição da barra é lembrada entre aberturas, inclusive em outro
  monitor. Em jogo em janela sem bordas a barra fica por cima; em tela
  cheia exclusiva ela pode ficar atrás do jogo.
