# ApiServer — SIBINAC API Backend

## Visão Geral

O ApiServer é o backend central do sistema SIBINAC, fornecendo uma API REST para todos os clientes (DesktopApp, WebApp, MobileApp). É construído com .NET 8 e ASP.NET Core Minimal API, utilizando SQLite como base de dados.

## Tecnologias

- **Framework**: .NET 8.0
- **API**: ASP.NET Core Minimal API
- **Base de Dados**: SQLite (Microsoft.Data.Sqlite)
- **Autenticação**: Token JWT (Bearer)
- **Serialização**: System.Text.Json

## Estrutura do Projeto

```
ApiServer/
├── Program.cs              # Ponto de entrada e endpoints da API
├── Sibinac.Api.csproj      # Configuração do projeto
├── Data/
│   └── Database.cs         # Camada de acesso à base de dados
├── appsettings.json        # Configurações da aplicação
└── appsettings.Development.json
```

## Configuração

### appsettings.json

```json
{
  "Database": {
    "Path": "Database/sibinac.db"
  },
  "Mobile": {
    "UploadsPath": "Data/ocorrencias"
  },
  "Desktop": {
    "AuthUrl": "http://127.0.0.1:47832/api/auth/login"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### Variáveis de Ambiente

- `Database__Path`: Caminho para a base de dados SQLite
- `Mobile__UploadsPath`: Caminho para uploads de ocorrências mobile
- `Desktop__AuthUrl`: URL do serviço de autenticação desktop
- `ASPNETCORE_URLS`: URL de escuta (ex: `http://0.0.0.0:5080`)

O `Database__Path` deve apontar para o mesmo ficheiro usado pelo DesktopApp quando os clientes precisam de partilhar os registos. O DesktopApp passa o seu caminho ao iniciar a API local; para executar a API separadamente, configure `Database__Path` ou `Database:Path` explicitamente. Sem configuração, a API procura a base Debug do DesktopApp no repositório e, fora dele, usa `Data/sibinac.db` junto da aplicação.

O endpoint local `POST /api/internal/database-check` compara o identificador estável da base de dados com o DesktopApp. Só aceita pedidos loopback e devolve se ambos estão ligados ao mesmo ficheiro, sem expor o caminho. A app móvel mantém uma base local offline; as ocorrências sincronizadas são inseridas de forma idempotente na base central.

## Endpoints da API

### Autenticação

#### POST `/api/auth/login`
Autentica utilizador e devolve token de sessão.

**Request Body:**
```json
{
  "username": "admin",
  "password": "password"
}
```

**Response:**
```json
{
  "success": true,
  "token": "abc123...",
  "usuario": {
    "id": 1,
    "username": "admin",
    "nome": "Administrador",
    "nomeExibicao": "Administrador",
    "perfil": "SuperAdmin",
    "email": "admin@sernic.gov.mz",
    "nivel": 5,
    "nivelNome": "SuperAdmin"
  }
}
```

#### GET `/api/auth/me`
Devolve informações do utilizador autenticado.

**Headers:** `Authorization: Bearer <token>`

**Response:**
```json
{
  "success": true,
  "autenticado": true,
  "usuario": { ... }
}
```

#### POST `/api/auth/logout`
Invalida a sessão actual.

#### GET `/api/auth/ping`
Verifica se a API está operacional.

### Registos

#### GET `/api/registos/pesquisa`
Pesquisa registos com filtros.

**Query Parameters:**
- `numeroRegisto`, `numeroBI`, `nome`, `numeroAuto`, `numeroProcesso`
- `tipoRegisto`, `infracao`, `estado`
- `limite` (default: 50, max: 200), `offset`

**Response:**
```json
{
  "success": true,
  "total": 150,
  "limite": 50,
  "offset": 0,
  "itens": [ ... ]
}
```

#### GET `/api/registos/{numeroRegisto}`
Devolve ficha detalhada de um registo.

#### GET `/api/registos/tipos`
Devolve tipos de registo e infrações disponíveis.

#### GET `/api/imagens/{numeroRegisto}/{slot}`
Serve imagem de um slot de boletim.

### Face Expert

Os casos são persistidos na mesma base SQLite usada pelo DesktopApp.

#### GET `/api/face-expert/casos`
Lista casos Face Expert; requer nível de acesso Expert (3) ou superior.

#### POST `/api/face-expert/casos`
Cria caso com `codigo`, `tipo`, `prioridade`, `responsavel` e `origem`. O estado inicial é `Pendente`; códigos repetidos devolvem HTTP 409.

### Mobile (Ocorrências e Alertas)

#### GET `/api/mobile/alertas`
Lista alertas para a app mobile.

#### GET `/api/mobile/ocorrencias`
Lista ocorrências (filtradas por utilizador ou todas para nível ≥ 3).

#### POST `/api/mobile/ocorrencias`
Cria nova ocorrência (multipart/form-data com foto opcional).

**Form Fields:**
- `id`, `tipo`, `titulo`, `numeroRegisto`, `unidade`, `observacoes`
- `latitude`, `longitude`, `precisaoMetros`, `prioridade`
- `foto` ou `imagem` (ficheiro, máx 15MB)
- `criadoEmDispositivo`

#### GET `/api/mobile/ocorrencias/{id}`
Devolve detalhes de uma ocorrência.

#### POST `/api/mobile/ocorrencias/{id}/estado`
Actualiza estado de uma ocorrência.

#### GET `/api/mobile/ocorrencias/{id}/foto`
Serve fotografia da ocorrência.

#### GET `/api/mobile/registos/{numeroRegisto}/estado`
Devolve estado de um registo para tracking mobile.

#### POST `/api/mobile/crash`
Reporta crash da app mobile.

### Dashboard e Relatórios

#### GET `/api/dashboard`
Devolve indicadores do dashboard.

#### GET `/api/fila`
Lista fila operacional (nível ≥ 4).

#### POST `/api/fila/{numeroRegisto}/estado`
Actualiza estado de boletim na fila.

#### GET `/api/relatorios/resumo`
Resumo de relatórios com filtros.

#### GET `/api/relatorios/exportar`
Exporta relatório em CSV.

### Administração

#### GET `/api/admin/usuarios`
Lista utilizadores (nível ≥ 4).

#### POST `/api/admin/usuarios`
Cria novo utilizador.

#### PUT `/api/admin/usuarios/{id}`
Actualiza utilizador.

#### POST `/api/admin/usuarios/{id}/senha`
Repõe palavra-passe.

#### GET `/api/tabelas`
Lista tabelas de apoio disponíveis.

#### GET `/api/tabelas/{tabela}`
Consulta tabela de apoio específica.

### Perfil

#### GET `/api/perfil`
Devolve perfil do utilizador autenticado.

#### PUT `/api/perfil`
Actualiza dados do perfil.

#### POST `/api/perfil/senha`
Altera palavra-passe.

#### GET `/api/perfil/atividade`
Devolve histórico de actividade.

## Níveis de Acesso

| Nível | Nome | Descrição |
|-------|------|-----------|
| 1 | Consulta | Apenas leitura |
| 2 | Operador | Captura e ocorrências |
| 3 | Expert | Análise pericial |
| 4 | Administrador | Gestão completa |
| 5 | SuperAdmin | Acesso total |

## Base de Dados

### Esquema SQLite

A base de dados é inicializada automaticamente no arranque. Principais tabelas:

- `usuarios` - Utilizadores do sistema
- `sessoes` - Sessões activas
- `pessoas` - Dados demográficos
- `boletins` - Boletins de captura
- `zonas_segmentacao` - Delimitadores
- `impressoes_digitais` - Impressões processadas
- `imagens_boletim` - Metadados de imagens
- `ocorrencias_mobile` - Ocorrências mobile
- `auditoria` - Registo de auditoria

### Migrações

O esquema é criado automaticamente via `Database.Inicializar()`. Para migrações futuras, modificar `Database.cs`.

## Segurança

- **Autenticação**: Token JWT com expiração de 480 minutos
- **Autorização**: Níveis de acesso baseados em perfil
- **Auditoria**: Todas as operações são registadas
- **Validação**: Inputs validados em todos os endpoints
- **CORS**: Configurado para permitir origens específicas
- **Rate Limiting**: Implementar se necessário

## Execução

### Desenvolvimento
```bash
cd ApiServer
dotnet run
```

### Produção
```bash
dotnet publish -c Release
cd bin/Release/net8.0
dotnet Sibinac.Api.dll
```

### Docker (opcional)
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY bin/Release/net8.0/publish/ .
ENTRYPOINT ["dotnet", "Sibinac.Api.dll"]
```

## Monitorização

- **Logs**: Serilog ou ILogger padrão
- **Health Check**: `GET /api/auth/ping`
- **Métricas**: Implementar com Prometheus se necessário

## Troubleshooting

### Erro: "Database path not found"
Verifique se o caminho em `appsettings.json` é válido e a pasta existe.

### Erro: "401 Unauthorized"
Verifique se o token é válido e não expirou. Use `/api/auth/me` para testar.

### Erro: "SQLite locked"
Verifique se há múltiplas instâncias da API a aceder à mesma BD. Use WAL mode se necessário.

## Contribuição

Para contribuir com o desenvolvimento:

1. Crie uma branch para a sua feature
2. Siga o padrão de código existente
3. Adicione testes se aplicável
4. Documente novos endpoints
5. Submeta um Pull Request

## Licença

Propriedade de SERNIC - Sistema Nacional de Identificação Criminal
