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
│                    │ • SQLite DB  │                             │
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
- **Latente** (MLE): Captura de boletins biométricos e dados demográficos
- **Perícia** (Reviewer): Fila de trabalho, análise e comparação biométrica
- **Ao Vivo**: Menu de aquisição em tempo real e Face Expert
- **Main e Dashboard**: Navegação, autenticação e páginas principais

**Funcionalidades**:
- Digitalização de boletins com scanner TWAIN
- Segmentação de zonas de interesse (delimitadores azuis/amarelos)
- Extração e edição de minúcias de impressões digitais
- Comparação biométrica 1:1 e 1:N
- Painel Face Expert para consulta e criação de casos de demonstração
- Autenticação web e desktop com navegação organizada por nível de acesso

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
**Tecnologia**: .NET 8, ASP.NET Core Minimal API, SQLite  
**Localização**: `ApiServer/`  
**Propósito**: API REST central que serve todos os clientes.

**Funcionalidades**:
- Autenticação e gestão de sessões
- API REST para todos os módulos
- Base de dados SQLite partilhada
- Sistema de auditoria
- Níveis de acesso (1-5)
- Upload de imagens e ficheiros
- Sincronização de dados

## Arquitectura de Dados

### Base de Dados SQLite
A base de dados é partilhada entre todos os componentes e armazenada em:
- **DesktopApp**: `Database/sibinac.db`
- **ApiServer**: Configurável via `Database:Path` no `appsettings.json`
- **MobileApp**: SQLite local para cache offline

### Tabelas Principais
- `usuarios` - Utilizadores do sistema
- `sessoes` - Sessões activas
- `pessoas` - Dados demográficos de registos
- `boletins` - Boletins de captura
- `zonas_segmentacao` - Delimitadores de zonas de interesse
- `impressoes_digitais` - Impressões digitais processadas
- `imagens_boletim` - Metadados de imagens
- `ocorrencias_mobile` - Ocorrências da app móvel
- `auditoria` - Registo de auditoria
- `parametros_pesquisa` - Parâmetros de pesquisa AFIS/ABIS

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
- Node.js 18+ (para WebApp)
- Android Studio (para MobileApp)
- SQLite3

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

## Contactos e Suporte

**SERNIC** - Sistema Nacional de Identificação Criminal  
Moçambique  

Para suporte técnico, contacte a equipa de desenvolvimento.
