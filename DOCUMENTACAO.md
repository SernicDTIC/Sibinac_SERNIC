# Documentação SIBINAC

Bem-vindo à documentação do Sistema Biométrico Nacional Criminal (SIBINAC). Esta pasta contém toda a documentação técnica e funcional do sistema.

## Índice de Documentação

### Documentação Principal

| Documento | Descrição |
|-----------|-----------|
| [README.md](README.md) | Visão geral do sistema e arquitectura |
| [GUIA_INSTALACAO.md](GUIA_INSTALACAO.md) | Guia completo de instalação e configuração |
| [GUIA_DESENVOLVEDOR.md](GUIA_DESENVOLVEDOR.md) | Referência rápida para desenvolvimento |

### Componentes do Sistema

| Componente | Documentação | Descrição |
|------------|--------------|-----------|
| **ApiServer** | [ApiServer/README.md](ApiServer/README.md) | Backend .NET 8 API REST |
| **DesktopApp** | [DesktopApp/README.md](DesktopApp/README.md) | Aplicação WinForms (Latente, Perícia, Aquisição ao Vivo e Face Expert) |
| **WebApp** | [WebApp/README.md](WebApp/README.md) | Portal web React PWA |
| **MobileApp** | [MobileApp/README.md](MobileApp/README.md) | Aplicação Android Kotlin |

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
│                    │ • PostgreSQL │                             │
│                    │ • Auth       │                             │
│                    └──────────────┘                             │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

## Fluxo de Trabalho

### 1. Captura de Boletim (Latente)
```
DesktopApp (MLE) → FormSelecaoWorkflow → FormCapturaBoletim / FormImportarBoletimEstudio → FormSubmissaoBoletim
```

### 1b. Aquisição ao Vivo (Ao Vivo)
```
DesktopApp → FormDashboardAquisicao → FormNovaAquisicao → FormEditorImagemBiometrica → FormBoletimRegistoPolicial → FormVerificacaoSubmissao → FormSucessoAquisicao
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
- **Base de Dados**: PostgreSQL (`Npgsql` 8.0.5, schema `sibinac`, `Database/sibinac_db.sql`)
- **Autenticação**: Token Bearer de sessão (tabela `tbl_sessao`)

### Desktop
- **Framework**: .NET Framework 4.8
- **UI**: Windows Forms
- **Scanner**: TWAIN (`NTwain`)
- **Base de Dados**: PostgreSQL (`Npgsql`, schema `sibinac`)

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

## Métricas de Código

Contagem exacta efectuada em **18/12/2026**, excluindo pastas geradas e dependências (`node_modules`, `dist`, `bin`, `obj`, `build`, `.gradle`, `.vs`, `.git`, `.idea` e `package-lock.json`).

| Sistema | Ficheiros | Linhas de Código | Detalhe por Extensão |
|---------|----------:|-----------------:|----------------------|
| **DesktopApp** | 95 | **44 843** | `.cs`: 44 406 (92) · `.csproj`: 398 (1) · `.config`: 39 (2) |
| **MobileApp** | 81 | **5 773** | `.kt`: 3 350 (18) · `.xml`: 2 335 (57) · `.kts`: 70 (3) · `.properties`: 18 (3) |
| **WebApp** | 18 | **4 290** | `.jsx`: 2 147 (11) · `.css`: 1 762 (1) · `.js`: 347 (4) · `.json`: 18 (1) · `.html`: 16 (1) |
| **ApiServer** | 4 | **2 193** | `.cs`: 2 159 (2) · `.json`: 19 (1) · `.csproj`: 15 (1) |
| **Total (Clientes: Desktop + Web + Mobile)** | **194** | **54 906** | 3 aplicações clientes |
| **Total Geral (incl. ApiServer)** | **198** | **57 099** | Ecossistema completo SIBINAC |

## Actualizações Recentes (Dezembro 2026)

### DesktopApp (`SibinacDesktop`)
- **Persistência e Análise Pericial:** preenchimento de `ImagensBitmap` em `FormCapturaBoletim.cs` e fallback de descodificação Base64 (`*_BOLETIM_INTEGRAL_BASE64`) em `DatabaseService.RegistarBoletim`, garantindo a gravação em disco, em `tbl_imagem` e em `tbl_zona` para exibição correta das impressões recortadas na Análise Pericial.
- **Compilação (`DatabaseService.cs`):** adição de `using System.Linq;` e correção dos campos de tupla (`z.w`, `z.h`) na chamada a `RecortarZonaParaPng`.
- **Splashscreen de Inicialização (`SplashScreenForm`):** padronizado para abrir centralizado com o mesmo tamanho do `SplashScreenModulo` (`620 × 340`), com layout responsivo ajustado.
- **Reutilização de Aba Web (`BrowserTabManager.cs`):** verificação rápida da aba activa antes de percorrer as restantes, cache da barra de endereço por janela (PT/EN), normalização de URLs sem `http://`, espera de sincronização após trocar de aba e encerramento automático da sessão anterior via `?forceLogout=1` (evitando abas duplicadas).
- **Desfazer / Refazer (`FormCapturaBoletim`):** botões **`↶ Desfazer`** e **`↷ Refazer`** integrados no `grpZoom` (abaixo do `trkZoom`) e visíveis diretamente no `.Designer`, com atalhos **`Ctrl+Z`**, **`Ctrl+Y`** e **`Ctrl+Shift+Z`**, histórico de até 50 snapshots cobrindo delimitadores, preenchimento de campos (com debounce de `550 ms`), aquisição/reaquisição e transições de etapa.
- **Atalho de Aquisição:** tecla **`F5`** associada ao botão **Iniciar Aquisição** (`▶ Iniciar Aquisição (F5)`).
- **Erros de Scanner:** mensagens claras e acionáveis em `ExibirErroScanner` (nenhum scanner encontrado, ocupado, sem imagem recebida e erro de comunicação) com restauração automática do estado do cartão do slot.
- **Recorte no Estúdio de Imagem (`FormImportarBoletimEstudio` e `FormEditorImagemBiometrica`):** desenho livre da área de recorte em qualquer direcção, protecção contra cliques acidentais, alças maiores com prioridade para os cantos, duplo clique para aplicar, preservação de pixels/DPI (`GraphicsUnit.Pixel` e `SetResolution`), desactivação segura ao trocar de imagem, atalhos `Enter`/`Esc` via `ProcessCmdKey` e correcção do mapeamento de coordenadas em modo `Zoom`.
- **Submissão:** popup da barra de progresso centralizado no ecrã (`StartPosition.Manual` com cálculo sobre `Screen.FromControl(this).WorkingArea`).

## Contactos

**SERNIC** - Sistema Nacional de Identificação Criminal  
Moçambique  

Para suporte técnico ou dúvidas sobre a documentação, contacte a equipa de desenvolvimento.

## Versão

**Versão do Sistema**: 1.2  
**Última Actualização**: 18 de Dezembro de 2026  
**Estado**: Em desenvolvimento activo

## Licença

Propriedade de SERNIC - Uso Restrito
