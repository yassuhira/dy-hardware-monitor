# Roteiro de testes — Sprint 3 (dados reais completos)

Pré-requisito: `git pull` na pasta do projeto e
`dotnet run --project src\DYHardwareMonitor.App`.

## Processos reais
- [ ] "Processos que mais consomem" lista programas de verdade abertos no
      PC, sem nenhum "(simulado)".
- [ ] Abra algo pesado (jogo, navegador com muitas abas): ele sobe na
      lista com % de CPU e GB de memória plausíveis, comparáveis ao
      Gerenciador de Tarefas (processos de mesmo nome são somados).

## Armazenamento real
- [ ] As unidades listadas são as reais do PC (C:, D:, E:...) com usado,
      livre e % conferindo com o Explorador de Arquivos.
- [ ] Nenhuma unidade aparece como "(simulado)".

## Meu PC real
- [ ] Processador, placa de vídeo, memória e placa-mãe mostram as peças
      reais do computador, com núcleos/threads, VRAM, módulos e velocidade
      da memória quando o Windows expõe.
- [ ] Nenhum número de série aparece em lugar nenhum.
- [ ] "Copiar especificações" copia só modelo e características.

## Alertas
- [ ] Com o PC frio, "Alertas" mostra nenhum recente.
- [ ] Se alguma unidade estiver acima de 85% de uso, um alerta de
      armazenamento aparece uma única vez, sem repetir a cada atualização.
- [ ] Temperaturas acima de 85 °C geram alerta de atenção; acima de
      95 °C, crítico. O mesmo alerta não repete em menos de 5 minutos.
