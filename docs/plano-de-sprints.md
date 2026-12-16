# DY Hardware Monitor — Como funcionam as Sprints

Modelo de trabalho adaptado para um projeto pessoal com três papéis: você como dono do produto, o Alfred como PO/QA e um agente de IA como desenvolvedor. Sprint aqui não é burocracia: é uma etapa curta que termina com algo executável para você testar no seu PC.

---

## 1. Papéis

| Papel | Quem | Responsabilidade |
|---|---|---|
| Dono do produto | Pedro | Decide prioridades, aprova visual e comportamento, testa a entrega no PC real e diz "aprovado" ou o que precisa mudar |
| PO / QA | Alfred | Transforma ideias em histórias com critérios de aceite, escreve o prompt de cada sprint, revisa o código entregue, monta o roteiro de testes e só libera a sprint com qualidade |
| Desenvolvedor | Agente de IA de código | Implementa o escopo da sprint, compila, roda testes automatizados, documenta e corrige os apontamentos de QA |

## 2. Ritmo de cada sprint

Duração sugerida: **3 a 5 dias por sprint**, sem rigidez de calendário. O que fecha uma sprint não é a data, é a entrega aprovada. Como o agente de IA codifica rápido, o gargalo real é testar no seu hardware, então o ritmo acompanha sua disponibilidade.

### Fluxo de uma sprint
1. **Refinamento (Alfred):** histórias da sprint detalhadas com critérios de aceite e limitações conhecidas.
2. **Planning (Pedro + Alfred, ~20 min):** confirmamos o objetivo da sprint e congelamos o escopo. Ideia nova que surgir no meio entra no backlog, não na sprint atual, salvo bug crítico.
3. **Execução (agente desenvolvedor):** implementa em commits pequenos, compila e roda os testes automatizados a cada etapa. Nada de "código pronto" sem build passando.
4. **QA (Alfred):** revisão do código e da entrega contra os critérios de aceite, usando o prompt de revisão do PRD. Achados críticos/altos voltam para correção antes de chegar a você.
5. **Review / demo (Pedro, 15–30 min):** você executa a versão no seu PC seguindo um roteiro curto de teste que eu preparo, e aprova ou pede ajustes com base no que viu.
6. **Retrospectiva (10 min):** o que funcionou, o que travou e o que muda na próxima sprint. Atualizamos o backlog e as prioridades.

### Regras do jogo
- **Toda sprint termina executável:** sempre existe uma versão que abre e faz alguma coisa demonstrável, nunca só código pela metade.
- **Escopo congelado:** mudança de ideia vira item de backlog para a sprint seguinte. É isso que impede o projeto de nunca terminar.
- **Dado simulado é identificado:** mock só na Sprint 0 e marcado como desenvolvimento. Métrica falsa disfarçada de real é defeito crítico.
- **Definition of Done:** compilando, testes passando, checklist de QA executado, limitações documentadas e sua aprovação na demo. Sem isso, a sprint não fecha.
- **Versionamento:** uma branch por sprint (`sprint/0-fundacao`, `sprint/1-sensores`...), merge na `main` só após aprovação, e uma tag por entrega (`v0.1.0-sprint0`, etc.).

## 3. Onde o código vive

Recomendação: **repositório no seu PC**, com o agente de código rodando aí (VS Code/Cursor ou similar), porque sensores de hardware, overlay e click-through só podem ser testados de verdade no seu Windows e nas suas peças. Eu atuo daqui como PO/QA: preparo cada sprint, reviso o que o agente entregar (código, logs, prints) e monto seus roteiros de teste.

Alternativa: eu gero o código aqui e você baixa, compila e me devolve erros e prints. Funciona, mas o ciclo de correção fica bem mais lento, principalmente nos sensores.

## 4. As sprints do MVP

### Sprint 0 — Fundação
- **Objetivo:** provar a estrutura e o visual.
- **Entregas:** solução .NET criada (App, Core, Sensors, Tests), barra com o visual aprovado usando dados simulados identificados, README inicial e testes básicos rodando.
- **Sua demo:** abrir o programa e ver a barra no topo da tela com o visual do protótipo.
- **Fecha quando:** compila, testes passam e você aprova o visual na sua tela.

### Sprint 1 — Sensores reais
- **Objetivo:** trocar o simulado pelo real.
- **Entregas:** uso e temperatura de CPU/GPU, RAM e VRAM reais; sensor ausente mostrando `N/D`; comportamento sem permissão de administrador explicado na interface.
- **Sua demo:** comparar os valores com Gerenciador de Tarefas e HWMonitor no seu PC.
- **Fecha quando:** valores plausíveis no seu hardware e nenhum número inventado.

### Sprint 2 — Overlay de verdade
- **Objetivo:** a barra se comportar como produto.
- **Entregas:** click-through, atalho `Ctrl + Shift + H`, ícone na bandeja, arrastar/reposicionar, múltiplos monitores e escalas de DPI.
- **Sua demo:** jogar ou trabalhar com a barra visível, clicar através dela, ocultar e mostrar pelo atalho.
- **Fecha quando:** ela não atrapalha em nada o uso do PC.

### Sprint 3 — Painel, processos, Meu PC e armazenamento
- **Objetivo:** profundidade sem poluir a barra.
- **Entregas:** painel expandido com gráficos de 60 s, top processos, aba Meu PC (processador, placa de vídeo, RAM, placa-mãe e armazenamento), uso atual por unidade com alerta de pouco espaço, atividade de leitura/escrita e alertas de temperatura/uso.
- **Sua demo:** conferir suas peças reais e o espaço livre de cada unidade contra o Explorador de Arquivos.
- **Fecha quando:** peças e armazenamento conferem e nenhum número de série aparece em lugar nenhum.

### Sprint 4 — Polimento e release do MVP
- **Objetivo:** virar um programa que dá para usar todo dia e compartilhar.
- **Entregas:** tela de configurações (métricas, tema, opacidade, limites), persistência, medição de desempenho do próprio app, teste de estabilidade prolongado, build portátil win-x64 e documentação de uso.
- **Sua demo:** usar por alguns dias como seu monitor oficial e instalar a partir do build, como um usuário novo.
- **Fecha quando:** checklist completo de QA aprovado e tag `v0.1.0` publicada.

### Depois do MVP
- **v1.0:** FPS, frametime e 1% low via PresentMon, perfis, relatório de sessão em CSV.
- **v2.0:** detector de gargalo em linguagem simples, modo benchmark, modo streamer.

## 5. Quadro de acompanhamento

Um quadro simples, no GitHub Projects ou em documento, com as colunas:

`Backlog → Pronto para sprint → Em andamento → Em QA → Em revisão (Pedro) → Concluído`

Cada cartão é uma história com critérios de aceite. Você sempre sabe o que está sendo feito, o que está esperando seu teste e o que já foi entregue, sem precisar perguntar status.

## 6. Seu tempo por sprint

- Planning: cerca de 20 minutos de conversa.
- Demo/teste: 15 a 30 minutos no seu PC, com roteiro pronto.
- Retrospectiva: 10 minutos.

O restante, preparação, prompt do agente, revisão de código e checklist, fica comigo.
