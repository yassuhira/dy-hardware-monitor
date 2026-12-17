# Roteiro de testes — Sprint 2 (overlay)

Pré-requisito: `git pull` na pasta do projeto e
`dotnet run --project src\DYHardwareMonitor.App`.

## Clique atravessa
- [ ] Clique no cadeado 🔓 da barra: ele vira 🔒 e os cliques passam a
      atravessar a barra (teste clicando num ícone ou janela atrás dela).
- [ ] Com o clique atravessando, clique no próprio cadeado 🔒: ele volta
      a 🔓 e a barra volta a responder ao mouse.
- [ ] Trave de novo e aperte **Ctrl+Shift+L**: também destrava.
- [ ] Abra a visualização completa e trave: o painel recolhe para a
      barra sozinho, sem ficar bloqueando a tela.
- [ ] Trave de novo e destrave pelo menu do ícone na bandeja do sistema
      (perto do relógio): "Clique atravessa a barra".

## Atalho global e bandeja
- [ ] Com outro aplicativo em foco (navegador, jogo em janela sem bordas),
      **Ctrl+Shift+H** oculta a barra; apertando de novo, ela volta.
- [ ] O ícone do DY aparece na bandeja; clique duplo nele mostra/oculta.
- [ ] Menu da bandeja: mostrar/ocultar, clique atravessa, centralizar no
      topo e sair funcionam.
- [ ] O X da barra apenas oculta: o ícone continua na bandeja, com aviso
      na primeira vez, e Ctrl+Shift+H traz a barra de volta. Sair pelo
      menu da bandeja fecha o aplicativo de verdade.

## Posição, monitores e DPI
- [ ] Arraste a barra para outro lugar, feche e abra de novo: ela volta
      na posição salva.
- [ ] Com dois monitores, arraste a barra para o segundo, feche e abra:
      ela volta no segundo monitor.
- [ ] "Centralizar no topo deste monitor" (bandeja) centraliza no monitor
      onde a barra está.
- [ ] Com escala do Windows em 125% ou 150%, a barra mantém tamanho e
      nitidez ao arrastar entre monitores de escalas diferentes.
- [ ] Desconecte o monitor onde a barra estava (se possível): ela não
      fica perdida fora da tela ao reabrir.

## Suspensão
- [ ] Suspenda o Windows com a barra aberta e volte: a barra continua
      visível, no lugar, e os valores voltam a atualizar.

## Jogo
- [ ] Em jogo **em janela sem bordas**, a barra fica por cima e o clique
      atravessa não atrapalha o jogo.
- [ ] Em jogo **em tela cheia exclusiva**, a barra pode sumir atrás do
      jogo (limitação conhecida e documentada, sem injeção).
