# Limitações conhecidas

## Sprint 1
- CPU, GPU, VRAM e RAM são **reais** (selo "SENSORES REAIS"). Processos,
  armazenamento e peças ainda são exemplo identificado; detecção real na
  Sprint 3.
- Temperaturas podem exigir administrador, dependendo do hardware/driver.
  Sem permissão, a métrica aparece como `N/D` e a interface avisa.
- Ainda não há click-through, atalho global nem bandeja do sistema
  (Sprint 2).
- A barra pode ser arrastada e fechada pelo botão ✕.
- Posição inicial fixa no topo/centro do monitor principal; posição
  configurável e múltiplos monitores: Sprint 2.
- Sem tela de configurações nem persistência (Sprint 4).

## FPS e frametime
- A medição usa o PresentMon oficial da Intel, que lê eventos ETW do
  Windows. Nada é injetado no jogo.
- Requer o executável em `tools\PresentMon.exe` (script
  `scripts/baixar-presentmon.ps1`) e, em geral, executar o DY como
  administrador. Sem isso, o FPS aparece como `N/D`.
- O aplicativo medido é o que mais apresenta quadros no momento,
  ignorando área de trabalho e o próprio DY.

## Medição da GPU
- O uso de GPU exibido é o do **motor 3D (D3D 3D)**, o mesmo critério do
  Gerenciador de Tarefas do Windows. Ferramentas como MSI Afterburner
  mostram a utilização geral do chip, que costuma marcar mais alto; os dois
  números estão certos, medem coisas diferentes.
- A VRAM usada pode diferir um pouco da "memória dedicada" do Gerenciador
  de Tarefas, porque a biblioteca de sensores soma alocações que o Windows
  separa entre dedicada e compartilhada.

## Rede
- Download/upload são medidos na interface ativa com gateway (cabo ou
  Wi-Fi). Com VPN ou vários adaptadores, a medição pode refletir o
  adaptador escolhido; a seleção manual entra nas configurações.
- A velocidade é a média do intervalo de coleta (750 ms); o Gerenciador
  de Tarefas usa janela de 1 segundo. Em rajadas curtas, os dois números
  podem diferir por alguns instantes e convergir em seguida.
- O ping mede a latência até um resolvedor público (1.1.1.1) a cada
  5 segundos. É a única medição que gera tráfego externo, mínimo; a opção
  de desligar entra nas configurações da Sprint 4. Sem internet, o ping
  aparece como `N/D`.

## Produto (todas as fases)
- Sobre jogo em **fullscreen exclusivo**, a barra pode não aparecer. Use o
  modo janela sem bordas (borderless). Não usamos injeção em jogos.
- Alguns sensores de temperatura exigem permissão de administrador ou não
  são expostos pelo hardware/driver. Nesses casos o aplicativo mostra `N/D`
  e explica o motivo, em vez de inventar um valor.
- Peças de notebook e de PC de fabricante podem não ser totalmente
  identificáveis; o que não for detectado aparece como `N/D`.
