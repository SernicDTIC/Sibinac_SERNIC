# DesktopApp — SIBINAC

## Visão geral

O DesktopApp é a aplicação Windows do SIBINAC, desenvolvida em C# com Windows Forms e .NET Framework 4.8. Reúne o menu lateral, a autenticação, a captura de boletins biométricos, os ecrãs de perícia e a área Face Expert.

## Tecnologias e requisitos

- Windows e .NET Framework 4.8.
- Visual Studio com o Developer Pack do .NET Framework 4.8, ou MSBuild compatível.
- C# (versão definida como `latest` no projecto).
- PostgreSQL através de `Npgsql` (base/schema `sibinac`, script `Database/sibinac_db(actualizado).sql`).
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
    │   │   ├── AquisicaoAoVivo/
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
| `Forms/Latente/` | Selecção de workflow, captura, importação de estúdio (`FormImportarBoletimEstudio`), introdução de ID (`FormIntroduzirId`) e submissão (`FormSubmissaoBoletim`) |
| `Forms/AoVivo/AquisicaoAoVivo/` | Dashboard (`FormDashboardAquisicao`), nova aquisição (`FormNovaAquisicao`), registos (`FormRegistosAquisicao`), editor de imagem biométrica (`FormEditorImagemBiometrica`), boletim de registo policial (`FormBoletimRegistoPolicial`), verificação (`FormVerificacaoSubmissao`) e sucesso (`FormSucessoAquisicao`) |
| `Forms/AoVivo/FaceExpert/` | Painel Face Expert (`FormExpert`), criação de casos (`FormNovoCaso`), detalhes (`FormDetalhesCaso`) e identidades (`FormIdentidadeExpert`) |
| `Forms/Pericia/` | Fila de trabalho, análise, edição, comparação biométrica, histórico de transações e gestão de pessoas (`GestaoPessoasForm`) |

Os formulários WinForms mantêm os ficheiros `.cs`, `.Designer.cs` e, quando aplicável, `.resx` juntos na pasta do respectivo módulo.

## Arranque, autenticação e navegação

1. `Program.cs` inicia a aplicação e apresenta o ecrã de verificação inicial.
2. O DesktopApp verifica os serviços necessários, inicia o serviço local de autenticação e abre o login no portal web.
3. Após autenticação web, o menu lateral fica disponível. As opções são filtradas pelo nível de acesso do utilizador.
4. Ao seleccionar uma opção, o DesktopApp apresenta o splash do módulo e pede autenticação desktop. Depois de validada, abre o formulário correspondente.
5. Os formulários principais usam a área de trabalho à direita do menu lateral. A largura reservada ao menu é de 150 px.

O arranque automático da API central continua activo. Utilizadores com perfil **SuperAdmin** podem abrir **Página Principal** no menu **Gerenciador** e seleccionar o cartão **Integrações e APIs** para consultar o estado e iniciar a API pela interface, sem abrir CMD ou PowerShell. A API fica disponível em `http://127.0.0.1:5080`.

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

### Latente — captura e submissão de boletim

O fluxo principal é:

```text
FormSelecaoWorkflow → FormCapturaBoletim / FormImportarBoletimEstudio → FormIntroduzirId → FormSubmissaoBoletim
```

`FormSelecaoWorkflow` apresenta as opções **Captura de Boletim** e **Acesso Legítimo**. A captura está disponível; o workflow Acesso Legítimo ainda apresenta uma mensagem de funcionalidade futura.

`FormCapturaBoletim` reúne aquisição de imagens, controlo do scanner, parâmetros de resolução/ADF, imagens adquiridas e dados demográficos, complementado por `FormImportarBoletimEstudio`, `FormIntroduzirId` e `FormSubmissaoBoletim`. As zonas biométricas podem ser ajustadas no ecrã; a seta junto aos parâmetros recolhe ou expande somente o painel de parâmetros de aquisição.

### Perícia biométrica

O `PeritoDashboardForm` apresenta a fila de trabalho, filtros e acesso à análise de um caso. A tabela de trabalho contém as colunas:

**ID, ID do dossiê, Tipo de registo, Data, Prioridade, Utilizador, Estado e Nota.**

Os formulários do módulo incluem análise pericial, edição de impressão digital, comparação biométrica, parâmetros de pesquisa e detalhes de transacção. O fluxo de interface é:

```text
PeritoDashboardForm → AnalisePericialForm → EditorImpressaoForm / ComparacaoBiometricaForm
```

### Ao Vivo — Aquisição ao Vivo

O módulo **Aquisição ao Vivo** (`Forms/AoVivo/AquisicaoAoVivo/`) possui fluxo completo com serviços próprios (`AquisicaoModels`, `AquisicaoStorageService`, `BoletimImpressaoService`, `ImagemProcessamentoService`):

```text
FormDashboardAquisicao → FormNovaAquisicao → FormEditorImagemBiometrica → FormBoletimRegistoPolicial → FormVerificacaoSubmissao → FormSucessoAquisicao
```

Permite também consultar registos anteriores através de `FormRegistosAquisicao`.

### Ao Vivo — Face Expert

**Face Expert** abre após o splash e a autenticação desktop. O `FormExpert` disponibiliza as vistas **Painel**, **Casos**, **Identidades** (`FormIdentidadeExpert`) e **Lineups**, com pesquisa e filtros de casos, criação de caso e consulta de detalhes. Os casos são gravados na tabela `sibinac.tbl_face_expert_caso` do PostgreSQL partilhado e estão também disponíveis na API central em `GET`/`POST /api/face-expert/casos` (nível de acesso Expert ou superior).

> **Limitação funcional:** os cartões de Identidades e Lineups continuam a usar dados demonstrativos; não existe ainda reconhecimento facial, comparação biométrica facial ou persistência dessas entidades. Não use esses cartões como resultados periciais reais.

A opção **Monitorização em Tempo Real** ainda não tem formulário especializado e usa a página principal genérica.

### Página principal

`FormPaginaPrincipal` é a página de entrada dos módulos e o destino de navegação genérico quando ainda não existe um formulário especializado para uma opção.

## Serviços e configuração

| Serviço | Responsabilidade |
|---|---|
| `AuthApiService` | Recebe e gere a sessão autenticada pelo portal web através do serviço local em `127.0.0.1:47832` |
| `ServidoresLocais` | Verifica a API central em `127.0.0.1:5080` e, em desenvolvimento, tenta iniciar o projecto da API se necessário |
| `BrowserTabManager` | Detecta e reutiliza uma aba de login SIBINAC em navegadores suportados |
| `DatabaseService` e `InicializadorDeBaseDeDados` | Acesso e inicialização da base de dados PostgreSQL (`schema sibinac`) |
| `AquisicaoStorageService`, `BoletimImpressaoService`, `ImagemProcessamentoService` | Persistência, impressão e processamento de imagem do módulo Aquisição ao Vivo |
| `ScannerService` | Aquisição através de dispositivos TWAIN |
| `ConfirmacaoFecho` | Confirma o fecho de formulários e permite transições internas sem confirmação |
| `AreaAplicacao` | Calcula a área útil reservada aos formulários, excluindo o menu lateral |

As principais definições estão em `SibinacDesktop/App.config`:

```xml
<appSettings>
  <add key="WebLoginUrl" value="http://127.0.0.1:5080/login?launcher=sibinac" />
  <add key="WebLoginUrlFallback" value="http://localhost:5173/login?launcher=sibinac" />
  <add key="PostgresConnectionString" value="Host=localhost;Port=5432;Database=sibinac;Username=postgres;Password=postgres;Search Path=sibinac" />
  <add key="DatabasePath" value="" />
</appSettings>
```

`WebLoginUrlFallback` é usado para o servidor de desenvolvimento Vite. `DatabasePath` é mantido apenas como referência legada de SQLite.

### Base de dados partilhada com a API

O DesktopApp e o ApiServer partilham a mesma base **PostgreSQL** (`sibinac`, schema `sibinac`, criado por `Database/sibinac_db(actualizado).sql`). No arranque, `ServidoresLocais` verifica via `POST /api/internal/database-check` se ambos devolvem o mesmo `database_id` em `tbl_database_info WHERE id = 1`.

Para apontar ambos os componentes para outro servidor/base PostgreSQL, defina `SIBINAC_PG_CONNECTION` no ambiente (tem precedência sobre `App.config` e `appsettings.json`):

```powershell
$env:SIBINAC_PG_CONNECTION = "Host=localhost;Port=5432;Database=sibinac;Username=postgres;Password=postgres;Search Path=sibinac"
```

> **Nota técnica:** em `ServidoresLocais.cs` (linhas 111–112), o arranque automático da API ainda exporta as variáveis legadas `Database__Path` e `SIBINAC_DATABASE_PATH` em vez de `SIBINAC_PG_CONNECTION` / `Database__ConnectionString`. Se iniciar a API manualmente ou usar uma base não padrão, configure `SIBINAC_PG_CONNECTION` ou `ApiServer/appsettings.json`.

O WebApp usa a API central e não mantém uma base de dados própria. O MobileApp mantém SQLite local para cache offline, mas sincroniza ocorrências com a API.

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
