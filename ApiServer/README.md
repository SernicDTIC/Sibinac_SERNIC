# ApiServer — SIBINAC API Backend

## Visão Geral

O ApiServer é o backend central do sistema SIBINAC, fornecendo uma API REST para todos os clientes (DesktopApp, WebApp, MobileApp). É construído com .NET 8 e ASP.NET Core Minimal API, utilizando PostgreSQL (schema `sibinac`) como base de dados.

## Tecnologias

- **Framework**: .NET 8.0
- **API**: ASP.NET Core Minimal API
- **Base de Dados**: PostgreSQL (`Npgsql` 8.0.5, schema `sibinac`)
- **Autenticação**: Token Bearer de sessão (`tbl_sessao`)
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

### Variáveis de Ambiente

- `SIBINAC_PG_CONNECTION`: String de ligação PostgreSQL (tem precedência sobre `Database:ConnectionString`)
- `Database__ConnectionString`: Override via configuração ASP.NET Core para a ligação PostgreSQL
- `Mobile__UploadsPath`: Caminho para uploads de ocorrências mobile
- `Desktop__AuthUrl`: URL do serviço de autenticação desktop
- `ASPNETCORE_URLS`: URL de escuta (ex: `http://0.0.0.0:5080`)

O `Database:ConnectionString` (ou `SIBINAC_PG_CONNECTION`) deve apontar para a mesma base PostgreSQL (`sibinac`, schema `sibinac`) utilizada pelo DesktopApp. O endpoint local `POST /api/internal/database-check` compara o identificador estável (`database_id` em `tbl_database_info WHERE id = 1`) com o DesktopApp. Só aceita pedidos loopback e devolve `{ "sameDatabase": true|false }`. A app móvel mantém uma base SQLite local offline e sincroniza ocorrências com a API central.

## Endpoints da API

### Cadastro administrativo

#### POST `/api/admin/usuarios`
Cria uma conta com o perfil escolhido pelo administrador. Requer sessão autenticada com nível de acesso 4 (Administrador) ou superior. A palavra-passe é armazenada com hash PBKDF2.

**Headers:** `Authorization: Bearer <token>`

**Request Body:**
```json
{
  "username": "usuario.exemplo",
  "password": "SenhaTemporaria123",
  "nome": "Usuário de Exemplo",
  "perfil": "Operador",
  "email": "usuario.exemplo@example.org"
}
```

Perfis aceitos: `Consulta`, `Operador`, `Expert`, `Administrador` e `SuperAdmin`. Cada conta recebe inicialmente o grupo padrão correspondente ao perfil. O campo `email` é opcional.

Se a instalação já tiver a tabela `tbl_usuario` com a restrição antiga de perfis, execute `Database/migracao_perfis_usuario.sql` antes de usar o formulário. A migração converte `Visitante` para `Consulta` e `Perito` para `Expert`, e associa as contas aos grupos padrão.

#### POST `/api/cadastro/usuarios` (compatibilidade)
Cria uma conta com perfil `Consulta` para clientes antigos. Também requer nível de administrador. Novas telas devem usar `/api/admin/usuarios` e enviar o perfil explicitamente.

### Grupos e permissões

#### GET `/api/admin/grupos`
Lista grupos e a quantidade de utilizadores associados. Requer nível de Administrador (4) ou superior.

#### GET `/api/admin/permissoes`
Lista as permissões disponíveis. Requer nível de Administrador (4) ou superior.

#### POST `/api/admin/grupos`
Cria um grupo e associa todas as permissões indicadas. Exclusivo para SuperAdmin (nível 5); a autorização é validada pela API.

**Request Body:**
```json
{
  "nome": "Peritos de Campo",
  "permissaoIds": [1, 2]
}
```

### Autenticação

#### POST `/api/auth/login`
Autentica utilizador e devolve token de sessão.

As palavras-passe expiram 30 dias após a criação ou última redefinição/alteração. Uma senha expirada não inicia sessão; a API devolve HTTP 403 e orienta o utilizador a contactar um administrador.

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

Os casos são persistidos na tabela `sibinac.tbl_face_expert_caso` no PostgreSQL partilhado com o DesktopApp.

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

#### GET `/api/cadastro/perfis`
Devolve os perfis permitidos pela restrição `CHECK` de `tbl_usuario`. É público e não retorna dados de utilizadores.

#### GET `/api/admin/usuarios`
Lista utilizadores (nível ≥ 4), incluindo a quantidade de grupos associados, a data de alteração da senha, a data de expiração e os dias restantes.

#### POST `/api/admin/usuarios`
Cria novo utilizador com um dos perfis suportados.

#### GET `/api/admin/atividade`
Devolve as oito entradas mais recentes da auditoria administrativa. Requer nível 4 ou superior.

#### PUT `/api/admin/usuarios/{id}`
Actualiza utilizador.

#### POST `/api/admin/usuarios/{id}/senha`
Repõe palavra-passe.

#### GET `/api/admin/grupos`
Lista grupos e a quantidade de utilizadores associados. Requer nível 4 ou superior.

#### POST `/api/admin/grupos`
Cria um grupo com nome único e associa pelo menos uma permissão, na mesma transacção. Apenas Administrador ou SuperAdmin (nível 4 ou superior) pode criar grupos.

```json
{ "nome": "Peritos de Campo", "permissaoIds": [1, 2] }
```

#### GET `/api/admin/permissoes`
Lista o catálogo de permissões disponível para seleccionar durante a criação de um grupo. Requer nível 4 ou superior.

#### GET `/api/admin/grupos/{id}/usuarios`
Lista os identificadores dos utilizadores associados ao grupo. Requer nível 4 ou superior.

#### PUT `/api/admin/grupos/{id}/usuarios`
Substitui os membros desse grupo; os utilizadores podem pertencer simultaneamente a outros grupos. Cada utilizador deve continuar associado a pelo menos um grupo. A autorização da API continua baseada no perfil do utilizador; a associação a grupos não altera o nível de acesso.

```json
{ "usuarioIds": [1, 2, 3] }
```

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

### Esquema PostgreSQL (`sibinac`)

Para uma base vazia, execute `Database/sibinac_db(actualizado).sql` na base `sibinac`. Para uma base existente que já tenha tabelas de domínio, mas ainda não tenha as tabelas de autenticação, execute `Database/migracao_usuarios_sibinac.sql`; a migração reutiliza `tbl_grupo(id, nome)` e `tbl_operador`, semeia permissões ausentes (tanto no formato `codigo`/`descricao` como em `nome_permissao`) e define os cinco perfis. Se já houver autenticação com perfis antigos, execute `Database/migracao_perfis_usuario.sql`. Em instalações existentes, execute também `Database/migracao_grupos_multiplos.sql` para criar a relação muitos-para-muitos e migrar os grupos actuais dos utilizadores.

No arranque, `Database.Inicializar()` valida a existência de `sibinac.tbl_usuario` e `sibinac.tbl_usuario_grupo`, adiciona idempotentemente `tbl_usuario.password_changed_at` quando necessário, garante o identificador em `tbl_database_info` e assegura o utilizador administrador inicial associado ao grupo `Administradores`. Em bases existentes, as senhas recebem como data inicial o momento da migração, iniciando então o prazo de 30 dias. A coluna legada `tbl_usuario.id_grupo` é mantida para compatibilidade com o Desktop; as associações múltiplas são armazenadas em `tbl_usuario_grupo`. Principais tabelas:

- `tbl_usuario` / `tbl_usuario_grupo` / `tbl_grupo` / `tbl_grupo_permissao`
- `tbl_sessao` / `tbl_auditoria` / `tbl_database_info`
- `tbl_pessoa` / `tbl_ficha` / `tbl_boletim` / `tbl_imagem` / `tbl_zona`
- `tbl_analise_pericia` / `tbl_comparacao_biometrica` / `tbl_edicao_impressao`
- `tbl_aquisicao_aovivo` / `tbl_aquisicao_imagem`
- `tbl_face_expert_caso`
- `tbl_ocorrencia` / `tbl_ocorrencia_evento`

## Segurança

- **Autenticação**: Token JWT com expiração de 480 minutos
- **Validade de senha**: Máximo de 30 dias; senhas expiradas são bloqueadas no login e redefinidas por um administrador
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

Ao iniciar, a API serve primeiro `WebApp/dist`, se existir. Caso contrário, serve as páginas HTML de `WebApp` e usa `cad_usuario.html` como página inicial (`http://127.0.0.1:5080/`).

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

### Erro: "O schema PostgreSQL 'sibinac' ou a tabela 'tbl_usuario' não existem"
Se a base já contém outras tabelas, execute `Database/migracao_usuarios_sibinac.sql` na base `sibinac`; para uma base vazia, use `Database/sibinac_db(actualizado).sql`. Confirme também o `Search Path=sibinac` na string de ligação.

### Erro: "A API local e o DesktopApp estão ligados a bases de dados diferentes"
Encerre qualquer instância antiga da API na porta `5080`, confirme que `DesktopApp/SibinacDesktop/App.config` (`PostgresConnectionString`) e `ApiServer/appsettings.json` (`Database:ConnectionString`) apontam para o mesmo servidor/base PostgreSQL e reinicie a API.

### Erro: "401 Unauthorized"
Verifique se o token é válido e não expirou. Use `/api/auth/me` para testar.

## Contribuição

Para contribuir com o desenvolvimento:

1. Crie uma branch para a sua feature
2. Siga o padrão de código existente
3. Adicione testes se aplicável
4. Documente novos endpoints
5. Submeta um Pull Request

## Licença

Propriedade de SERNIC - Sistema Nacional de Identificação Criminal
