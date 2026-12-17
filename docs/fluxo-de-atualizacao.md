# Fluxo de atualização sem acumular pastas

O projeto vive em **uma única pasta** no PC do dono do produto. Nenhuma sprint cria
pasta nova: cada entrega atualiza os arquivos dessa mesma pasta.

## Opção recomendada: GitHub (uma clonagem, atualizações com git pull)

1. Criar um repositório privado `dy-hardware-monitor` no GitHub.
2. Clonar uma única vez, por exemplo em `C:\Projetos\dy-hardware-monitor`.
3. Copiar os arquivos da Sprint 0 para dentro dele e fazer o primeiro push.
4. Autorizar o aplicativo do Muse nesse repositório, para o assistente
   conseguir enviar as próximas sprints.
5. A cada sprint aprovada, atualizar a mesma pasta com:

```powershell
cd C:\Projetos\dy-hardware-monitor
git pull
dotnet run --project src/DYHardwareMonitor.App
```

Vantagens: histórico completo de versões, nenhuma pasta duplicada, nenhum
ZIP acumulado e possibilidade de voltar a qualquer sprint anterior.

## Opção sem GitHub: ZIP sobre a mesma pasta

1. Extrair a Sprint 0 uma única vez em `C:\Projetos\dy-hardware-monitor`.
2. Nas sprints seguintes, extrair o ZIP **sobre a mesma pasta** e escolher
   "Substituir os arquivos no destino" quando o Windows perguntar.
3. Apagar o ZIP depois de extrair.
4. Nunca extrair como `dy-hardware-monitor (1)`, `(2)` etc.: se o Windows
   sugerir outro nome, é sinal de que a pasta de destino está errada.

Limitação: arquivo removido do projeto em uma sprint não é apagado
automaticamente por esse método, e não há histórico de versões. Por isso o
GitHub é a opção recomendada.

## Espaço em disco

- Código-fonte do projeto: menos de 1 MB na Sprint 0 (ZIP de 58 KB).
- Pastas `bin` e `obj`, geradas ao compilar, podem ser apagadas a qualquer
  momento com `dotnet clean` e são recriadas no próximo build.
- O .NET 8 SDK é instalado uma única vez e serve para todas as sprints.
