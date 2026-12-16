# DesktopApp — SIBINAC

## Visão geral

O DesktopApp é a aplicação Windows do SIBINAC, desenvolvida em C# com Windows Forms e .NET Framework 4.8. Reúne o menu lateral, a autenticação, a captura de boletins biométricos, os ecrãs de perícia e a área Face Expert.

## Tecnologias e requisitos

- Windows e .NET Framework 4.8.
- Visual Studio com o Developer Pack do .NET Framework 4.8, ou MSBuild compatível.
- C# (versão definida como `latest` no projecto).
- SQLite através de `Microsoft.Data.Sqlite`.
- `NTwain` para comunicação com scanners TWAIN; a utilização de scanner requer o controlador do fabricante.
- O login web utiliza a API central do SIBINAC. Em desenvolvimento, pode usar o servidor Vite do WebApp.

## Estrutura do projecto

```text
DesktopApp/
├── README.md
└── SibinacDesktop/
    ├── Program.cs
    ├── SibinacDesktop.csproj
    ├── SibinacDesktop.slnx
    ├── App.config
    ├── Controls/
    │   ├── EstiloSibinac.cs
    │   ├── EstiloTabela.cs
    │   ├── IconGroupBox.cs
    │   ├── Icones.cs
    │   └── Paleta.cs
    ├── Database/
    │   └── InicializadorDeBaseDeDados.cs
    ├── Forms/
    │   ├── AoVivo/
    │   │   └── FaceExpert/
    │   ├── Dashboard/
    │   ├── Latente/
    │   ├── Main/
    │   └── Pericia/
    ├── Models/
    ├── Properties/
    ├── Resources/
    └── Services/
```

### Organização dos formulários

| Pasta | Conteúdo principal |
|---|---|
| `Forms/Main/` | Menu lateral, splash screens, autenticação desktop e popup de confirmação |
| `Forms/Dashboard/` | Página principal dos módulos |
| `Forms/Latente/` | Selecção de workflow, captura e submissão de boletins |
| `Forms/AoVivo/FaceExpert/` | Painel Face Expert, criação de casos e detalhes |
| `Forms/Pericia/` | Fila de trabalho, análise, edição e comparação biométrica |

Os formulários WinForms mantêm os ficheiros `.cs`, `.Designer.cs` e, quando aplicável, `.resx` juntos na pasta do respectivo módulo.

## Arranque, autenticação e navegação

1. `Program.cs` inicia a aplicação e apresenta o ecrã de verificação inicial.
2. O DesktopApp verifica os serviços necessários, inicia o serviço local de autenticação e abre o login no portal web.
3. Após autenticação web, o menu lateral fica disponível. As opções são filtradas pelo nível de acesso do utilizador.
4. Ao seleccionar uma opção, o DesktopApp apresenta o splash do módulo e pede autenticação desktop. Depois de validada, abre o formulário correspondente.
5. Os formulários principais usam a área de trabalho à direita do menu lateral. A largura reservada ao menu é de 150 px.

O splash de módulo mantém o tamanho definido no Designer (620 × 340 px) e é centrado na área útil. O splash de arranque ocupa a área disponível ao lado do menu.

Se já existir uma aba de login SIBINAC num navegador suportado, o DesktopApp tenta reutilizá-la e força um novo login. Os navegadores suportados nesta detecção incluem Edge, Chrome, Firefox, Brave e Opera. O fecho de janelas principais apresenta o popup de confirmação do sistema; transições internas autorizadas não interrompem o fluxo com uma confirmação.

### Categorias do menu lateral

| Categoria | Opções apresentadas |
|---|---|
| Gerenciador | Página Principal, Manutenção de Dados, Visualizador Central e Preferências do Usuário |
| Latente | Aquisição de Boletim, Página Principal, Manutenção de Dados e Comparar Registo |
| Pessoa | Perito Latentes, Página Principal e Comparar Registo |
| Ao Vivo | Página Principal, Aquisição ao Vivo, Face Expert e Monitorização em Tempo Real |

As opções sem um formulário dedicado são encaminhadas para a página principal genérica do módulo. A existência da opção no menu não significa que o respectivo fluxo especializado já esteja implementado.

## Módulos e fluxos

### Latente — captura de boletim

O fluxo principal é:

```text
FormSelecaoWorkflow → FormCapturaBoletim → submissão do boletim
```

`FormSelecaoWorkflow` apresenta as opções **Captura de Boletim** e **Acesso Legítimo**. A captura está disponível; o workflow Acesso Legítimo ainda apresenta uma mensagem de funcionalidade futura.

`FormCapturaBoletim` reúne aquisição de imagens, controlo do scanner, parâmetros de resolução/ADF, imagens adquiridas e dados demográficos. O fluxo divide-se em três etapas: aquisição e dados, tratamento e segmentação, pesquisa e submissão. As zonas biométricas podem ser ajustadas no ecrã; a seta junto aos parâmetros recolhe ou expande somente o painel de parâmetros de aquisição. Os painéis laterais ajustam a largura à área disponível.

### Perícia biométrica

O `PeritoDashboardForm` apresenta a fila de trabalho, filtros e acesso à análise de um caso. A tabela de trabalho contém as colunas:

**ID, ID do dossiê, Tipo de registo, Data, Prioridade, Utilizador, Estado e Nota.**

Os formulários do módulo incluem análise pericial, edição de impressão digital, comparação biométrica, parâmetros de pesquisa e detalhes de transacção. O fluxo de interface é:

```text
PeritoDashboardForm → AnalisePericialForm → EditorImpressaoForm / ComparacaoBiometricaForm
```

### Ao Vivo — Face Expert

**Face Expert** abre após o splash e a autenticação desktop. O `FormExpert` disponibiliza as vistas **Painel**, **Casos**, **Identidades** e **Lineups**, com pesquisa e filtros de casos, criação de caso e consulta de detalhes. Os casos são gravados no SQLite partilhado e estão também disponíveis na API central em `GET`/`POST /api/face-expert/casos` (nível de acesso Expert ou superior).

> **Limitação funcional:** os cartões de Identidades e Lineups continuam a usar dados demonstrativos; não existe ainda reconhecimento facial, comparação biométrica facial ou persistência dessas entidades. Não use esses cartões como resultados periciais reais.

As opções **Aquisição ao Vivo** e **Monitorização em Tempo Real** ainda não têm formulários especializados e, neste momento, usam a página principal genérica.

### Página principal

`FormPaginaPrincipal` é a página de entrada dos módulos e o destino de navegação genérico quando ainda não existe um formulário especializado para uma opção.

## Serviços e configuração

| Serviço | Responsabilidade |
|---|---|
| `AuthApiService` | Recebe e gere a sessão autenticada pelo portal web através do serviço local em `127.0.0.1:47832` |
| `ServidoresLocais` | Verifica a API central em `127.0.0.1:5080` e, em desenvolvimento, tenta iniciar o projecto da API se necessário |
| `BrowserTabManager` | Detecta e reutiliza uma aba de login SIBINAC em navegadores suportados |
| `DatabaseService` e `InicializadorDeBaseDeDados` | Acesso e inicialização da base de dados SQLite |
| `ScannerService` | Aquisição através de dispositivos TWAIN |
| `ConfirmacaoFecho` | Confirma o fecho de formulários e permite transições internas sem confirmação |
| `AreaAplicacao` | Calcula a área útil reservada aos formulários, excluindo o menu lateral |

As principais definições estão em `SibinacDesktop/App.config`:

```xml
<appSettings>
  <add key="WebLoginUrl" value="http://127.0.0.1:5080/login?launcher=sibinac" />
  <add key="WebLoginUrlFallback" value="http://localhost:5173/login?launcher=sibinac" />
  <add key="DatabasePath" value="" />
</appSettings>
```

`WebLoginUrlFallback` é usado para o servidor de desenvolvimento Vite. Um `DatabasePath` vazio deixa a aplicação usar a resolução de caminho definida pelo serviço de base de dados.

### Base de dados partilhada com a API

O DesktopApp lê e grava directamente no SQLite. A API iniciada pelo DesktopApp recebe o mesmo caminho automaticamente; se a API já estiver a correr com outro ficheiro, o DesktopApp interrompe o arranque com um erro explícito para evitar divergência de dados.

Para escolher outro ficheiro, defina `SIBINAC_DATABASE_PATH` no ambiente do DesktopApp. A variável tem precedência sobre `DatabasePath`. Ao executar a API separadamente, configure o mesmo caminho através de `Database__Path` ou `Database:Path`:

```powershell
$env:SIBINAC_DATABASE_PATH = "C:\Dados\Sibinac\sibinac.db"
$env:Database__Path = "C:\Dados\Sibinac\sibinac.db"
```

O WebApp usa a API central e não mantém uma base de dados própria. O MobileApp mantém SQLite local para cache e operações offline, mas sincroniza ocorrências com a API; para partilhar os dados, todos os clientes devem apontar para a API ligada ao mesmo ficheiro SQLite.

## Compilar e executar

Na raiz do repositório, com o SDK .NET e as dependências restauradas:

```powershell
dotnet build "DesktopApp\SibinacDesktop\SibinacDesktop.csproj"
```

Alternativamente, no Developer Command Prompt do Visual Studio:

```powershell
msbuild "DesktopApp\SibinacDesktop\SibinacDesktop.csproj" /p:Configuration=Release
```

Também é possível abrir `DesktopApp\SibinacDesktop\SibinacDesktop.slnx` ou o ficheiro `.csproj` no Visual Studio. O executável de desenvolvimento é produzido em `DesktopApp\SibinacDesktop\bin\Debug\SibinacDesktop.exe`.

Para a autenticação, a API central deve estar disponível na porta 5080, ou o projecto `ApiServer` deve poder ser localizado para arranque automático. O WebApp de desenvolvimento pode estar disponível na porta 5173. Para digitalizar, instale e teste previamente o controlador TWAIN do scanner.

## Resolução de problemas

- **O login web não conclui:** confirme a disponibilidade da API na porta 5080 ou do WebApp na porta 5173 e verifique se a porta local 47832 está disponível.
- **Uma opção de menu não abre um ecrã especializado:** confirme se o fluxo já foi implementado; opções ainda sem formulário usam a página principal genérica.
- **O scanner não aparece:** confirme que o dispositivo está ligado e que o controlador TWAIN do fabricante está instalado.
- **Erro de acesso à base de dados:** confirme o valor de `DatabasePath`, as permissões de leitura/escrita e se outro processo mantém o ficheiro bloqueado.
- **Acesso negado a um módulo:** confirme se o utilizador tem o nível de acesso exigido para essa opção.

## Convenções de interface

Os formulários partilham a paleta institucional definida em `Controls/Paleta.cs` e o estilo base em `Controls/EstiloSibinac.cs`. Para tabelas, usar `EstiloTabela` sempre que aplicável. Manter cada formulário e o seu Designer na pasta do respectivo módulo.
