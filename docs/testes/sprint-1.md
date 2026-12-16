# Roteiro de teste manual — Sprint 1 (demo do Pedro)

Objetivo: validar os sensores reais de CPU, GPU, VRAM e RAM no seu PC.
Processos, armazenamento e peças ainda são exemplo identificado, até a
Sprint 3.

## Atualizar e executar
```cmd
cd /d "C:\Users\pedro\OneDrive\Área de Trabalho\dy-hardware-monitor"
git pull
dotnet run --project src\DYHardwareMonitor.App
```

## Checklist da demo
- [ ] O selo da barra agora diz **SENSORES REAIS** (não mais SIMULADO).
- [ ] **CPU %** se move conforme o uso e fica próximo do Gerenciador de
      Tarefas (aba Desempenho). Diferenças de alguns pontos são normais,
      porque o método de medição varia.
- [ ] **GPU %** sobe ao abrir um jogo ou vídeo e cai ao fechar.
- [ ] **RAM** em % e GB confere aproximadamente com o Gerenciador de
      Tarefas (memória em uso / total instalado).
- [ ] **VRAM** usada/total faz sentido para a sua placa de vídeo.
- [ ] **Temperaturas** de CPU e GPU mostram valores plausíveis em repouso
      e sobem sob carga. Compare com HWMonitor ou LibreHardwareMonitor,
      se tiver.
- [ ] Se alguma temperatura aparecer como **N/D**, feche o aplicativo,
      abra o CMD como administrador e rode de novo. Anote se o valor
      apareceu: isso indica sensor que exige permissão.
- [ ] A barra continua fluida, sem travar, com os efeitos da Sprint 0.
- [ ] Os valores se movem de forma suave (coleta a cada 750 ms com
      interpolação visual), sem pular de segundo em segundo.
- [ ] A métrica **REDE** da barra mostra download e upload atuais; ao
      baixar algo ou assistir a um vídeo, o download sobe. No painel, o
      cartão de rede mostra ping, total da sessão e o adaptador.
- [ ] Deixe rodando por pelo menos 10 minutos: valores continuam
      atualizando e nada congela.

## Registrar
Anote modelo do processador e da placa de vídeo, versão do Windows e do
driver, e quais métricas apareceram ou ficaram em N/D, com e sem
administrador. Se algo divergir muito do Gerenciador de Tarefas/HWMonitor,
tire print dos dois lado a lado.
