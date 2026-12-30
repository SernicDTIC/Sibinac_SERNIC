# SIBINAC — Sistema Biométrico Nacional Criminal

## Visão Geral

O SIBINAC (Sistema Biométrico Nacional Criminal) é uma plataforma integrada de gestão biométrica e processamento de boletins de identificação criminal. O sistema é composto por quatro componentes principais que trabalham em conjunto para fornecer um fluxo completo de trabalho:

```
┌─────────────────────────────────────────────────────────────────┐
│                        SIBINAC ECOSYSTEM                        │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐          │
│  │  DesktopApp  │  │   WebApp     │  │  MobileApp   │          │
│  │  (WinForms)  │  │  (React PWA) │  │  (Android)   │          │
│  │              │  │              │  │              │          │
│  │ • Captura    │  │ • Consulta   │  │ • Ocorrências│          │
│  │ • Perícia    │  │ • Dashboard  │  │ • Alertas    │          │
│  │ • Comparação │  │ • Relatórios │  │ • Offline    │          │
│  └──────┬───────┘  └──────┬───────┘  └──────┬───────┘          │
│         │                 │                 │                   │
│         └─────────────────┼─────────────────┘                   │
│                           │                                     │
│                    ┌──────▼───────┐                             │
│                    │  ApiServer   │                             │
│                    │  (.NET 8)    │                             │
│                    │              │                             │
│                    │ • REST API   │                             │
│                    │ • PostgreSQL │                             │
│                    │ • Auth       │                             │
│                    └──────────────┘                             │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

## Componentes do Sistema

### 1. DesktopApp (WinForms)
**Tecnologia**: .NET Framework 4.8, C# WinForms  
**Localização**: `DesktopApp/SibinacDesktop/`  
**Propósito**: Aplicação principal para captura de boletins, análise pericial e comparação biométrica.

**Módulos**:
- **Latente** (MLE): Selecção de workflow com 3 cartões centralizados (`FormSelecaoWorkflow`), captura de boletins (`FormCapturaBoletim`), digitalização (`FormDigitalizacaoBoletim`), gestão de boletins digitalizados com estado de captura (`FormCarregarBoletimDigitalizado`), importação de estúdio (`FormImportarBoletimEstudio`), introdução de ID (`FormIntroduzirId`) e submissão (`FormSubmissaoBoletim`)
- **Perícia** (Reviewer): Fila de trabalho, análise, comparação biométrica, histórico de transações e gestão de pessoas
- **Ao Vivo — Aquisição ao Vivo**: Dashboard, nova aquisição, registos, editor de imagem biométrica, boletim de registo policial, verificação e submissão
- **Ao Vivo — Face Expert**: Painel, casos, criação, detalhes e identidades (`FormIdentidadeExpert`)
- **Main e Dashboard**: Navegação lateral (`Página Principal` sempre em primeiro), ecrã de boas-vindas responsivo (`FormBemVindo`), popup **Sobre o Sistema** (`FormInfoSistema`), indicador circular transparente (`FormProgressBar`), popup de confirmação de fecho/saída (`FormPopupConfirmacao`) e autenticação desktop

**Funcionalidades**:
- Digitalização de boletins com scanner TWAIN, mensagens amigáveis de erro e importação em estúdio
- Aquisição ao vivo com processamento de imagem, impressão de boletim policial e armazenamento dedicado
- Segmentação de zonas de interesse (delimitadores azuis/amarelos)
- Extração e edição de minúcias de impressões digitais e comparação biométrica 1:1 e 1:N
- Painel Face Expert com casos persistidos no PostgreSQL e sincronizados com a API central
- Autenticação web e desktop com navegação organizada por nível de acesso e retorno automático ao ecrã de boas-vindas ao fechar módulos

Consulte [DesktopApp/README.md](DesktopApp/README.md) para a estrutura actual, os fluxos e o estado de implementação dos módulos.

### 2. WebApp (Portal Web)
**Tecnologia**: React 18, Vite, JavaScript, PWA  
**Localização**: `WebApp/`  
**Propósito**: Portal web para consulta de registos, dashboard, relatórios e administração.

**Funcionalidades**:
- Autenticação com token JWT
- Pesquisa de registos biométricos
- Ficha detalhada de registos com imagens
- Dashboard com indicadores
- Fila operacional de boletins
- Relatórios e exportações CSV
- Administração de utilizadores
- Tabelas de apoio
- PWA com suporte offline (IndexedDB)

### 3. MobileApp (Android)
**Tecnologia**: Kotlin, Jetpack Compose, Android SDK  
**Localização**: `MobileApp/`  
**Propósito**: Aplicação móvel para ocorrências, alertas e acompanhamento em campo.

**Funcionalidades**:
- Login com biometria (Face/Touch ID)
- Criação de ocorrências com GPS e fotos
- Sincronização offline-first
- Alertas e notificações push
- Pesquisa de registos
- Acompanhamento de estado de registos
- Modo campo para utilizadores em deslocação

### 4. ApiServer (Backend)
**Tecnologia**: .NET 8, ASP.NET Core Minimal API, PostgreSQL (`Npgsql` 8.0.5)  
**Localização**: `ApiServer/`  
**Propósito**: API REST central que serve todos os clientes.

**Funcionalidades**:
- Autenticação e gestão de sessões
- API REST para todos os módulos (incluindo Face Expert e Mobile)
- Base de dados PostgreSQL central partilhada (schema `sibinac`)
- Verificação loopback de base partilhada (`POST /api/internal/database-check`)
- Sistema de auditoria
- Níveis de acesso (1-5)
- Upload de imagens e ficheiros
- Sincronização de dados

## Arquitectura de Dados

### Base de Dados PostgreSQL (Central)
A base de dados central é partilhada entre DesktopApp e ApiServer no PostgreSQL (base `sibinac`, schema `sibinac`, script `Database/sibinac_db(actualizado).sql`):
- **DesktopApp**: `PostgresConnectionString` em `DesktopApp/SibinacDesktop/App.config` (ou variável `SIBINAC_PG_CONNECTION`)
- **ApiServer**: `Database:ConnectionString` em `ApiServer/appsettings.json` (ou variável `SIBINAC_PG_CONNECTION`)

Em bases existentes com tabelas de domínio mas sem as tabelas de autenticação, use `Database/migracao_usuarios_sibinac.sql` em vez de reaplicar o script completo.
- **MobileApp**: SQLite local para cache e operação offline, com sincronização para a API central

String padrão de ligação local:
`Host=localhost;Port=5432;Database=sibinac;Username=postgres;Password=postgres;Search Path=sibinac`

### Tabelas e Vistas Principais (`schema sibinac`)
- **Identidade e controlo**: `tbl_usuario`, `tbl_sessao`, `tbl_auditoria`, `tbl_database_info`, `tbl_operador`, `tbl_estacao_config`
- **Registos e boletins**: `tbl_pessoa`, `tbl_ficha`, `tbl_alcunha`, `tbl_filiacao`, `tbl_documento`, `tbl_processo`, `tbl_auto`, `tbl_boletim`, `tbl_boletim_infraccao`, `tbl_boletim_base`, `tbl_imagem`, `tbl_zona`
- **Perícia**: `tbl_analise_pericia`, `tbl_historico_workflow`, `tbl_comparacao_biometrica`, `tbl_edicao_impressao`, `tbl_filtro_favorito_pericia`
- **Ao Vivo e Face Expert**: `tbl_aquisicao_aovivo`, `tbl_aquisicao_imagem`, `tbl_face_expert_caso`
- **Mobile**: `tbl_ocorrencia`, `tbl_ocorrencia_evento`
- **Catálogos e geografia**: `tbl_sexo`, `tbl_estado_civil`, `tbl_tipo_registo`, `tbl_infraccao`, `tbl_base_pesquisa`, `tbl_tipo_boletim`, `tbl_tipo_impressao`, `tbl_isencao`, `tbl_nacionalidade`, `tbl_provincia`, `tbl_distrito`, `tbl_posto`, `tbl_localidade`, `tbl_morada`
- **Vistas**: `vw_captura`, `vw_fila_operacional`

## Fluxo de Trabalho Típico

### 1. Captura de Boletim (DesktopApp - MLE)
1. Operador abre `FormCapturaBoletim`
2. Digitaliza boletim com scanner
3. Segmenta zonas de interesse (azul/amarelo)
4. Preenche dados demográficos
5. Submete boletim → status "Submetido"

### 2. Análise Pericial (DesktopApp - Reviewer)
1. Perito abre `PeritoDashboardForm`
2. Selecciona caso pendente da fila
3. Abre `AnalisePericialForm`
4. Classifica qualidade de cada impressão
5. Edita minúcias se necessário
6. Executa comparação biométrica
7. Aprova e submete para base de dados

### 3. Consulta Web (WebApp)
1. Utilizador autentica no portal
2. Pesquisa registos por critérios
3. Visualiza ficha detalhada com imagens
4. Acede a relatórios e dashboards
5. Administra utilizadores (se nível ≥ 4)

### 4. Ocorrências Mobile (MobileApp)
1. Utilizador autentica com biometria
2. Cria ocorrência com GPS/foto
3. Dados guardados offline em SQLite
4. Sincronização automática quando online
5. Equipa recebe alertas e acompanha estado

## Níveis de Acesso

| Nível | Nome | Permissões |
|-------|------|------------|
| 1 | Consulta | Apenas leitura no web |
| 2 | Operador | Captura de boletins, ocorrências mobile |
| 3 | Expert | Análise pericial, comparação biométrica |
| 4 | Administrador | Gestão completa, relatórios, admin |
| 5 | SuperAdmin | Acesso total ao sistema |

## Segurança

- **Autenticação**: Token JWT com expiração
- **Autorização**: Níveis de acesso baseados em perfil
- **Auditoria**: Todas as operações são registadas
- **Senhas**: Hash SHA-256 com sal fixo (produção deve usar bcrypt)
- **HTTPS**: Recomendado para produção
- **CORS**: Configurado para permitir origens específicas

## Instalação e Configuração

### Pré-requisitos
- .NET 8 SDK (para ApiServer)
- .NET Framework 4.8 (para DesktopApp)
- PostgreSQL (base `sibinac`, schema `sibinac` criado com `Database/sibinac_db(actualizado).sql`)
- Node.js 18+ (para WebApp)
- Android Studio (para MobileApp)

### Configuração Rápida
1. **ApiServer**: `dotnet run` na pasta `ApiServer/`
2. **DesktopApp**: Abrir `DesktopApp/SibinacDesktop/SibinacDesktop.slnx` ou `SibinacDesktop.csproj` no Visual Studio
3. **WebApp**: `npm install && npm run dev` na pasta `WebApp/`
4. **MobileApp**: Abrir no Android Studio e compilar

Ver documentação detalhada em:
- [ApiServer](ApiServer/README.md)
- [DesktopApp](DesktopApp/README.md)
- [WebApp](WebApp/README.md)
- [MobileApp](MobileApp/README.md)

## Métricas de Código (19/12/2026)

Contagem excluindo pastas geradas e dependências (`node_modules`, `dist`, `bin`, `obj`, `build`, `.gradle`, `.vs`, `.git`, `.idea` e `package-lock.json`).

| Sistema | Ficheiros | Linhas de Código |
|---------|----------:|-----------------:|
| **DesktopApp** | 121 | **49 475** |
| **MobileApp** | 81 | **5 773** |
| **WebApp** | 18 | **4 290** |
| **ApiServer** | 4 | **2 193** |
| **Database** | 2 | **740** |
| **Total (Desktop + Web + Mobile)** | **220** | **59 538** |
| **Total Geral (incl. ApiServer e Database)** | **226** | **62 471** |

Ver o detalhamento por extensão e o histórico completo de actualizações (incluindo os 11 novos ecrãs de módulos, fila offline e idempotência no PostgreSQL) em [DOCUMENTACAO.md](DOCUMENTACAO.md).

## Contactos e Suporte

**SERNIC** - Sistema Nacional de Identificação Criminal  
Moçambique  

Para suporte técnico, contacte a equipa de desenvolvimento.
