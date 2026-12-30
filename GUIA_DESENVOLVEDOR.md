# SIBINAC — Referência Rápida para Desenvolvedores

## Começar Aqui

1. **Leia**: [README.md](README.md) - Visão geral do sistema
2. **Instale**: [GUIA_INSTALACAO.md](GUIA_INSTALACAO.md) - Guia de instalação
3. **Explore**: Documentação de cada componente

## Estrutura do Repositório

```
Sibinac_SERNIC/
├── ApiServer/          # Backend .NET 8 API (PostgreSQL)
├── Database/           # Script SQL PostgreSQL (sibinac_db(actualizado).sql)
├── DesktopApp/         # WinForms Desktop (.NET Framework 4.8)
├── WebApp/             # React PWA Web
├── MobileApp/          # Android Kotlin
├── README.md           # Documentação principal
├── GUIA_INSTALACAO.md  # Guia de instalação
├── GUIA_DESENVOLVEDOR.md # Referência rápida
└── DOCUMENTACAO.md     # Índice de documentação
```

## Desenvolvimento Rápido

### 1. ApiServer
```bash
cd ApiServer
dotnet restore
dotnet run
```
API disponível em `http://localhost:5080`

### 2. DesktopApp
```bash
# Abrir no Visual Studio
# DesktopApp/SibinacDesktop/SibinacDesktop.slnx ou SibinacDesktop.csproj
# Build → Run
```

### 3. WebApp
```bash
cd WebApp
npm install
npm run dev
```
Web disponível em `http://localhost:5173`

### 4. MobileApp
```bash
# Abrir no Android Studio
# Build → Run
```

## Comandos Úteis

### ApiServer
```bash
# Build
dotnet build

# Run
dotnet run

# Publish
dotnet publish -c Release

# Test
dotnet test
```

### DesktopApp
```bash
# Build (a partir da raiz do repositório)
msbuild DesktopApp\SibinacDesktop\SibinacDesktop.csproj /p:Configuration=Debug

# Run
DesktopApp\SibinacDesktop\bin\Debug\SibinacDesktop.exe
```

### WebApp
```bash
# Install
npm install

# Dev
npm run dev

# Build
npm run build

# Preview
npm run preview
```

### MobileApp
```bash
# Build Debug
./gradlew assembleDebug

# Install
./gradlew installDebug

# Build Release
./gradlew assembleRelease

# Bundle
./gradlew bundleRelease
```

## Convenções de Código

### C# (ApiServer, DesktopApp)
- **Naming**: PascalCase para classes/métodos, camelCase para variáveis
- **Namespaces**: `SibinacDesktop.Forms.*`, `SIBINAC.Pericia`, `Sibinac.Api.*`
- **Comments**: XML documentation para APIs públicas
- **Style**: Seguir .editorconfig

### JavaScript/React (WebApp)
- **Naming**: camelCase para variáveis/funções, PascalCase para componentes
- **Components**: Functional components com hooks
- **Style**: ESLint + Prettier
- **Comments**: JSDoc para funções complexas

### Kotlin (MobileApp)
- **Naming**: camelCase para variáveis/funções, PascalCase para classes
- **Coroutines**: Usar suspend functions
- **Compose**: Preferir Compose sobre XML
- **Style**: Kotlin official style guide

## APIs Principais

### Autenticação
```http
POST /api/auth/login
GET  /api/auth/me
POST /api/auth/logout
```

### Registos
```http
GET  /api/registos/pesquisa?...
GET  /api/registos/{numeroRegisto}
GET  /api/imagens/{numeroRegisto}/{slot}
```

### Mobile
```http
GET  /api/mobile/alertas
GET  /api/mobile/ocorrencias
POST /api/mobile/ocorrencias
GET  /api/mobile/ocorrencias/{id}
POST /api/mobile/ocorrencias/{id}/estado
```

### Admin
```http
GET  /api/admin/usuarios
POST /api/admin/usuarios
PUT  /api/admin/usuarios/{id}
```

## Base de Dados

### Configuração (PostgreSQL central)
- **Script da base**: `Database/sibinac_db(actualizado).sql` (base/schema `sibinac`)
- **ApiServer**: `Database:ConnectionString` em `ApiServer/appsettings.json` (ou env `SIBINAC_PG_CONNECTION`)
- **DesktopApp**: `PostgresConnectionString` em `DesktopApp/SibinacDesktop/App.config` (ou env `SIBINAC_PG_CONNECTION`)
- **MobileApp**: SQLite local offline (`MobileApp/app/src/main/java/com/sernic/sibinac/data/AppDatabase.kt`) sincronizado via API

### Tabelas Principais (`schema sibinac`)
- `tbl_usuario` - Utilizadores
- `tbl_sessao` - Sessões activas
- `tbl_database_info` - Identificador estável para validação DesktopApp ↔ ApiServer
- `tbl_pessoa` / `tbl_ficha` - Dados demográficos e ficha
- `tbl_boletim` / `tbl_imagem` / `tbl_zona` - Boletins de captura e segmentação
- `tbl_aquisicao_aovivo` / `tbl_aquisicao_imagem` - Aquisição ao vivo
- `tbl_face_expert_caso` - Casos Face Expert
- `tbl_ocorrencia` / `tbl_ocorrencia_evento` - Ocorrências mobile
- `tbl_auditoria` - Registo de auditoria

## Níveis de Acesso

| Nível | Nome | Acesso |
|-------|------|--------|
| 1 | Consulta | WebApp (leitura) |
| 2 | Operador | DesktopApp MLE, MobileApp |
| 3 | Expert | DesktopApp Reviewer |
| 4 | Administrador | Todos os módulos |
| 5 | SuperAdmin | Acesso total |

## Cores Institucionais

```css
--cor-primaria: #EC3D0D;    /* Vermelho */
--cor-secundaria: #E9AC00;  /* Dourado */
--cor-fundo: #F5E6D3;       /* Bege */
--cor-cartao: #FFFFFF;      /* Branco */
--cor-texto: #2A1B14;       /* Castanho escuro */
--cor-sucesso: #05966A;     /* Verde */
--cor-aviso: #E67E22;       /* Laranja */
--cor-perigo: #C83C3C;      /* Vermelho escuro */
```

## Troubleshooting Rápido

### ApiServer não inicia ou erro de bases diferentes
```powershell
# Encerrar processo antigo na porta 5080
Get-NetTCPConnection -LocalPort 5080 -State Listen -ErrorAction SilentlyContinue |
  ForEach-Object { Stop-Process -Id $_.OwningProcess -Force }

# Executar com PostgreSQL configurado
cd ApiServer
dotnet run --urls http://127.0.0.1:5080
```

### DesktopApp não compila
```bash
# Restaurar pacotes
nuget restore SibinacDesktop.csproj

# Limpar e rebuild
msbuild /t:Clean
msbuild /t:Rebuild
```

### WebApp não carrega
```bash
# Limpar cache
rm -rf node_modules
npm install
npm run dev
```

### MobileApp não sincroniza
```bash
# Verificar URL do servidor
# Verificar conectividade
# Verificar logs
adb logcat | grep SIBINAC
```

## Recursos Úteis

### Documentação
- [README.md](README.md) - Visão geral
- [GUIA_INSTALACAO.md](GUIA_INSTALACAO.md) - Instalação
- [DOCUMENTACAO.md](DOCUMENTACAO.md) - Índice completo

### Screenshots
- `#screenshots/MLE/` - Referências MLE
- `#screenshots/Boletim/` - Referências Boletim
- `#screenshots/MLE_small/` - Versões reduzidas

### Código Fonte
- `ApiServer/Program.cs` - Endpoints da API
- `DesktopApp/SibinacDesktop/Forms/` - Formulários organizados por módulo
- `WebApp/src/` - Componentes React
- `MobileApp/app/src/main/java/` - Código Kotlin

## Próximos Passos

1. **Configure o ambiente** seguindo o guia de instalação
2. **Explore o código** de cada componente
3. **Execute testes** em ambiente local
4. **Contribua** com melhorias e bug fixes
5. **Documente** novas funcionalidades

## Suporte

Para dúvidas ou problemas:
1. Verifique a documentação relevante
2. Consulte o troubleshooting
3. Contacte a equipa de desenvolvimento
4. Abra uma issue no repositório

---

**Versão**: 1.1  
**Última Actualização**: Dezembro 2026  
**SIBINAC** - Sistema Nacional de Identificação Criminal
