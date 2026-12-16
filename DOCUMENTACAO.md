# Documentação SIBINAC

Bem-vindo à documentação do Sistema Biométrico Nacional Criminal (SIBINAC). Esta pasta contém toda a documentação técnica e funcional do sistema.

## Índice de Documentação

### Documentação Principal

| Documento | Descrição |
|-----------|-----------|
| [README.md](../README.md) | Visão geral do sistema e arquitectura |
| [GUIA_INSTALACAO.md](../GUIA_INSTALACAO.md) | Guia completo de instalação e configuração |

### Componentes do Sistema

| Componente | Documentação | Descrição |
|------------|--------------|-----------|
| **ApiServer** | [ApiServer/README.md](../ApiServer/README.md) | Backend .NET 8 API REST |
| **DesktopApp** | [DesktopApp/README.md](../DesktopApp/README.md) | Aplicação WinForms para captura, perícia biométrica e Face Expert |
| **WebApp** | [WebApp/README.md](../WebApp/README.md) | Portal web React PWA |
| **MobileApp** | [MobileApp/README.md](../MobileApp/README.md) | Aplicação Android Kotlin |

## Arquitectura do Sistema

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

## Fluxo de Trabalho

### 1. Captura de Boletim
```
DesktopApp (MLE) → FormCapturaBoletim → SubmeterBoletim()
```

### 2. Análise Pericial
```
DesktopApp (Reviewer) → PeritoDashboardForm → AnalisePericialForm
```

### 3. Consulta Web
```
WebApp → Pesquisa → Ficha → Relatórios
```

### 4. Ocorrências Mobile
```
MobileApp → Ocorrência → SyncManager → ApiServer
```

## Níveis de Acesso

| Nível | Nome | Permissões | Componentes |
|-------|------|------------|-------------|
| 1 | Consulta | Apenas leitura | WebApp (consulta) |
| 2 | Operador | Captura e ocorrências | DesktopApp (MLE), MobileApp |
| 3 | Expert | Análise pericial | DesktopApp (Reviewer) |
| 4 | Administrador | Gestão completa | Todos os componentes |
| 5 | SuperAdmin | Acesso total | Todos + administração |

## Stack Tecnológico

### Backend
- **Framework**: .NET 8
- **API**: ASP.NET Core Minimal API
- **Base de Dados**: SQLite
- **Autenticação**: JWT Bearer Token

### Desktop
- **Framework**: .NET Framework 4.8
- **UI**: Windows Forms
- **Scanner**: TWAIN
- **Base de Dados**: SQLite

### Web
- **Framework**: React 18
- **Build**: Vite 5
- **PWA**: Service Worker + IndexedDB
- **Estilo**: CSS3

### Mobile
- **Linguagem**: Kotlin
- **UI**: Jetpack Compose + XML
- **Base de Dados**: SQLite
- **Networking**: OkHttp

## Contactos

**SERNIC** - Sistema Nacional de Identificação Criminal  
Moçambique  

Para suporte técnico ou dúvidas sobre a documentação, contacte a equipa de desenvolvimento.

## Versão

**Versão do Sistema**: 1.0  
**Última Actualização**: Dezembro 2024  
**Estado**: Em desenvolvimento activo

## Licença

Propriedade de SERNIC - Uso Restrito
