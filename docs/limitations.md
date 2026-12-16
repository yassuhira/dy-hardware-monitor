# Limitações conhecidas

## Sprint 0
- Todos os valores são **simulados** (selo "SIMULADO" na barra) e as peças
  exibidas são um exemplo. Sensores reais: Sprint 1. Detecção real das
  peças e do armazenamento: Sprint 3.
- Ainda não há click-through, atalho global nem bandeja do sistema
  (Sprint 2). A barra pode ser arrastada e fechada pelo botão ✕.
- Posição inicial fixa no topo/centro do monitor principal; posição
  configurável e múltiplos monitores: Sprint 2.
- Sem tela de configurações nem persistência (Sprint 4).

## Produto (todas as fases)
- Sobre jogo em **fullscreen exclusivo**, a barra pode não aparecer. Use o
  modo janela sem bordas (borderless). Não usamos injeção em jogos.
- Alguns sensores de temperatura exigem permissão de administrador ou não
  são expostos pelo hardware/driver. Nesses casos o aplicativo mostra `N/D`
  e explica o motivo, em vez de inventar um valor.
- Peças de notebook e de PC de fabricante podem não ser totalmente
  identificáveis; o que não for detectado aparece como `N/D`.
