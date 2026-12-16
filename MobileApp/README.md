# MobileApp — SIBINAC Android Application

## Visão Geral

O MobileApp é a aplicação móvel do SIBINAC para Android, desenvolvida em Kotlin. É focada em ocorrências em campo, alertas e acompanhamento de registos, com suporte offline-first através de SQLite local.

## Tecnologias

- **Linguagem**: Kotlin
- **UI**: Jetpack Compose + XML Layouts
- **Base de Dados**: SQLite (Room-like custom implementation)
- **Networking**: OkHttp + kotlinx.coroutines
- **Biometria**: AndroidX Biometric
- **Localização**: Google Play Services Location
- **Câmera**: CameraX / Intent
- **Min SDK**: API 24 (Android 7.0)
- **Target SDK**: API 34 (Android 14)

## Estrutura do Projeto

```
MobileApp/
├── build.gradle.kts          # Configuração Gradle (root)
├── settings.gradle.kts       # Configuração do projeto
├── gradle.properties         # Propriedades Gradle
├── gradlew / gradlew.bat     # Scripts Gradle
├── app/
│   ├── build.gradle.kts      # Configuração do módulo app
│   └── src/main/
│       ├── AndroidManifest.xml
│       ├── java/com/sernic/sibinac/
│       │   ├── MainActivity.kt          # Actividade principal
│       │   ├── SibinacApp.kt            # Application class
│       │   ├── SplashActivity.kt        # Splash screen
│       │   ├── data/
│       │   │   ├── AppDatabase.kt       # SQLite helper
│       │   │   ├── Models.kt            # Modelos de dados
│       │   │   └── (Prefs class)
│       │   ├── network/
│       │   │   └── ApiClient.kt         # Cliente HTTP
│       │   ├── sync/
│       │   │   └── SyncManager.kt       # Sincronização offline
│       │   ├── location/
│       │   │   └── LocationHelper.kt    # GPS e localização
│       │   ├── ui/
│       │   │   ├── LoginScreen.kt       # Tela de login
│       │   │   ├── HomeScreen.kt        # Dashboard home
│       │   │   ├── SearchScreen.kt      # Pesquisa de registos
│       │   │   ├── AlertsScreen.kt      # Alertas
│       │   │   ├── OccurrencesScreen.kt # Lista de ocorrências
│       │   │   ├── OccurrenceFormScreen.kt # Formulário de ocorrência
│       │   │   ├── TrackingScreen.kt    # Acompanhamento
│       │   │   └── SettingsScreen.kt    # Configurações
│       │   └── util/
│       │       ├── PhotoHelper.kt       # Utilitários de foto
│       │       └── UiStyle.kt           # Estilos de UI
│       └── res/
│           ├── layout/                  # Layouts XML
│           ├── drawable/                # Drawables e ícones
│           ├── values/                  # Strings, cores, dimensões
│           ├── mipmap-*/                 # Ícones do app
│           └── xml/                     # Configurações XML
```

## Funcionalidades

### 1. Autenticação
- Login com username/password
- Biometria (Face/Touch ID) para login rápido
- Token JWT persistido
- Validação automática de sessão
- Logout com limpeza de dados

### 2. Home/Dashboard
- Indicadores principais
- Actividade recente
- Acesso rápido a módulos
- Notificações de alertas

### 3. Pesquisa de Registos
- Pesquisa por critérios
- Resultados com cache offline
- Ficha detalhada de registo
- Imagens de boletim

### 4. Alertas
- Lista de alertas do sistema
- Notificações push locais
- Marcação como lido
- Filtragem por tipo

### 5. Ocorrências
- Lista de ocorrências
- Criação de novas ocorrências
- Formulário com:
  - Tipo de ocorrência
  - Título e observações
  - Número de registo (opcional)
  - Unidade
  - Prioridade
  - Localização GPS
  - Foto (opcional)
- Estados: Pendente, Sincronizado, Erro

### 6. Acompanhamento (Tracking)
- Estado de registos
- Timeline de ocorrências
- Actualizações em tempo real
- Histórico de alterações

### 7. Configurações
- URL do servidor
- Tema (claro/escuro)
- Tamanho do texto
- Modo campo
- Sincronização automática
- Biometria activa/inactiva
- Sobre a aplicação

## Arquitectura

### Camadas

```
┌─────────────────────────────────────┐
│         UI Layer (Compose/XML)      │
├─────────────────────────────────────┤
│      ViewModel / State Management   │
├─────────────────────────────────────┤
│        Business Logic Layer         │
├─────────────────────────────────────┤
│      Data Layer (SQLite + API)      │
└─────────────────────────────────────┘
```

### Componentes Principais

#### MainActivity
- Actividade principal com navegação por tabs
- Gerencia ciclo de vida
- Integração com SyncManager
- Permissões de localização/câmera

#### SibinacApp
- Application class
- Inicialização global
- Configuração de bibliotecas

#### AppDatabase
- SQLite helper customizado
- Tabelas: ocorrencias, cache_consultas, definicoes
- Operações CRUD thread-safe
- Sincronização de estado

#### ApiClient
- Cliente HTTP com OkHttp
- Autenticação Bearer token
- Tratamento de erros
- Upload de ficheiros (multipart)
- Timeout configurável

#### SyncManager
- Sincronização offline-first
- Monitorização de conectividade
- Retry automático
- Notificações de estado
- Fila de sincronização

#### LocationHelper
- Obtenção de localização GPS
- Permissões de localização
- Cache de última localização
- Formatação de coordenadas

## Modelos de Dados

### Usuario
```kotlin
data class Usuario(
    val id: Int,
    val username: String,
    val nome: String?,
    val nomeExibicao: String,
    val perfil: String?,
    val email: String?,
    val nivel: Int,
    val nivelNome: String
)
```

### OcorrenciaEnvio
```kotlin
data class OcorrenciaEnvio(
    val id: String,
    val tipo: String?,
    val titulo: String,
    val numeroRegisto: String?,
    val unidade: String?,
    val observacoes: String,
    val latitude: Double?,
    val longitude: Double?,
    val precisaoMetros: Double?,
    val prioridade: String,
    val criadoEmDispositivo: String,
    val fotoPath: String?,
    val fotoNome: String?
)
```

### LocalizacaoData
```kotlin
data class LocalizacaoData(
    val latitude: Double,
    val longitude: Double,
    val precisaoMetros: Float?
)
```

## API Integration

### Ligação à base de dados central

O MobileApp mantém uma base SQLite local para cache e para guardar ocorrências enquanto está offline. A base local não é a base central do sistema: quando há ligação, os dados sincronizam através do `ApiServer`, que deve usar o mesmo ficheiro SQLite do DesktopApp.

O URL inicial é `http://10.0.2.2:5080`, endereço que permite ao emulador Android aceder ao computador anfitrião. Num dispositivo físico, altere o URL em **Configurações** para o endereço IP da máquina que executa a API (por exemplo, `http://192.168.1.20:5080`) e permita a ligação na firewall. O URL guardado é mantido entre execuções.

### Endpoints Utilizados

#### Autenticação
- `POST /api/auth/login` - Login
- `GET /api/auth/me` - Validar sessão
- `POST /api/auth/logout` - Logout

#### Registos
- `GET /api/registos/pesquisa` - Pesquisa
- `GET /api/registos/{numeroRegisto}` - Detalhe
- `GET /api/imagens/{numeroRegisto}/{slot}` - Imagens
- `GET /api/mobile/registos/{numeroRegisto}/estado` - Estado

#### Mobile
- `GET /api/mobile/alertas` - Alertas
- `GET /api/mobile/ocorrencias` - Lista ocorrências
- `POST /api/mobile/ocorrencias` - Criar ocorrência
- `GET /api/mobile/ocorrencias/{id}` - Detalhe ocorrência
- `POST /api/mobile/ocorrencias/{id}/estado` - Actualizar estado
- `GET /api/mobile/ocorrencias/{id}/foto` - Foto ocorrência
- `POST /api/mobile/crash` - Reportar crash

#### Dashboard
- `GET /api/dashboard` - Dashboard

### Cliente API (`ApiClient.kt`)
```kotlin
// Autenticação
suspend fun login(username: String, password: String): Pair<String, Usuario>
suspend fun me(): Usuario?
suspend fun logout()

// Registos
suspend fun pesquisar(filtros: Map<String, String>): JSONObject
suspend fun detalheRegisto(numeroRegisto: String): JSONObject
suspend fun dashboard(): JSONObject
suspend fun estadoRegisto(numeroRegisto: String): JSONObject

// Mobile
suspend fun alertas(limite: Int = 50): JSONObject
suspend fun ocorrencias(): JSONObject
suspend fun ocorrencia(id: String): JSONObject
suspend fun criarOcorrencia(item: OcorrenciaEnvio): JSONObject
suspend fun alterarEstadoOcorrencia(id: String, status: String, detalhe: String?): JSONObject
suspend fun fotoOcorrencia(id: String): ByteArray?

// Utilitários
fun urlImagem(numeroRegisto: String, slot: String): String?
suspend fun reportarCrash(relatorio: String, dispositivo: String?)
```

## Offline-First Architecture

### Fluxo de Ocorrências

```
1. Utilizador cria ocorrência
   ↓
2. Dados guardados em SQLite local
   ↓
3. Status: "Pendente de Sincronização"
   ↓
4. SyncManager detecta conectividade
   ↓
5. Envia para API via POST /api/mobile/ocorrencias
   ↓
6. API responde com sucesso
   ↓
7. Status actualizado: "Sincronizado"
   ↓
8. Notificação de sucesso
```

### Tratamento de Erros
- **Sem rede**: Dados ficam pendentes, retry automático
- **Erro 401**: Sessão expirada, logout automático
- **Erro 4xx/5xx**: Registo de erro, retry com backoff
- **Timeout**: Retry com timeout aumentado

### Cache
- Resultados de pesquisa em `cache_consultas`
- Última localização conhecida
- Preferências do utilizador
- Configurações da aplicação

## UI/UX

### Design System
- Cores institucionais SIBINAC
- Componentes Material Design
- Ícones vectoriais
- Animações suaves
- Feedback visual

### Navegação
- Bottom navigation com 5 tabs:
  - Pesquisa
  - Alertas
  - Home
  - Ocorrências
  - Nova Ocorrência
- Drawer lateral para menu completo
- Deep linking para registos

### Temas
- **Claro**: Fundo branco, texto escuro
- **Escuro**: Fundo escuro, texto claro
- **Campo**: Alto contraste para exterior

### Acessibilidade
- Content descriptions
- Focus management
- TalkBack support
- Font scaling
- High contrast mode

## Permissões

### Manifest Permissions
```xml
<uses-permission android:name="android.permission.INTERNET" />
<uses-permission android:name="android.permission.ACCESS_FINE_LOCATION" />
<uses-permission android:name="android.permission.ACCESS_COARSE_LOCATION" />
<uses-permission android:name="android.permission.CAMERA" />
<uses-permission android:name="android.permission.READ_EXTERNAL_STORAGE" />
<uses-permission android:name="android.permission.WRITE_EXTERNAL_STORAGE" />
<uses-permission android:name="android.permission.POST_NOTIFICATIONS" />
<uses-permission android:name="android.permission.VIBRATE" />
```

### Runtime Permissions
- Localização (fine/coarse)
- Câmera
- Notificações (Android 13+)
- Armazenamento (Android 10-)

## Build e Deploy

### Desenvolvimento
```bash
# Abrir no Android Studio
# ou via linha de comandos:
./gradlew assembleDebug
./gradlew installDebug
```

### Produção
```bash
./gradlew assembleRelease
./gradlew bundleRelease
```

### Configuração
```kotlin
// build.gradle.kts
dependencies {
    implementation("androidx.core:core-ktx:1.12.0")
    implementation("androidx.appcompat:appcompat:1.6.1")
    implementation("com.google.android.material:material:1.11.0")
    implementation("androidx.biometric:biometric:1.1.0")
    implementation("com.squareup.okhttp3:okhttp:4.12.0")
    implementation("org.jetbrains.kotlinx:kotlinx-coroutines-android:1.7.3")
}
```

### Assinatura
```bash
# Gerar keystore
keytool -genkey -v -keystore sibinac-release.jks -keyalg RSA -keysize 2048 -validity 10000 -alias sibinac

# Configurar em build.gradle.kts
signingConfigs {
    create("release") {
        storeFile = file("sibinac-release.jks")
        storePassword = "password"
        keyAlias = "sibinac"
        keyPassword = "password"
    }
}
```

## Monitorização

### Crash Reporting
- Endpoint: `POST /api/mobile/crash`
- Relatórios automáticos
- Stack traces e device info
- Best-effort (não bloqueia)

### Analytics (futuro)
- Eventos de uso
- Performance metrics
- Erros e crashes
- Funil de conversão

### Logs
- Logcat para debugging
- Níveis: VERBOSE, DEBUG, INFO, WARN, ERROR
- Filtragem por tag
- Persistência local (futuro)

## Segurança

### Dados Sensíveis
- Token armazenado em SharedPreferences (criptografado)
- Dados de ocorrências em SQLite local
- Fotos em armazenamento privado
- Sem dados sensíveis em logs

### Comunicação
- HTTPS obrigatório (produção)
- Certificate pinning (recomendado)
- Token refresh automático
- Validação de servidor

### Biometria
- AndroidX Biometric library
- Suporte para Face/Touch ID
- Fallback para PIN/padrão
- Criptografia de dados biométricos

## Performance

### Optimizações
- Lazy loading de telas
- RecyclerView para listas
- Image caching (Glide/Coil)
- Background sync
- Battery optimisation

### Métricas
- Cold start time
- Memory usage
- Network efficiency
- Battery consumption
- Crash-free rate

## Troubleshooting

### Erro: "Cannot connect to server"
- Verifique URL do servidor em Configurações
- Verifique se o telemóvel está na mesma rede
- Verifique firewall do servidor
- Teste com `ping` ou `curl`

### Erro: "Biometric authentication failed"
- Verifique se biometria está configurada no dispositivo
- Verifique permissões da app
- Tente fallback para PIN/padrão
- Reinicie o dispositivo

### Erro: "Location permission denied"
- Verifique permissões em Configurações do Android
- Verifique se GPS está activo
- Tente novamente após conceder permissão

### Erro: "Sync failed"
- Verifique conectividade
- Verifique token de sessão
- Verifique espaço em disco
- Verifique logs em Logcat

## Contribuição

Para contribuir:

1. Siga o padrão Kotlin e Jetpack Compose
2. Use coroutines para operações assíncronas
3. Mantenha separação de responsabilidades
4. Adicione testes unitários e instrumentados
5. Documente novos componentes
6. Mantenha compatibilidade com versões antigas

## Licença

Propriedade de SERNIC - Sistema Nacional de Identificação Criminal
