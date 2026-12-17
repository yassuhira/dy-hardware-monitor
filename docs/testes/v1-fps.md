# Roteiro de testes — v1.0 FPS e frametime

## Preparação (uma vez)
1. Na pasta do projeto:
   `powershell -ExecutionPolicy Bypass -File scripts\baixar-presentmon.ps1`
2. Abra o DY Hardware Monitor **como administrador** (o PresentMon lê
   eventos ETW do Windows; sem administrador pode não capturar).

## Testes
- [ ] Sem jogo aberto, a cápsula FPS mostra `N/D` ou o aplicativo em foco.
- [ ] Dentro de um jogo, a cápsula FPS mostra os quadros por segundo,
      comparáveis ao contador do próprio jogo ou da Steam.
- [ ] No painel, o cartão FPS mostra frametime em ms e 1% low; em
      60 FPS estáveis, frametime perto de 16,7 ms.
- [ ] Ao travar a taxa do jogo em 30 FPS, a cápsula acompanha perto de 30
      e o frametime perto de 33,3 ms.
- [ ] O nome do aplicativo medido aparece no cartão.
- [ ] Fechar o DY encerra também o PresentMon (não fica processo órfão
      no Gerenciador de Tarefas).
