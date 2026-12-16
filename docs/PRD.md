# DY Hardware Monitor — PRD, Backlog, QA e Prompt para Agente de IA

> Documento de produto (PO) + qualidade (QA) para construir um monitor de hardware para Windows com overlay em forma de barra superior, inspirado na utilidade do MSI Afterburner + RTSS, mas com design próprio, moderno e minimalista.

---

## 1. Visão do produto (PO)

### 1.1 Problema
Ferramentas atuais de monitoramento são poderosas, porém:
- têm visual datado e configuração confusa para iniciantes;
- ocupam muito espaço na tela ou exigem abrir uma janela separada;
- misturam monitoramento com overclock, o que aumenta risco e complexidade;
- nem sempre deixam claro, de relance, se o PC está saudável, quente ou limitado por CPU/GPU/RAM.

### 1.2 Proposta de valor
**DY Hardware Monitor** é uma barra fina, elegante e sempre visível no topo da tela que mostra, em tempo real e sem atrapalhar:

- uso e temperatura de **CPU** e **GPU**;
- uso de **RAM** e **VRAM**;
- **processos** que mais consomem CPU/RAM;
- as **peças do PC** (processador, placa de vídeo, memória RAM, placa-mãe e armazenamento) em uma tela "Meu PC", incluindo o **uso atual de cada unidade** (usado, livre e %);
- alertas visuais quando algo sai do normal;
- expansão sob demanda para detalhes, gráficos e histórico.

Frase de posicionamento: **“O essencial do seu PC, em uma linha, sem sair do jogo ou do trabalho.”**

### 1.3 Público-alvo
1. **Gamer de PC** que quer acompanhar FPS, temperatura e uso sem overlay poluído.
2. **Usuário de TI / entusiasta** que quer diagnosticar lentidão, gargalo e aquecimento.
3. **Criador de conteúdo / streamer** que precisa de monitoramento discreto e, opcionalmente, invisível na captura.
4. **Usuário comum** que só quer saber “meu PC está quente? está travando por quê?”.

### 1.4 Diferenciais pretendidos
- Design limpo em barra superior, não um painel gigante.
- Leitura em menos de 2 segundos: cor + número + tendência.
- Sem injeção em jogos e sem overclock no MVP: menor risco com anti-cheat e estabilidade.
- Modo expandido com top processos e mini-gráficos (sparklines) dos últimos 60 segundos.
- Alertas inteligentes e relatório de sessão, não só números soltos.
- Baixo consumo: o monitor não pode ser o motivo da queda de FPS.

### 1.5 Decisão de produto mais importante: tipo de overlay
Existem dois caminhos:

| Abordagem | Como funciona | Vantagens | Limitações / riscos |
|---|---|---|---|
| **Barra always-on-top (recomendada para o MVP)** | Janela transparente, sem borda, sempre no topo, com clique atravessando (click-through) | Simples, segura, funciona na área de trabalho e em jogos em janela / borderless, sem injeção | Não aparece sobre jogo em fullscreen exclusivo em alguns casos |
| Injeção / hook gráfico (estilo RTSS) | Intercepta DirectX/Vulkan/OpenGL dentro do jogo | Aparece em fullscreen exclusivo | Muito complexo, risco com anti-cheat, quebra a cada atualização de jogo/driver |

**Decisão PO:** MVP com barra always-on-top click-through. Comunicar a limitação com transparência na tela de ajuda: “para overlay em jogos, use modo janela sem bordas (borderless)”. Não prometer o que não entrega.

---

## 2. Experiência e design

### 2.1 Barra principal (modo padrão)
Altura alvo: 32–40 px. Centralizada no topo, cantos arredondados, fundo escuro translúcido (glass), texto claro, ícones mínimos.

```text
┌──────────────────────────────────────────────────────────────────────────────┐
│ CPU 42% · 61°C   GPU 87% · 72°C   VRAM 6,2/8 GB   RAM 71% · 11,4/16 GB  ● │
└──────────────────────────────────────────────────────────────────────────────┘
```

Regras de leitura:
- Cada métrica tem **rótulo, valor e cor de estado** (normal / atenção / crítico).
- Temperatura e uso nunca dependem só de cor: o número continua legível (acessibilidade).
- Sensor indisponível mostra `—` ou `N/D`, nunca `0°C` falso.
- Atualização suave, sem piscar: valores com transição curta e média móvel leve para não oscilar a cada leitura.
- **Efeitos e movimento (pedido do dono do produto na demo da Sprint 0):** entrada suave da barra, expandir/recolher e troca de abas animados, ponto de status pulsante, brilho do logo, gradientes de vidro, mini-gráficos com glow e microinterações de hover/clique. Transições curtas (180–420 ms) com easing, sem elevar o consumo do aplicativo; opção de reduzir animações nas configurações. Detalhes em `docs/design-efeitos.md` no repositório.

### 2.2 Modos de exibição
1. **Mini:** só CPU, GPU e RAM em formato ultracompacto.
2. **Padrão:** barra completa do MVP.
3. **Expandido:** ao passar o mouse (quando não estiver em click-through) ou por atalho, abre um painel abaixo da barra com:
   - mini-gráficos de 60 s de CPU, GPU, RAM e temperatura;
   - top 5 processos por CPU e top 5 por RAM;
   - clocks, potência (W), ventoinhas (RPM) e VRAM, quando o sensor existir;
   - rede (download/upload e ping opcional);
   - **armazenamento atual:** por unidade (C:, D:, ...), espaço usado, livre e % com barra visual, além da atividade de leitura/escrita em MB/s;
   - aba **Meu PC** com as peças detectadas (ver seção 2.6).
4. **Oculto:** some da tela, continua na bandeja do sistema (system tray).

### 2.3 Interações
- Atalho global configurável, padrão `Ctrl + Shift + H`: mostrar/ocultar.
- Arrastar a barra para reposicionar (topo, base ou posição livre) quando o modo de edição estiver ativo.
- Clique atravessa a barra por padrão para não atrapalhar jogo/trabalho; modo interativo liga/desliga por atalho ou tray.
- Menu na bandeja: mostrar/ocultar, modo, perfil, configurações, iniciar com o Windows, sair.
- Tela de configurações simples, em português, sem jargão desnecessário.

### 2.4 Personalização
- Tema claro/escuro/automático, cor de destaque, opacidade, tamanho da fonte, altura da barra.
- Escolher quais métricas aparecem e a ordem delas.
- Perfis: **Jogo**, **Trabalho**, **Mínimo** e **Diagnóstico**.
- Posição por monitor em setups com mais de uma tela.

### 2.5 Alertas
- Limites configuráveis com padrões sensatos, por exemplo:
  - CPU/GPU acima de 85 °C: atenção; acima de 95 °C: crítico (ajustável por hardware).
  - RAM acima de 90% por mais de 30 s.
  - Uso de CPU/GPU em 100% sustentado.
- Alerta é visual discreto na barra; notificação do Windows é opcional e com anti-spam (cooldown).

### 2.6 Tela "Meu PC" (peças do computador)
As peças **não** ficam na barra fina, para não poluir a leitura rápida. Elas aparecem no painel expandido, na aba **Meu PC**, e também nas configurações. A detecção é automática na primeira abertura e fica em cache, sendo refeita apenas quando o usuário pedir "Atualizar detecção" ou quando uma peça mudar.

```text
Meu PC
────────────────────────────────────────────────────────────
Processador   AMD Ryzen 5 5600 · 6 núcleos / 12 threads
Placa de vídeo NVIDIA GeForce RTX 4060 · 8 GB VRAM · driver 5xx.xx
Memória RAM   16 GB DDR4 3200 MT/s · 2 de 4 slots ocupados
Placa-mãe     ASUS TUF GAMING B550M-PLUS · BIOS 3xxx
```

Detalhes por peça (mostrar somente o que for detectado com confiança; o resto aparece como `N/D`):
- **Processador:** fabricante, modelo, núcleos físicos, threads, clock base e cache, quando disponíveis.
- **Placa de vídeo:** fabricante, modelo, VRAM total e versão do driver. Se houver GPU integrada e dedicada, listar as duas e identificar qual está em uso como principal.
- **Memória RAM:** total instalado, tipo (DDR4/DDR5), velocidade em MT/s, quantidade de módulos e slots ocupados/total. Exemplo: "16 GB (2×8 GB) DDR4 3200 MT/s".
- **Placa-mãe:** fabricante, modelo, chipset quando detectável e versão da BIOS.
- **Armazenamento:** cada unidade física (SSD NVMe/SATA, HDD) com modelo e capacidade, e cada volume (C:, D:, ...) com espaço usado, livre e percentual, com barra visual. Unidade acima de 85% de uso ganha estado de atenção e acima de 95%, crítico. No painel de monitoramento, mostrar também a atividade atual de leitura/escrita em MB/s. Saúde do SSD (SMART) é evolução futura, quando o sensor existir.

Funções dessa tela:
- Botão **Copiar especificações**: copia um texto limpo das peças para colar em suporte, fórum ou anúncio de venda.
- Botão **Exportar** (`.txt`) com as mesmas informações.
- **Privacidade:** nunca exibir, copiar ou exportar número de série, UUID ou qualquer identificador único do hardware. Só modelo e características.
- Se uma peça não for identificada (comum em placa-mãe de notebook ou PC montado por fabricante), mostrar o que foi detectado e `N/D` no restante, sem travar nem inventar modelo.

Evoluções futuras dessa tela (fora do MVP): saúde do SSD via SMART, fonte, gabinete/cooler informados manualmente pelo usuário e foto do setup.

---

## 3. Escopo por versão

### 3.1 MVP (v0.1) — provar o núcleo
- Barra superior always-on-top, transparente e click-through.
- CPU: uso total (%) e temperatura (°C), quando disponível.
- GPU: uso (%), temperatura (°C) e VRAM usada/total, quando disponível.
- RAM: uso %, usado/total em GB.
- Top processos por CPU e por RAM no modo expandido.
- Tela **Meu PC** com detecção automática de processador, placa de vídeo, memória RAM (total, tipo, velocidade e slots), placa-mãe e armazenamento, com botões de copiar/exportar especificações e sem exibir números de série.
- **Armazenamento atual** no painel expandido: por unidade, usado/livre/% com barra visual e alerta de pouco espaço, mais atividade de leitura/escrita em MB/s. Na barra fina, o armazenamento é métrica opcional configurável (desligada por padrão, para não poluir).
- Mini-gráficos de histórico de 60 segundos.
- Mostrar/ocultar por atalho e pela bandeja; iniciar com o Windows (opcional).
- Configurações básicas salvas: métricas visíveis, tema, opacidade, posição, intervalo de atualização.
- Tratamento gracioso de sensor ausente e de falta de permissão de administrador.
- Instalador ou executável portátil para Windows 10/11 64-bit, com README de uso.

### 3.2 v1.0 — produto utilizável no dia a dia
- FPS e frametime do aplicativo em foco (via PresentMon/ETW), com média, 1% low e gráfico de frametime.
- Clocks de CPU/GPU, potência em watts, RPM de ventoinhas, temperatura de SSD/HDD e placa-mãe quando houver sensor.
- Rede: download/upload; disco: leitura/escrita.
- Perfis (Jogo/Trabalho/Mínimo/Diagnóstico) e perfil automático por aplicativo em foco.
- Alertas configuráveis com histórico de eventos.
- Registro de sessão em CSV e relatório resumido ao encerrar (máximas, médias, tempo acima do limite).
- Atualização automática ou aviso de nova versão.

### 3.3 v2.0 — diferenciação
- **Detector de gargalo:** interpreta CPU vs. GPU vs. RAM/VRAM e explica em linguagem simples (“a GPU está em 99% e a CPU em 45%: o limite tende a ser a placa de vídeo”).
- **Modo benchmark de 60 s:** captura FPS, frametime, temperaturas e uso; exporta relatório comparável.
- **Modo streamer:** opção de excluir a barra da captura de tela/OBS quando o Windows permitir.
- Custo de energia estimado da sessão a partir da potência medida e tarifa informada.
- Widgets opcionais: bateria de notebook, ping/latência, temperatura externa/clima (se fizer sentido).
- Temas da comunidade e importação/exportação de configurações.

### 3.4 Fora de escopo (não fazer, pelo menos no início)
- Overclock, undervolt e controle de ventoinha: risco de dano/instabilidade e suporte pesado.
- Injeção em jogos / hook DirectX: risco com anti-cheat.
- Suporte a Linux/macOS no MVP: sensores são muito diferentes por sistema.
- Conta em nuvem, telemetria e coleta de dados pessoais: o produto deve funcionar 100% local.
- Usar nome, logo ou visual do MSI Afterburner: inspiração funcional, identidade própria.

---

## 4. Requisitos funcionais (resumo)

- **RF01** — Exibir barra always-on-top com CPU, GPU, VRAM e RAM atualizando em intervalo configurável (padrão 1 s; opções 500 ms, 1 s, 2 s).
- **RF02** — Indicar estado por cor e texto quando um limite de atenção/crítico for atingido.
- **RF03** — Expandir painel com histórico de 60 s e top 5 processos por CPU/RAM.
- **RF04** — Mostrar/ocultar por atalho global e pela bandeja do sistema.
- **RF05** — Alternar click-through e modo interativo sem reiniciar o aplicativo.
- **RF06** — Salvar e restaurar configurações e posição da barra entre sessões.
- **RF07** — Funcionar com múltiplos monitores e escalas de DPI diferentes (100%, 125%, 150%).
- **RF08** — Quando um sensor não existir ou faltar permissão, mostrar `N/D` com explicação curta e continuar funcionando.
- **RF09** — Permitir escolher métricas visíveis, tema, opacidade e tamanho.
- **RF10** — Não coletar nem enviar dados para fora do computador.
- **RF11** — Detectar e exibir as peças do PC: processador (modelo, núcleos/threads), placa de vídeo (modelo, VRAM, driver; integrada e dedicada quando houver as duas), memória RAM (total, tipo, velocidade, módulos/slots) e placa-mãe (fabricante, modelo, BIOS), com `N/D` para o que não for detectável.
- **RF12** — Permitir copiar e exportar as especificações em texto, sem números de série ou identificadores únicos, e atualizar a detecção manualmente.
- **RF13** — Mostrar o armazenamento atual: para cada unidade/volume, capacidade, espaço usado, livre e percentual com barra visual; alertar pouco espaço (atenção acima de 85%, crítico acima de 95%, configurável); exibir atividade de leitura/escrita em MB/s no painel expandido; unidade removível conectada/desconectada durante o uso deve aparecer/sumir sem erro.

## 5. Requisitos não funcionais (qualidade)

- **Desempenho:** consumo médio abaixo de 1% de CPU em máquina típica e abaixo de 150 MB de RAM; nenhum travamento perceptível da interface.
- **Estabilidade:** rodar 8 horas seguidas sem vazamento de memória relevante nem crescimento contínuo de handles.
- **Inicialização:** barra visível em menos de 3 segundos após abrir, mesmo se um sensor demorar.
- **Compatibilidade:** Windows 10 e 11, 64-bit; GPU NVIDIA, AMD e Intel integrada/dedicada quando o sensor existir.
- **Acessibilidade:** contraste mínimo, fonte legível, estado não comunicado só por cor, suporte a escala do Windows.
- **Privacidade/segurança:** sem telemetria; pedir administrador só quando necessário para sensores e explicar o motivo; nenhum dado pessoal em logs.
- **Manutenibilidade:** sensores isolados atrás de interfaces, com dados simulados (mock) para testes sem hardware específico.

---

## 6. Arquitetura recomendada

### 6.1 Stack
- **Linguagem/UI:** C# com .NET 8 e WPF — melhor equilíbrio para janela transparente always-on-top, interoperação Win32 (click-through, atalho global, tray) e acesso a bibliotecas de sensores no Windows.
- **Sensores:** biblioteca **LibreHardwareMonitorLib** para CPU/GPU/placa-mãe/SSD/ventoinhas, complementada por APIs do Windows para RAM e processos. Respeitar a licença da biblioteca e citá-la nos créditos.
- **Inventário de peças ("Meu PC"):** combinação de LibreHardwareMonitorLib com WMI/CIM do Windows (`Win32_Processor`, `Win32_VideoController`, `Win32_PhysicalMemory`, `Win32_BaseBoard`, `Win32_BIOS`, `Win32_DiskDrive`/`MSFT_PhysicalDisk` para modelo e tipo do armazenamento) e `DriveInfo`/.NET para espaço usado/livre por volume. Atividade de leitura/escrita via contadores de desempenho do Windows (PhysicalDisk). Atenção: `Win32_VideoController.AdapterRAM` é impreciso para placas com mais de 4 GB de VRAM, então a VRAM deve vir preferencialmente da biblioteca de sensores/driver. Nunca ler nem exibir campos de número de série.
- **FPS (v1.0):** **PresentMon** (Intel) via ETW para FPS/frametime do processo em foco, sem injeção.
- **Configuração:** JSON em `%AppData%\DYHardwareMonitor\settings.json`, com versão de schema e migração.
- **Logs:** arquivo local rotativo em `%AppData%\DYHardwareMonitor\logs`, sem dados pessoais.
- **Testes:** xUnit para regras e formatadores; camada de sensores com interface e mock.
- **Build/distribuição:** executável self-contained win-x64; depois instalador (Inno Setup ou MSIX) e assinatura de código quando for distribuir publicamente.

Alternativas consideradas: Electron (pesado para um monitor), Tauri/Rust (sensores de temperatura no Windows são fracos/incompletos), WinUI 3 (overlay transparente e click-through são mais trabalhosos que no WPF).

### 6.2 Módulos
```text
DYHardwareMonitor/
├─ src/
│  ├─ DYHardwareMonitor.App/        # WPF: barra, painel expandido, configurações, tray
│  ├─ DYHardwareMonitor.Core/       # modelos, regras de alerta, formatação, histórico
│  ├─ DYHardwareMonitor.Sensors/    # LibreHardwareMonitor, RAM, processos, rede, disco
│  └─ DYHardwareMonitor.Tests/      # testes unitários com mocks
├─ docs/                            # decisões, limitações, guia de teste manual
├─ README.md
└─ LICENSE / THIRD-PARTY-NOTICES.md
```

### 6.3 Fluxo de dados
`Sensores → serviço de coleta (intervalo) → estado consolidado (snapshot) → regras de alerta → interface (barra/painel)`. A interface nunca lê sensor diretamente; ela consome snapshots, o que facilita teste e troca de biblioteca.

---

## 7. Backlog inicial (épicos e histórias)

### Épico A — Barra overlay
- Como gamer, quero uma barra fina no topo para acompanhar o PC sem abrir outra janela.
- Como usuário, quero que cliques atravessem a barra para ela não atrapalhar o jogo.
- Como usuário, quero ocultar/mostrar com um atalho para prints e concentração.

### Épico B — Sensores essenciais
- Como usuário, quero uso e temperatura de CPU/GPU para saber se há aquecimento.
- Como usuário, quero RAM e VRAM em GB e % para identificar falta de memória.
- Como usuário sem sensor de temperatura, quero ver `N/D` e uma explicação, não um erro ou número falso.

### Épico C — Processos e diagnóstico
- Como usuário com PC lento, quero ver os processos que mais consomem CPU/RAM para agir rápido.
- Como usuário, quero histórico de 60 s para perceber picos que já passaram.

### Épico D — Personalização e conforto
- Como usuário, quero escolher métricas, tema e opacidade para combinar com meu setup.
- Como usuário, quero que minhas configurações sejam lembradas ao reabrir.

### Épico F — Meu PC (peças)
- Como usuário, quero ver processador, placa de vídeo, RAM e placa-mãe detectados automaticamente para conhecer meu PC sem abrir vários programas.
- Como usuário pedindo suporte ou vendendo o PC, quero copiar/exportar as especificações em texto limpo.
- Como usuário, quero que nenhum número de série do meu hardware seja exibido ou exportado.
- Como usuário, quero ver quanto espaço tenho usado e livre em cada unidade (C:, D:) para não ser pego de surpresa por disco cheio.
- Como usuário, quero ser avisado quando uma unidade estiver quase cheia.

### Épico E — Confiabilidade
- Como usuário, quero que o monitor consuma pouco e não derrube meu FPS.
- Como usuário, quero mensagens claras quando faltar permissão de administrador.

### Critérios de aceite (exemplos em Gherkin)
```gherkin
Cenário: sensor de temperatura indisponível
  Dado que o hardware não expõe a temperatura da CPU
  Quando a barra é exibida
  Então a temperatura aparece como "N/D"
  E as demais métricas continuam atualizando
  E nenhum erro é mostrado ao usuário

Cenário: click-through ativo
  Dado que a barra está visível sobre um jogo em janela sem bordas
  Quando o usuário clica sobre a área da barra
  Então o clique é recebido pelo jogo
  E a barra continua visível

Cenário: peças do PC detectadas
  Dado que o computador tem processador, placa de vídeo, RAM e placa-mãe identificáveis
  Quando o usuário abre a aba "Meu PC"
  Então são exibidos modelo do processador, modelo e VRAM da placa de vídeo, total/tipo/velocidade da RAM e fabricante/modelo da placa-mãe
  E nenhum número de série é exibido
  E o botão "Copiar especificações" copia exatamente essas informações em texto

Cenário: armazenamento atual e pouco espaço
  Dado que a unidade D: está com 87% de uso e o limite de atenção é 85%
  Quando o usuário abre o painel expandido
  Então a unidade D: aparece com usado, livre, percentual e barra em estado de atenção
  E as demais unidades continuam exibidas normalmente

Cenário: alerta de temperatura
  Dado que o limite crítico da GPU é 90 °C
  Quando a GPU permanece acima de 90 °C pelo tempo configurado
  Então a métrica da GPU muda para o estado crítico
  E o evento é registrado no histórico de alertas
```

---

## 8. Plano de QA

### 8.1 Estratégia
- **Unitário:** formatação de valores, regras de alerta (com histerese/cooldown), histórico circular, leitura de configurações antigas/corrompidas.
- **Integração com mock:** sensor presente, ausente, retornando nulo, lançando exceção e demorando para responder.
- **Manual de hardware:** matriz abaixo, sempre registrando modelo de CPU/GPU, versão do Windows e do driver.
- **Desempenho:** medir CPU/RAM do próprio app por 30 min e soak de 8 h; comparar FPS de um jogo de referência com e sem a barra.
- **Regressão:** checklist curto executado a cada versão antes de publicar.

### 8.2 Matriz mínima de teste manual
| Dimensão | Casos |
|---|---|
| Windows | 10 22H2 e 11 (build atual), 64-bit |
| GPU | NVIDIA dedicada, AMD dedicada, Intel integrada, notebook híbrido (iGPU + dGPU) |
| Permissão | com administrador, sem administrador, negando o UAC |
| Tela | 1 monitor, 2 monitores, DPI 100%/125%/150%, monitor desconectado com o app aberto |
| Jogo/app | área de trabalho, navegador em vídeo, jogo borderless, jogo fullscreen exclusivo (validar limitação documentada) |
| Energia | suspender/retomar, bloquear/desbloquear, trocar de usuário |
| Configuração | primeira abertura, settings corrompido, atualização com settings antigo |

### 8.3 Casos de teste críticos (amostra)
- **TC01** Abrir o app: barra aparece no topo em < 3 s com valores plausíveis.
- **TC02** Comparar CPU/GPU/RAM com Gerenciador de Tarefas e HWMonitor/LibreHardwareMonitor: diferença aceitável documentada (método de medição varia).
- **TC03** Ocultar/mostrar pelo atalho 20 vezes seguidas: sem duplicar janela nem travar.
- **TC04** Click-through: clicar através da barra em jogo borderless e em aplicativo comum.
- **TC05** Sem administrador: app abre, mostra o que consegue e explica o que falta.
- **TC06** Sensor ausente (mock ou VM): mostra `N/D`, não quebra e não mostra `0°C`.
- **TC07** Arrastar barra, fechar e reabrir: posição e configurações persistem.
- **TC08** Suspender e retomar o Windows: coleta volta sozinha, sem valores congelados.
- **TC09** Soak de 8 h: memória estável, sem crescimento contínuo.
- **TC10** Desconectar o monitor onde a barra estava: barra volta para um monitor válido.
- **TC11** Aba "Meu PC" em PC montado, notebook com GPU híbrida e máquina virtual: peças conferem com o Gerenciador de Dispositivos/`msinfo32`; o que não existir aparece como `N/D`, sem modelo inventado.
- **TC12** Copiar/exportar especificações: texto contém as peças (incluindo armazenamento) e **não** contém número de série, UUID ou nome do usuário/computador.
- **TC13** Armazenamento: usado/livre/% por unidade conferem com o Explorador de Arquivos; conectar e remover um pendrive/HD externo com o app aberto atualiza a lista sem erro; unidade quase cheia entra em atenção/crítico nos limites configurados.

### 8.4 Severidade de defeitos
- **Crítico:** crash, barra bloqueando cliques, consumo alto derrubando FPS, dado falso apresentado como real.
- **Alto:** métrica principal errada/ausente sem explicação, atalho ou tray quebrados.
- **Médio:** desalinhamento visual, alerta atrasado, configuração não persistida.
- **Baixo:** texto, espaçamento, ícone.

### 8.5 Definition of Ready / Done
- **Ready:** história com objetivo, critérios de aceite e limitação conhecida registrada.
- **Done:** código compilando, testes relevantes passando, checklist manual do item executado, README/limitações atualizados e nenhuma métrica simulada disfarçada de real.

---

## 9. Riscos e mitigações
- **Sensor não exposto pelo hardware/driver** → mostrar `N/D`, documentar compatibilidade, nunca inventar valor.
- **Necessidade de administrador/driver de sensores** → explicar o motivo, funcionar degradado sem ele, buscar biblioteca mantida e assinada.
- **Antivírus estranhando executável novo** → distribuição transparente, código aberto se possível, assinatura de código na fase pública.
- **Anti-cheat** → sem injeção nem hook; posicionar como overlay de janela.
- **Licenças de terceiros** → inventário em `THIRD-PARTY-NOTICES.md` desde o primeiro commit.
- **Escopo crescer demais** → MVP fechado; FPS, benchmark e gargalo são versões seguintes, não “só mais uma coisinha”.

---

## 10. Roadmap sugerido (sprints curtas)
1. **Sprint 0 — Fundação:** solução, projetos, mock de sensores, barra estática com dados simulados claramente identificados em modo de desenvolvimento.
2. **Sprint 1 — Sensores reais:** CPU, GPU, RAM, VRAM, `N/D`, permissões.
3. **Sprint 2 — Overlay de verdade:** click-through, atalho global, tray, posição, multi-monitor/DPI.
4. **Sprint 3 — Painel, processos e Meu PC:** expandido, sparklines, top processos, alertas e tela de peças com copiar/exportar especificações.
5. **Sprint 4 — Polimento do MVP:** configurações, temas, testes, README, build portátil e checklist de QA executado.
6. **Depois:** v1.0 com FPS/frametime (PresentMon), perfis, CSV/relatório; v2.0 com gargalo e benchmark.

## 11. Métricas de sucesso
- Usuário entende o estado do PC em menos de 2 segundos olhando a barra (teste com 5 pessoas).
- Consumo do app abaixo dos limites da seção 5 na máquina de referência.
- Zero crash em soak de 8 h e no checklist de regressão.
- Pelo menos 3 configurações de hardware diferentes validadas antes de chamar de v1.0.

---

## 12. Prompt mestre para o agente de IA desenvolvedor

> **Versão completa e atualizada:** o prompt para desenvolver o projeto inteiro (MVP + v1.0 + v2.0, já incluindo Meu PC e armazenamento atual) está no arquivo `DY-Hardware-Monitor-Prompt-Agente-Desenvolvedor.txt`, pronto para copiar e colar. O bloco abaixo é a versão resumida focada no MVP.

Copie e cole o bloco abaixo no agente de código (Cursor, Claude Code, Copilot, etc.), dentro de uma pasta vazia ou repositório novo chamado `dy-hardware-monitor`.

```text
Você é um engenheiro de software sênior especializado em aplicativos Windows em C#/.NET e WPF.
Sua missão é construir o projeto "DY Hardware Monitor" seguindo o PRD abaixo, com qualidade de produto real: código limpo, testes, documentação e honestidade sobre limitações. Não invente dados de sensor, não simule métricas como se fossem reais e não prometa recursos fora do escopo.

CONTEXTO DO PRODUTO
- Aplicativo Windows 10/11 64-bit que exibe uma barra fina, transparente e sempre no topo da tela (overlay always-on-top), com visual moderno e minimalista, inspirado apenas na utilidade de monitores como MSI Afterburner, com identidade visual própria.
- A barra mostra em tempo real: uso (%) e temperatura (°C) de CPU e GPU, VRAM usada/total, RAM em % e GB usado/total, com cor de estado (normal/atenção/crítico).
- Modo expandido mostra mini-gráficos dos últimos 60 segundos, os top 5 processos por CPU e por RAM e a aba "Meu PC" com as peças detectadas: processador (modelo, núcleos/threads), placa de vídeo (modelo, VRAM, driver; integrada e dedicada quando houver as duas), memória RAM (total, tipo DDR4/DDR5, velocidade, módulos/slots), placa-mãe (fabricante, modelo, versão da BIOS) e armazenamento. O painel expandido também mostra o armazenamento atual por unidade (usado, livre, % com barra visual e alerta de pouco espaço) e a atividade de leitura/escrita em MB/s.
- A barra deve ter click-through (cliques atravessam), atalho global Ctrl+Shift+H para mostrar/ocultar, ícone na bandeja do sistema, posição configurável e suporte a múltiplos monitores e DPI 100/125/150%.
- Configurações persistem em JSON em %AppData%\DYHardwareMonitor\settings.json.
- Sem telemetria, sem conta, sem injeção em jogos, sem hook DirectX, sem overclock e sem controle de ventoinha.
- Limitação conhecida e documentada: sobre jogo em fullscreen exclusivo a barra pode não aparecer; a recomendação oficial é usar janela sem bordas (borderless).

STACK OBRIGATÓRIA (justifique por escrito se precisar desviar)
- C# com .NET 8 e WPF, padrão MVVM.
- Sensores de hardware com LibreHardwareMonitorLib; RAM e processos com APIs do Windows.
- Testes com xUnit. Sensores atrás de interfaces, com implementação mock para testes e desenvolvimento sem hardware.
- Estrutura: src/DYHardwareMonitor.App, src/DYHardwareMonitor.Core, src/DYHardwareMonitor.Sensors, src/DYHardwareMonitor.Tests, docs/, README.md, THIRD-PARTY-NOTICES.md.

REQUISITOS DO MVP
1. Barra superior always-on-top, transparente, cantos arredondados, altura entre 32 e 40 px, legível e com contraste adequado.
2. Coleta a cada 1 segundo por padrão (configurável: 500 ms, 1 s, 2 s), sem travar a interface: coleta fora da thread de UI e atualização via snapshots.
3. Sensor ausente, nulo ou sem permissão: exibir "N/D", continuar funcionando e explicar de forma curta na interface/ajuda. Nunca exibir 0 °C como se fosse leitura real.
4. Alertas visuais por limites configuráveis de temperatura e uso, com histerese/cooldown para não piscar nem spammar.
5. Painel expandido com sparklines de 60 s e top 5 processos por CPU e RAM.
6. Atalho global, menu na bandeja (mostrar/ocultar, modo interativo, configurações, iniciar com o Windows, sair) e alternância de click-through sem reiniciar.
7. Tela de configurações: métricas visíveis e ordem, tema claro/escuro, opacidade, tamanho da fonte, posição da barra, intervalo de atualização e limites de alerta.
8. Logs locais rotativos sem dados pessoais. Tratamento de settings.json corrompido ou de versão antiga sem crash.
9. Desempenho: meta de menos de 1% de CPU médio e menos de 150 MB de RAM; sem vazamento de memória em uso prolongado.
10. Tela "Meu PC" com detecção automática das peças usando LibreHardwareMonitorLib e WMI/CIM (Win32_Processor, Win32_VideoController, Win32_PhysicalMemory, Win32_BaseBoard, Win32_BIOS, Win32_DiskDrive/MSFT_PhysicalDisk), mais o armazenamento atual por unidade/volume via DriveInfo (usado, livre, % com barra visual, atenção acima de 85% e crítico acima de 95%, configurável) e atividade de leitura/escrita em MB/s via contadores PhysicalDisk, tratando unidade removível conectada/desconectada sem erro, com cache da detecção, botão de atualizar detecção e botões de copiar/exportar especificações em texto. Cuidado: AdapterRAM do WMI é impreciso acima de 4 GB de VRAM; prefira a biblioteca de sensores/driver para a VRAM. Nunca leia, exiba, copie ou exporte número de série, UUID ou identificador único do hardware. Peça não identificável aparece como N/D, sem inventar modelo.

MÉTODO DE TRABALHO (obrigatório)
- Trabalhe em etapas pequenas e verificáveis, nesta ordem: (0) fundação e barra com mock identificado como desenvolvimento; (1) sensores reais com fallback N/D; (2) click-through, atalho, tray, multi-monitor/DPI; (3) painel expandido, processos e alertas; (4) configurações, polimento, testes e build.
- Ao fim de cada etapa: compile a solução, rode os testes, corrija falhas e me entregue um resumo com: o que foi feito, arquivos criados/alterados, como executar, o que foi testado, limitações conhecidas e próximos passos. Não avance de etapa com build quebrado.
- Escreva testes unitários para formatação de valores, regras de alerta, histórico de 60 s e leitura de configurações. Use mocks para sensor presente, ausente, nulo e com exceção.
- Documente decisões técnicas relevantes em docs/decisions.md e limitações em docs/limitations.md. Mantenha THIRD-PARTY-NOTICES.md atualizado com as licenças das bibliotecas usadas.
- README.md em português com: o que é, requisitos, como compilar, como executar, permissões de administrador e por que podem ser necessárias, limitação de fullscreen exclusivo, privacidade (100% local) e solução de problemas.
- Não peça informações desnecessárias: tome decisões razoáveis, registre-as e siga. Pergunte apenas se uma decisão mudar o produto de forma irreversível.
- Não adicione recursos fora do MVP (FPS, benchmark, overclock, nuvem). Apenas deixe a arquitetura preparada para FPS/frametime via PresentMon numa versão futura, sem implementá-lo agora.

CRITÉRIOS DE ACEITE DO MVP
- Abrir o app mostra a barra no topo em menos de 3 segundos, com valores plausíveis comparáveis ao Gerenciador de Tarefas/HWMonitor, respeitadas diferenças de método de medição.
- Cliques atravessam a barra sobre aplicativo comum e jogo em janela sem bordas.
- Ctrl+Shift+H oculta e mostra a barra repetidamente sem duplicar janelas nem travar.
- Sem permissão de administrador, o app abre, mostra o que consegue e explica o que falta.
- Com sensor indisponível, mostra N/D e segue atualizando o restante.
- Fechar e reabrir restaura posição e configurações.
- A aba "Meu PC" exibe processador, placa de vídeo, RAM, placa-mãe e armazenamento conferindo com o Gerenciador de Dispositivos/msinfo32; o usado/livre de cada unidade confere com o Explorador de Arquivos; e o texto copiado/exportado não contém número de série.
- Suspender e retomar o Windows não congela os valores.
- Build de Release gera executável win-x64 executável fora do ambiente de desenvolvimento, com instruções no README.

Comece pela Etapa 0. Antes de codar, apresente em no máximo 20 linhas o plano da etapa, a estrutura de pastas e os riscos que você enxerga. Depois implemente, compile, teste e reporte conforme o método acima.
```

### Prompt de revisão (QA) para usar depois de cada etapa
```text
Atue como QA sênior e revisor de código do DY Hardware Monitor. Revise o que foi implementado nesta etapa contra o PRD e os critérios de aceite. Procure especificamente: métricas simuladas disfarçadas de reais, sensor ausente virando 0, vazamento de memória/handles, coleta bloqueando a UI, click-through falhando, atalho global duplicado, quebra com DPI/multi-monitor, settings corrompido causando crash, consumo excessivo de CPU/RAM, peça do PC detectada errada ou inventada, VRAM incorreta vinda do AdapterRAM do WMI e qualquer vazamento de número de série/UUID na tela, na cópia ou na exportação de especificações. Liste os achados por severidade (crítico/alto/médio/baixo) com arquivo e linha, proponha a correção e só aprove a etapa se não houver achado crítico ou alto em aberto.
```

---

## 13. Ideias adicionais priorizadas (backlog de oportunidades)
1. **FPS + frametime + 1% low** (v1.0) — o recurso que mais aproxima do Afterburner sem injeção, via PresentMon.
2. **Detector de gargalo em linguagem simples** (v2.0) — transforma números em diagnóstico.
3. **Relatório de sessão** — máximas, médias e tempo quente; útil para comparar antes/depois de trocar pasta térmica ou gabinete.
4. **Perfil automático por aplicativo** — jogo abre, perfil Jogo; IDE abre, perfil Trabalho.
5. **Modo benchmark comparável de 60 s** com exportação.
6. **Modo streamer** — barra fora da captura quando possível.
7. **Saúde de SSD, rede/ping e bateria** como módulos opcionais.
8. **Custo de energia da sessão** a partir de watts medidos.

## 14. Decisões que faltam (do dono do produto)
- Nome final e identidade visual (cores/logo) do DY.
- FPS entra no MVP ou fica na v1.0? Recomendação PO: **v1.0**, para validar overlay e sensores primeiro.
- Projeto aberto (open source) ou fechado? Afeta licença, distribuição e confiança do antivírus.
- Distribuição inicial: executável portátil, instalador ou Microsoft Store?
