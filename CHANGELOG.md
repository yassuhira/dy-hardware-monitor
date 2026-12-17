# Changelog

## Não lançado — PresentMon embutido
- O PresentMon oficial da Intel agora vai dentro do próprio executável
  e é extraído automaticamente para a pasta de dados na primeira
  abertura. O FPS funciona sem a pasta tools ao lado; se ela existir,
  continua tendo prioridade.

## Não lançado — aviso de FPS sem administrador
- Quando o FPS está sem leitura e o aplicativo não está como
  administrador, o painel agora diz isso explicitamente em vez de
  mandar baixar o PresentMon de novo.

## Não lançado — FPS mais resistente e barra de rolagem
- O leitor de FPS tenta iniciar o PresentMon de novo a cada poucos
  segundos se ele não estava ao lado do executável ou encerrou, em vez
  de desistir na primeira tentativa.
- Barra de rolagem do painel no estilo do aplicativo: fina, arredondada
  e turquesa, sem o visual padrão do Windows.

## Não lançado — instância única
- Abrir o aplicativo de novo não cria outra cópia: a segunda tentativa
  apenas traz a barra existente para a frente.

## Não lançado — executável único
- A pedido do dono do produto, a publicação agora gera um único
  DYHardwareMonitor.exe autossuficiente, sem pasta de DLLs ao lado.

## Não lançado — download em qualquer PC
- Fluxo de publicação no GitHub Actions: gera o pacote portátil
  win-x64 autossuficiente e, ao criar uma tag de versão, publica o zip
  na página de Releases do repositório para baixar em qualquer PC.

## Não lançado — ícone do aplicativo
- Identidade visual própria: DY com linha de pulso em degradê
  turquesa/violeta sobre vidro escuro, no executável, na janela e na
  bandeja do sistema.

## Correção — clock da CPU não aparecia
- Feedback da demo: o clock da CPU ficou em N/D. A seleção de sensores
  foi ampliada e, sem sensor de clock exposto, o valor vem do Windows
  via WMI (CurrentClockSpeed), atualizado a cada 2 segundos.

## Não lançado — v1.0: clocks, watts e ventoinhas
- Cartão no painel com clock médio da CPU em GHz, clock da GPU em MHz,
  consumo de CPU e GPU em watts e maior rotação de ventoinha exposta.
  Sem sensor correspondente, o valor é N/D, nunca inventado.

## Não lançado — painel mais compacto
- Feedback da demo: a visualização completa estava alta demais. Cartões
  e gráficos mais compactos e altura do painel limitada à tela, com
  rolagem interna quando necessário.

## Não lançado — v1.0: FPS, frametime e 1% low
- Cápsula FPS na barra e cartão no painel com frametime médio, 1% low e
  aplicativo medido, via PresentMon (Intel) lendo eventos ETW do Windows,
  sem injeção no jogo.
- Script `scripts/baixar-presentmon.ps1` baixa o PresentMon oficial para
  a pasta tools. Sem ele, FPS aparece como N/D com a instrução no painel.

## Correção — aplicativo não abria após a Sprint 4
- A troca da cor de destaque tentava alterar o pincel congelado do XAML,
  o que derrubava o aplicativo na abertura. Agora o pincel é substituído
  via recurso dinâmico, e erros inesperados são registrados em
  `%AppData%\DYHardwareMonitor\erro.log` com aviso na tela.

## 0.1.0 — Sprint 4: ajustes e MVP
- Aba Ajustes com persistência local: velocidade de atualização
  (500/750/1000 ms), opacidade, cor de destaque (turquesa, azul, âmbar),
  mostrar ou ocultar rede na barra, ligar/desligar o ping e reduzir
  animações.
- Script de pacote portátil win-x64 autossuficiente em
  `scripts/publicar-portatil.ps1`, sem instalação.
- MVP v0.1 completo: barra overlay, sensores reais, rede, processos,
  armazenamento, Meu PC, alertas, bandeja e atalhos.

## Não lançado — Sprint 3: dados reais completos
- Processos que mais consomem reais, agrupados por nome, com % de CPU
  medida entre coletas e memória em GB.
- Armazenamento real por unidade (usado, livre e %).
- Tela "Meu PC" com detecção real via WMI: processador com núcleos e
  threads, placa de vídeo com VRAM e driver, memória com módulos,
  tipo e velocidade, placa-mãe e resumo de armazenamento. Sem números
  de série em nenhum lugar.
- Alertas com histerese, espera de 5 minutos e histórico no painel para
  temperatura de CPU/GPU, RAM e armazenamento.
- Nenhum dado de exemplo resta na interface.

## Não lançado — X oculta para a bandeja
- Feedback da demo: o X fechava o aplicativo e sumia da bandeja. Agora o
  X apenas oculta a barra, mantendo o aplicativo suspenso na bandeja,
  com aviso na primeira vez. Fechar de verdade é pelo menu da bandeja.

## Não lançado — cadeado continua clicável com a barra travada
- Feedback da demo da Sprint 2: ao apertar o cadeado, a barra ficava
  bloqueada sem caminho óbvio de volta. Agora o clique atravessa tudo,
  exceto o próprio cadeado, que destrava com um clique. Travar com a
  visualização completa aberta também recolhe o painel para a barra,
  para o painel nunca ficar bloqueando a tela.

## Não lançado — Sprint 2: comportamento de overlay
- Clique atravessa a barra pelo cadeado 🔓/🔒, com volta garantida pelo
  atalho Ctrl+Shift+L ou pelo menu da bandeja.
- Atalho global Ctrl+Shift+H mostra/oculta a barra de qualquer aplicativo.
- Ícone na bandeja do sistema com menu completo e clique duplo.
- Posição da barra salva localmente e restaurada, com limite à área
  visível; centralizar no topo pelo menu da bandeja.
- DPI por monitor (PerMonitorV2) e recuperação ao voltar de suspensão ou
  mudar a configuração de telas.

## Não lançado — rede sem atraso e ícone de visualização completa
- Feedback da demo: a velocidade de rede divergia do Gerenciador de
  Tarefas porque a interpolação visual atrasava o número em rajadas.
  Rede agora mostra a medição mais recente, e valores abaixo de 1 Mbps
  ganham duas casas decimais.
- O botão que abre a visualização completa trocou a seta pelo ícone de
  expandir (⛶), com dica explicando a ação.

## Não lançado — uso de GPU alinhado ao Gerenciador de Tarefas
- Feedback da demo com GTX 1660 Ti: a barra marcava 30% de GPU contra 15%
  do Gerenciador de Tarefas. Causa: sensor "GPU Core" (utilização geral do
  chip) contra motor 3D do Windows. A seleção agora prefere "D3D 3D".

## Não lançado — organização da barra (feedback do dono do produto)
- Barra reorganizada em cápsulas de métricas com respiro entre elas, sem
  nome do aplicativo nem selo competindo com os números; RAM resumida ao
  percentual na barra (detalhe em GB fica no painel), rede em formato
  compacto e botão de expandir como seta.

## Não lançado — monitoramento de rede (pedido após a Sprint 1)
- Velocidade atual de download e upload em Mbps na barra (métrica REDE) e
  no painel, medida pelos contadores da interface de rede ativa.
- Ping de latência atualizado a cada 5 segundos, total baixado/enviado na
  sessão e nome do adaptador no painel.

## Não lançado — calibragem da fluidez
- Feedback da demo: 500 ms ficou rápido demais. Coleta ajustada para
  750 ms e interpolação visual mais lenta, buscando o meio-termo entre
  resposta e leitura confortável.

## Não lançado — fluidez da atualização (feedback da demo da Sprint 1)
- Coleta de sensores a cada 500 ms (antes 1 s), com cache curto no
  provedor para não reler o hardware em excesso.
- Valores exibidos interpolados a cada 50 ms em direção à leitura mais
  recente: a barra se move de forma suave em vez de pular a cada segundo.

## Não lançado — Sprint 1 (sensores reais)
- Uso e temperatura reais de CPU/GPU e VRAM via LibreHardwareMonitorLib
  0.9.6, com seleção de sensores por fabricante e `N/D` para sensor
  ausente, nunca valor inventado.
- RAM real via API do Windows (GlobalMemoryStatusEx).
- Coleta fora da thread de UI; selo "SENSORES REAIS" e aviso de
  administrador quando necessário para temperaturas.
- Testes automatizados da seleção de sensores e roteiro de teste manual
  da Sprint 1.

## Não lançado — polimento visual da Sprint 0
- Abas redesenhadas como controle segmentado (feedback do dono do produto:
  botões em pílula com contorno não agradaram); botões de ação com cantos
  arredondados moderados.
- Efeitos e animações: entrada suave da barra, expandir/recolher e troca de
  abas animados, ponto de status pulsante, brilho do logo, gradientes de
  vidro, mini-gráficos com glow e microinterações de hover/clique.
- Documento de design e efeitos (`docs/design-efeitos.md`) com regras de
  movimento e orçamento de desempenho.

## Não lançado — Sprint 0 (fundação)
- Estrutura da solução: App (WPF), Core, Sensors e Tests (xUnit).
- Modelos de snapshot, processos, armazenamento e peças do PC, sem nenhum
  campo de número de série.
- Regras de alerta, histórico de 60 segundos e formatação pt-BR com `N/D`
  para sensor indisponível.
- Provedor de dados simulados identificado (`MockSensorProvider`).
- Barra superior e painel expandido com abas Monitoramento e Meu PC,
  armazenamento atual por unidade e copiar especificações.
- Documentação inicial: README, decisões, limitações, manual e roteiro de
  teste manual da Sprint 0.
