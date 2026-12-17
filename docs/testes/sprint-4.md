# Roteiro de testes — Sprint 4 (ajustes e MVP v0.1)

Pré-requisito: `git pull` e `dotnet run --project src\DYHardwareMonitor.App`.

## Ajustes
- [ ] A aba **Ajustes** abre no painel, ao lado de Monitoramento e Meu PC.
- [ ] Velocidade de atualização alterna 500/750/1000 ms e a barra responde.
- [ ] Opacidade alterna 100/85/70% na barra e no painel.
- [ ] Cor de destaque alterna turquesa/azul/âmbar no logo, abas e gráficos.
- [ ] Ocultar rede some com a cápsula REDE da barra; mostrar traz de volta.
- [ ] Desligar o ping faz o ping virar `N/D`; religar volta a medir.
- [ ] Reduzir animações: feche e abra, a barra aparece sem deslizar nem pulsar.
- [ ] Feche e abra de novo: todos os ajustes continuam como foram deixados.

## Estabilidade
- [ ] Deixe rodando por pelo menos 30 minutos jogando ou trabalhando:
      valores atualizam, sem travar, sem crescer o consumo de memória.
- [ ] No Gerenciador de Tarefas, o DY Hardware Monitor fica com uso de
      CPU baixo (abaixo de ~1-2% em repouso).

## Pacote portátil
- [ ] `powershell -ExecutionPolicy Bypass -File scripts\publicar-portatil.ps1`
      gera `artifacts\DY-Hardware-Monitor-portatil.zip`.
- [ ] Extraindo o zip em outra pasta e abrindo `DYHardwareMonitor.exe`,
      o aplicativo funciona sem `dotnet run`.
