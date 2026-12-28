# Guia de Instalação e Configuração — SIBINAC

## Índice

1. [Pré-requisitos](#pré-requisitos)
2. [Instalação do ApiServer](#instalação-do-apiserver)
3. [Instalação do DesktopApp](#instalação-do-desktopapp)
4. [Instalação do WebApp](#instalação-do-webapp)
5. [Instalação do MobileApp](#instalação-do-mobileapp)
6. [Configuração da Base de Dados](#configuração-da-base-de-dados)
7. [Configuração de Rede](#configuração-de-rede)
8. [Primeiro Acesso](#primeiro-acesso)
9. [Troubleshooting](#troubleshooting)

---

## Pré-requisitos

### Software Necessário

| Componente | Versão Mínima | Download |
|------------|---------------|----------|
| .NET SDK | 8.0+ | https://dotnet.microsoft.com/download |
| .NET Framework | 4.8 | Incluído no Windows 10/11 |
| Node.js | 18.0+ | https://nodejs.org |
| Android Studio | Arctic Fox+ | https://developer.android.com/studio |
| Git | 2.0+ | https://git-scm.com |
| PostgreSQL | 14+ | https://www.postgresql.org/download/ |

### Hardware Recomendado

- **CPU**: Intel i5 ou equivalente
- **RAM**: 8GB mínimo, 16GB recomendado
- **Disco**: 50GB livres
- **Rede**: Ethernet ou Wi-Fi estável
- **Scanner**: TWAIN-compatible (para DesktopApp)

### Sistemas Operacionais Suportados

- **Windows**: 10/11 (64-bit)
- **Android**: 7.0+ (API 24+)
- **Navegadores**: Chrome, Edge, Firefox (últimas versões)

---

## Instalação do ApiServer

### Passo 1: Clonar o Repositório

```bash
cd D:\PROJECTOS\PROGRAMACAO\CSHARP\Sibinac_SERNIC
git clone <repository-url>
cd Sibinac_SERNIC
```

### Passo 2: Configurar o ApiServer

```bash
cd ApiServer
```

### Passo 3: Restaurar Dependências

```bash
dotnet restore
```

### Passo 4: Configurar appsettings.json

Edite `ApiServer/appsettings.json`:

```json
{
  "Urls": "http://0.0.0.0:5080",
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "Database": {
    "ConnectionString": "Host=localhost;Port=5432;Database=sibinac;Username=postgres;Password=postgres;Search Path=sibinac",
    "Path": ""
  },
  "Desktop": {
    "AuthUrl": "http://127.0.0.1:47832/api/auth/login"
  },
  "Mobile": {
    "UploadsPath": ""
  }
}
```

### Passo 5: Preparar a Base de Dados PostgreSQL

Use a base PostgreSQL `sibinac`. Para uma base vazia, execute `Database/sibinac_db(actualizado).sql` para criar o schema, tabelas e vistas. Se a base já contém tabelas de domínio mas não tem as tabelas de autenticação, execute `Database/migracao_usuarios_sibinac.sql` em vez do script completo.

```powershell
psql -U postgres -d sibinac -f "Database\sibinac_db(actualizado).sql"
```

Para uma base existente, use:

```powershell
psql -U postgres -d sibinac -f "Database\migracao_usuarios_sibinac.sql"
```

### Passo 6: Executar o ApiServer

```bash
dotnet run
```

A API estará disponível em `http://localhost:5080` (ou porta configurada).

### Passo 7: Verificar Funcionamento

```bash
curl http://localhost:5080/api/auth/ping
```

Resposta esperada:
```json
{"success":true}
```

### Produção

```bash
dotnet publish -c Release
cd bin/Release/net8.0
dotnet Sibinac.Api.dll
```

---

## Instalação do DesktopApp

### Passo 1: Abrir no Visual Studio

1. Abra o Visual Studio 2022
2. File → Open → Project/Solution
3. Seleccione `DesktopApp/SibinacDesktop/SibinacDesktop.csproj`
4. Aguarde o restore de pacotes NuGet

### Passo 2: Restaurar Pacotes NuGet

```bash
# Via Package Manager Console
Update-Package -reinstall

# Ou via linha de comandos
nuget restore DesktopApp\SibinacDesktop\SibinacDesktop.csproj
```

### Passo 3: Configurar App.config

Edite `DesktopApp/SibinacDesktop/App.config`:

```xml
<configuration>
  <appSettings>
    <add key="WebLoginUrl" value="http://127.0.0.1:5080/login?launcher=sibinac" />
    <add key="WebLoginUrlFallback" value="http://localhost:5173/login?launcher=sibinac" />
    <add key="PostgresConnectionString" value="Host=localhost;Port=5432;Database=sibinac;Username=postgres;Password=postgres;Search Path=sibinac" />
    <add key="DatabasePath" value="" />
  </appSettings>
</configuration>
```

### Passo 4: Compilar

```bash
# Debug (a partir da raiz do repositório)
msbuild DesktopApp\SibinacDesktop\SibinacDesktop.csproj /p:Configuration=Debug

# Release
msbuild DesktopApp\SibinacDesktop\SibinacDesktop.csproj /p:Configuration=Release
```

### Passo 5: Executar

```bash
DesktopApp\SibinacDesktop\bin\Debug\SibinacDesktop.exe
```

### Passo 6: Configurar Scanner (Opcional)

1. Instale drivers TWAIN do scanner
2. Teste a detecção no formulário de captura
3. Configure resolução e qualidade

---

## Instalação do WebApp

### Passo 1: Instalar Dependências

```bash
cd WebApp
npm install
```

### Passo 2: Configurar Proxy (Desenvolvimento)

Edite `WebApp/vite.config.js`:

```javascript
export default {
  server: {
    port: 3000,
    proxy: {
      '/api': 'http://localhost:5080',
      '/desktop-api': 'http://localhost:47832'
    }
  }
}
```

### Passo 3: Executar em Desenvolvimento

```bash
npm run dev
```

A aplicação estará disponível em `http://localhost:5173`

### Passo 4: Build de Produção

```bash
npm run build
```

### Passo 5: Deploy

1. Copie o conteúdo de `WebApp/dist/` para o servidor web
2. Configure o servidor para servir os ficheiros estáticos
3. Configure proxy reverso para `/api` → `http://localhost:5080`
4. Configure HTTPS

### Exemplo Nginx

```nginx
server {
    listen 443 ssl;
    server_name sibinac.example.com;

    ssl_certificate /path/to/cert.pem;
    ssl_certificate_key /path/to/key.pem;

    root /var/www/sibinac;
    index index.html;

    location / {
        try_files $uri $uri/ /index.html;
    }

    location /api/ {
        proxy_pass http://localhost:5080;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
    }
}
```

---

## Instalação do MobileApp

### Passo 1: Abrir no Android Studio

1. Abra o Android Studio
2. File → Open → Select `MobileApp/`
3. Aguarde o Gradle sync
4. Verifique se todas as dependências foram descarregadas

### Passo 2: Configurar URL do Servidor

No código ou nas configurações do app, defina a URL do ApiServer:

```kotlin
// Em Prefs.kt ou SettingsScreen.kt
prefs.serverUrl = "http://192.168.1.100:5080" // IP do servidor
```

### Passo 3: Compilar e Instalar

```bash
# Debug
./gradlew assembleDebug
./gradlew installDebug

# Release
./gradlew assembleRelease
./gradlew bundleRelease
```

### Passo 4: Configurar Assinatura (Produção)

1. Gere um keystore:
```bash
keytool -genkey -v -keystore sibinac-release.jks -keyalg RSA -keysize 2048 -validity 10000 -alias sibinac
```

2. Configure em `app/build.gradle.kts`:
```kotlin
signingConfigs {
    create("release") {
        storeFile = file("sibinac-release.jks")
        storePassword = "sua-password"
        keyAlias = "sibinac"
        keyPassword = "sua-password"
    }
}
```

### Passo 5: Publicar na Play Store

1. Gere o App Bundle: `./gradlew bundleRelease`
2. Faça upload em https://play.google.com/console
3. Preencha informações do app
4. Envie para revisão

---

## Configuração da Base de Dados

### Localização da Base de Dados

A base de dados SQLite é partilhada entre ApiServer e DesktopApp:

- **ApiServer**: `ApiServer/Database/sibinac.db`
- **DesktopApp**: `DesktopApp/SibinacDesktop/Database/sibinac.db`

### Inicialização Automática

A base de dados é inicializada automaticamente na primeira execução:

- **ApiServer**: `Database.Inicializar()` no `Program.cs`
- **DesktopApp**: `DatabaseService.Inicializar()` no primeiro acesso

### Esquema da Base de Dados

Tabelas principais:
- `usuarios` - Utilizadores do sistema
- `sessoes` - Sessões activas
- `pessoas` - Dados demográficos
- `boletins` - Boletins de captura
- `zonas_segmentacao` - Delimitadores de zonas
- `impressoes_digitais` - Impressões processadas
- `imagens_boletim` - Metadados de imagens
- `ocorrencias_mobile` - Ocorrências mobile
- `auditoria` - Registo de auditoria

### Backup e Restore

```bash
# Backup
sqlite3 sibinac.db ".backup sibinac_backup.db"

# Restore
sqlite3 sibinac.db ".restore sibinac_backup.db"
```

### Migrações

Para alterações no esquema:

1. Modifique `Database.cs` (ApiServer) ou `InicializadorDeBaseDeDados.cs` (DesktopApp)
2. Adicione código de migração
3. Teste em ambiente de desenvolvimento
4. Execute em produção durante manutenção

---

## Configuração de Rede

### Rede Local

Para ambientes locais, configure IPs fixos:

- **ApiServer**: `http://192.168.1.100:5080`
- **DesktopApp**: `WebLoginUrl` e `WebLoginUrlFallback` no `App.config`
- **WebApp**: Proxy no `vite.config.js`
- **MobileApp**: `serverUrl` nas configurações

### Firewall

Libere portas necessárias:

- **5080**: ApiServer (HTTP)
- **443**: HTTPS (WebApp)
- **47832**: DesktopApp Auth API (local)

### DNS (Produção)

Configure DNS para:
- `sibinac.example.com` → WebApp
- `api.sibinac.example.com` → ApiServer

---

## Primeiro Acesso

### 1. Utilizador Administrador Padrão

Na primeira execução, é criado um utilizador administrador:

- **Username**: `admin`
- **Password**: `Sibinac@2026`
- **Perfil**: `SuperAdmin`

**IMPORTANTE**: Altere a palavra-passe imediatamente após o primeiro login.

### 2. Login no WebApp

1. Aceda a `http://localhost:5173`
2. Introduza credenciais de administrador
3. Explore o portal
4. Crie outros utilizadores em Administração

### 3. Login no MobileApp

1. Abra a app
2. Configure a URL do servidor
3. Introduza credenciais
4. Opcionalmente active biometria

### 4. Login no DesktopApp

1. Execute `SibinacDesktop.exe`
2. Autentique-se na splash screen
3. Selecione o módulo desejado
4. Confirme segunda autenticação

---

## Troubleshooting

### ApiServer

**Erro: "Port already in use"**
```bash
# Verificar porta
netstat -ano | findstr :5080

# Matar processo
taskkill /PID <pid> /F

# Ou usar outra porta
export ASPNETCORE_URLS=http://localhost:5081
dotnet run
```

**Erro: "Database is locked"**
- Verifique se há múltiplas instâncias da API
- Use WAL mode: `PRAGMA journal_mode=WAL;`
- Reinicie o serviço

**Erro: "401 Unauthorized"**
- Verifique se o token é válido
- Verifique expiração da sessão
- Faça login novamente

### DesktopApp

**Erro: "TWAIN driver not found"**
- Instale drivers TWAIN do scanner
- Verifique se o scanner está ligado
- Teste com outro software de digitalização

**Erro: "Cannot connect to database"**
- Verifique caminho em `App.config`
- Verifique permissões da pasta `Database/`
- Crie a pasta manualmente se necessário

**Erro: "Module not found"**
- Recompile a solução completa
- Verifique os namespaces e formulários em `DesktopApp/SibinacDesktop/Forms/`
- Actualize `using` statements

### WebApp

**Erro: "API not reachable"**
- Verifique se ApiServer está em execução
- Verifique proxy no `vite.config.js`
- Verifique CORS no ApiServer
- Tente `curl http://localhost:5080/api/auth/ping`

**Erro: "IndexedDB not supported"**
- Verifique se o navegador suporta IndexedDB
- Tente outro navegador
- Desactive modo privado

### MobileApp

**Erro: "Cannot connect to server"**
- Verifique URL do servidor
- Verifique se o telemóvel está na mesma rede
- Verifique firewall do servidor
- Teste com `ping` ou `curl` do telemóvel

**Erro: "Biometric authentication failed"**
- Verifique se biometria está configurada
- Verifique permissões da app
- Tente fallback para PIN/padrão
- Reinicie o dispositivo

**Erro: "Sync failed"**
- Verifique conectividade
- Verifique token de sessão
- Verifique espaço em disco
- Verifique logs em Logcat

---

## Monitorização e Logs

### ApiServer

**Logs de Consola:**
```bash
dotnet run --verbosity detailed
```

**Logs em Ficheiro:**
Configure Serilog ou NLog para persistência.

### DesktopApp

**Logs de Debug:**
- Visual Studio Debug → Output Window
- Event Viewer do Windows

### WebApp

**Logs do Navegador:**
- F12 → Console
- F12 → Network
- Service Worker → Application

### MobileApp

**Logs do Android:**
```bash
adb logcat | grep "SIBINAC"
```

---

## Actualizações

### Actualizar ApiServer

```bash
cd ApiServer
git pull
dotnet restore
dotnet build --no-incremental
dotnet run
```

### Actualizar DesktopApp

```bash
cd DesktopApp/SibinacDesktop
# No Visual Studio:
# 1. Git → Pull
# 2. Build → Rebuild Solution
# 3. Run
```

### Actualizar WebApp

```bash
cd WebApp
git pull
npm install
npm run build
# Deploy do dist/
```

### Actualizar MobileApp

```bash
cd MobileApp
# No Android Studio:
# 1. Git → Pull
# 2. Build → Rebuild Project
# 3. Run ou Generate APK
```

---

## Suporte

Para suporte técnico:

- **Email**: suporte@sernic.gov.mz
- **Documentação**: Ver READMEs de cada componente
- **Issues**: GitHub Issues do repositório
- **Equipa**: Contactar administrador do sistema

---

## Checklist de Instalação

- [ ] .NET 8 SDK instalado
- [ ] .NET Framework 4.8 instalado
- [ ] Node.js 18+ instalado
- [ ] Android Studio instalado
- [ ] Git instalado
- [ ] ApiServer executando
- [ ] Base de dados inicializada
- [ ] DesktopApp compilado
- [ ] WebApp build de produção
- [ ] MobileApp compilado
- [ ] Rede configurada
- [ ] Firewall configurado
- [ ] Primeiro login realizado
- [ ] Palavra-passe alterada
- [ ] Utilizadores criados
- [ ] Backup configurado
- [ ] Monitorização activa

---

**Versão do Documento**: 1.0  
**Última Actualização**: Dezembro 2024  
**SIBINAC** - Sistema Nacional de Identificação Criminal
