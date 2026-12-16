# Decisões técnicas

## D1 — Stack C#/.NET 8 + WPF
Melhor equilíbrio para janela transparente always-on-top, interoperação
Win32 (click-through, atalho global, bandeja, DPI) e bibliotecas de
sensores no Windows. Electron seria pesado para um monitor; Tauri/Rust tem
sensores de temperatura fracos no Windows.

## D2 — Overlay always-on-top com click-through, sem injeção
A barra é uma janela WPF transparente sempre no topo. Funciona na área de
trabalho e em jogos em janela sem bordas. Não injetamos em processos nem
interceptamos DirectX/Vulkan/OpenGL, por risco com anti-cheat e
complexidade. Limitação assumida: fullscreen exclusivo pode cobrir a barra.

## D3 — Interface consome snapshots, nunca lê sensor direto
Fluxo: sensores → serviço de coleta → snapshot consolidado → regras de
alerta → interface. Permite mock na Sprint 0, testes sem hardware e troca
de biblioteca de sensores sem tocar na UI.

## D4 — Valor nulo significa sensor indisponível ("N/D")
Métricas são anuláveis de ponta a ponta. Zero só aparece quando zero é a
leitura real. Dado simulado é sempre marcado (`IsSimulated`) e identificado
na interface.

## D5 — Privacidade por desenho
O modelo de peças (`PcSpecs`) não possui campo de número de série ou UUID.
Não há telemetria nem rede no MVP. Logs e exportações não contêm dados
pessoais.

## D7 — Movimento e efeitos com orçamento de desempenho
Animações curtas (180–420 ms) com easing, usando opacidade e transformações
aceleradas por GPU: entrada da barra, expandir/recolher, transição de abas,
pulso do status e brilho do logo. Efeito bonito não pode custar FPS: o
consumo continua medido contra as metas do PRD e a Sprint 4 adiciona a
opção de reduzir animações. Detalhes em `docs/design-efeitos.md`.

## D6 — EnableWindowsTargeting no projeto WPF
Permite compilar o aplicativo WPF em CI/Linux para validação de build.
A execução continua exigindo Windows 10/11; sensores e overlay só são
validados de verdade no Windows.
