# Design e efeitos visuais

Pedido do dono do produto após a demo da Sprint 0: visual bonito, fluido e
com efeitos, sem comprometer desempenho nem leitura rápida.

## Efeitos implementados (polimento da Sprint 0)
- **Entrada suave:** a barra desliza de cima com fade ao abrir (420 ms,
  easing cúbico).
- **Expandir/recolher animado:** o painel entra e sai com fade + deslize
  curto (200–300 ms), sem corte seco.
- **Transição de abas:** Monitoramento e Meu PC entram com fade + subida
  leve (260 ms).
- **Ponto de status pulsante:** respiração discreta do indicador de estado,
  com brilho.
- **Brilho do logo:** o selo DY tem glow no gradiente da marca, pulsando
  lentamente.
- **Gradientes de vidro:** barra e painel usam gradiente escuro sutil em
  vez de cor chapada, reforçando o efeito glass.
- **Mini-gráficos com brilho:** cada sparkline tem glow na cor da métrica.
- **Microinterações:** cartões destacam a borda ao passar o mouse; botões
  reagem a hover e clique.

## Regras de movimento (motion design)
1. Animação serve para orientar o olhar, nunca para atrasar a leitura:
   transições entre 180 ms e 420 ms, sempre com easing suave.
2. Nada de animação infinita chamativa: só pulso discreto de status e logo,
   em ritmo lento.
3. Desempenho é requisito: efeitos usam transformações e opacidade
   (aceleradas por GPU no WPF) e não podem elevar o consumo do aplicativo
   acima das metas do PRD. Medir na Sprint 4.
4. Acessibilidade: a Sprint 4 adiciona a opção "reduzir animações" nas
   configurações, respeitando também a preferência do Windows quando
   possível.

## Ajuste de botões (feedback do dono do produto)
Os botões de aba em formato de pílula com contorno foram substituídos por um
**controle segmentado**: um trilho único de vidro com dois segmentos, o
selecionado preenchido pelo gradiente da marca e o outro apenas com texto
discreto. Os botões de ação também perderam o formato de pílula e usam
cantos arredondados moderados (10 px), mais próximos de um aplicativo
desktop moderno.

## Fluidez dos números
Coleta de sensores a cada 750 ms e interpolação visual dos valores a cada
50 ms em direção à leitura mais recente. O número exibido nunca ultrapassa
a leitura real: ele apenas caminha suavemente até ela, eliminando o efeito
de pulo de segundo em segundo sem inventar dado.

## Organização da barra
Com cinco métricas (CPU, GPU, VRAM, RAM e rede), a barra usa cápsulas
separadas por respiro, logo compacto sem nome do aplicativo, sem selo de
origem dos dados (o aviso fica no painel) e ações como ícones. Cada
métrica mostra só o essencial na barra; o detalhe vive no painel.

## Ideias futuras de design (backlog)
- Transição suave dos números da barra ao mudar de valor.
- Barra de armazenamento animando até o percentual ao abrir o painel.
- Tema com cor de destaque personalizável refletida nos efeitos.
- Modo mini com animação própria de recolhimento.
