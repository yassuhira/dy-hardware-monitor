# Roteiro de teste manual — Sprint 0 (demo do Pedro)

Objetivo: validar estrutura e visual no Windows real. Os valores são
simulados e devem estar identificados pelo selo **SIMULADO**.

## Antes de começar
Anote: modelo do processador, modelo da placa de vídeo, versão do Windows
e versão do driver de vídeo. Isso entra no registro da sprint.

## Preparação (uma vez)
1. Instale o **.NET 8 SDK** pelo site oficial da Microsoft
   (dotnet.microsoft.com/download), opção SDK para Windows x64.
2. Abra o PowerShell na pasta do projeto.
3. Rode `dotnet --version` e confirme que aparece uma versão 8.x.

## Executar
```powershell
dotnet run --project src/DYHardwareMonitor.App
```
Na primeira vez, a compilação pode demorar alguns minutos.

## Checklist da demo
- [ ] A barra abre no topo e centro da tela, em formato de pílula escura.
- [ ] O selo **SIMULADO** está visível na barra.
- [ ] CPU, GPU, VRAM e RAM mostram valores que mudam a cada segundo.
- [ ] O painel expandido já abre junto, na aba **Monitoramento**.
- [ ] Os quatro cartões (CPU, GPU, RAM, temperatura) têm gráfico se movendo.
- [ ] O cartão de armazenamento mostra C: e D: com barra de uso e espaço livre.
- [ ] A lista de processos aparece abaixo do armazenamento.
- [ ] A aba **Meu PC** mostra processador, placa de vídeo, RAM, placa-mãe
      e armazenamento de exemplo.
- [ ] **Copiar especificações** copia o texto; cole em um bloco de notas e
      confira que não há número de série.
- [ ] **Recolher** deixa só a barra; **Expandir** traz o painel de volta.
- [ ] Arrastar a barra move a janela sem travar.
- [ ] O botão ✕ fecha o aplicativo.
- [ ] Efeitos: a barra entra deslizando com fade ao abrir; expandir e
      recolher são animados, sem corte seco; trocar de aba tem transição
      suave; o ponto de status pulsa discretamente; passar o mouse nos
      cartões e botões dá destaque visual.

## Se algo der errado
Anote o passo, tire uma foto/print da tela e copie a mensagem de erro do
PowerShell inteira. Não tente corrigir por conta própria: o registro do
erro é o que permite corrigir rápido na sprint.
