# DY Hardware Monitor

Monitor de hardware para Windows com uma barra fina sempre no topo da tela:
uso e temperatura de CPU e GPU, VRAM, RAM, velocidade de download/upload e ping, processos que mais consomem,
armazenamento atual por unidade e as peças do computador, com design
próprio e leitura em menos de 2 segundos.

> **Download:** baixe a versão mais recente na página de
> [Releases](https://github.com/yassuhira/dy-hardware-monitor/releases):
> executável único, sem instalação. Abra como administrador para o FPS
> e a temperatura da CPU funcionarem.

## O que ele mostra

- CPU e GPU: uso, temperatura, clock e watts.
- VRAM, RAM e ventoinha.
- FPS, frametime e 1% low, sem injeção no jogo.
- Rede: download, upload, ping e total da sessão.
- Processos que mais consomem, armazenamento por unidade e as peças
  do computador na tela Meu PC.
- Alertas de temperatura, memória e armazenamento.

Tudo local: sem conta, sem telemetria e sem enviar dados para fora do PC.

## Requisitos

- Windows 10 ou 11, 64-bit (para executar o aplicativo).
- .NET 8 SDK (para compilar a partir do código-fonte).

## Como compilar e executar

Na pasta do projeto, no PowerShell ou terminal:

```powershell
dotnet build DYHardwareMonitor.sln -c Release
dotnet run --project src/DYHardwareMonitor.App
```

A barra abre no topo e centro da tela. Arraste para reposicionar, use
**Expandir/Recolher** para o painel, alterne entre as abas
**Monitoramento** e **Meu PC** e feche pelo botão ✕.

## Estrutura

```text
src/
├─ DYHardwareMonitor.App/        WPF: barra, painel expandido, configurações
├─ DYHardwareMonitor.Core/       modelos, snapshots, regras de alerta, formatação
├─ DYHardwareMonitor.Sensors/    provedores de métricas (mock; reais na Sprint 1)
└─ DYHardwareMonitor.Tests/      testes automatizados (xUnit)
docs/                            decisões, limitações, manual e roteiros de teste
```

## Princípios

- **100% local:** sem telemetria, sem conta e sem envio de dados.
- **Privacidade:** nenhum número de série ou identificador único de hardware
  é lido, exibido, copiado ou exportado.
- **Sem injeção em jogos** e sem overclock: o overlay é uma janela
  always-on-top com click-through (Sprint 2), pensada para área de trabalho
  e jogos em janela sem bordas. Em fullscreen exclusivo a barra pode não
  aparecer; veja `docs/limitations.md`.
- **Honestidade de dados:** sensor indisponível aparece como `N/D`, nunca
  como zero ou valor inventado.

## Roteiro de sprints

0. Fundação e visual com dados simulados identificados.
1. Sensores reais de CPU, GPU, RAM e VRAM.
2. Overlay de verdade: click-through, atalho global, bandeja, monitores/DPI.
3. Painel completo: gráficos, processos, Meu PC, armazenamento e alertas.
4. Configurações, desempenho, estabilidade e release do MVP (v0.1.0).

Depois do MVP: FPS/frametime via PresentMon (v1.0) e detector de gargalo,
benchmark e modo streamer (v2.0).

## Code signing policy

Free code signing provided by [SignPath.io](https://about.signpath.io), certificate by [SignPath Foundation](https://signpath.org).

- Committers and reviewers: [yassuhira](https://github.com/yassuhira)
- Approvers: [yassuhira](https://github.com/yassuhira)
- Privacy policy: This program will not transfer any information to other networked systems unless specifically requested by the user or the person installing or operating it.

Status: an application to the SignPath Foundation program has been submitted. Releases published before approval are unsigned; after approval, Windows executables will be signed through SignPath Foundation before being published on the [Releases](https://github.com/yassuhira/dy-hardware-monitor/releases) page.
