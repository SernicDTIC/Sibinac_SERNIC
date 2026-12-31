# WebApp — SIBINAC Web Portal

## Visão Geral

O WebApp é o portal web do SIBINAC, desenvolvido em React 18 com Vite. Funciona como PWA (Progressive Web App) com suporte offline através de IndexedDB, permitindo consulta de registos, dashboard, relatórios e administração.

## Tecnologias

- **Framework**: React 18.3.1
- **Build Tool**: Vite 5.4.11
- **Linguagem**: JavaScript (JSX)
- **PWA**: Service Worker + IndexedDB
- **Estilo**: CSS3 (styles.css)
- **Routing**: React Router (implícito via estado)

## Estrutura do Projeto

```
WebApp/
├── package.json           # Dependências e scripts
├── vite.config.js         # Configuração Vite
├── index.html            # HTML principal
├── public/               # Recursos estáticos
│   ├── manifest.json     # Manifest PWA
│   ├── sw.js            # Service Worker
│   └── icons/           # Ícones PWA
└── src/
    ├── main.jsx          # Ponto de entrada React
    ├── App.jsx           # Componente principal
    ├── api.js            # Cliente API
    ├── db.js             # IndexedDB wrapper
    ├── styles.css        # Estilos globais
    ├── assets/           # Recursos (logos)
    │   ├── SibinacLogo.png
    │   └── sernic-logo.png
    ├── components/       # Componentes partilhados
    │   └── PortalLayout.jsx
    └── pages/            # Páginas do portal
        ├── Dashboard.jsx      # Painel principal
        ├── Pesquisa.jsx       # Pesquisa de registos
        ├── Ficha.jsx          # Ficha detalhada
        ├── Fila.jsx           # Fila operacional
        ├── Relatorios.jsx     # Relatórios
        ├── Administracao.jsx  # Administração
        ├── PainelGrupos.jsx   # Criação de grupos e atribuição de permissões (SuperAdmin)
        ├── TabelasApoio.jsx   # Tabelas de apoio
        └── Perfil.jsx         # Perfil do utilizador
```

## Funcionalidades

### 1. Autenticação
- Login com username/password
- Token JWT armazenado em localStorage
- Validação automática de sessão
- Logout com limpeza de dados
- Timeout automático após 15 min de inatividade

### 2. Dashboard
- Indicadores principais
- Estatísticas de registos
- Gráficos e visualizações
- Acesso rápido a módulos

### 3. Pesquisa de Registos
- Pesquisa por múltiplos critérios:
  - Número de registo
  - Número de BI
  - Nome completo
  - Número de auto
  - Número de processo
  - Tipo de registo
  - Infracção
  - Estado
- Resultados paginados
- Filtros avançados

### 4. Ficha Detalhada
- Dados demográficos completos
- Imagens de boletim
- Histórico de workflow
- Impressões digitais
- Metadados do registo

### 5. Fila Operacional
- Lista de boletins pendentes
- Filtros por estado
- Actualização de estado
- Atribuição de operadores
- Priorização

### 6. Relatórios
- Resumos estatísticos
- Filtros por data, tipo, estado
- Exportação CSV
- Gráficos de tendências

### 7. Administração
- Gestão de utilizadores
- Painel de validade de senhas (expiração em 30 dias, dias restantes e redefinição administrativa)
- Criação de grupos com várias permissões, exclusiva para SuperAdmin
- Perfis e níveis de acesso
- Actividade de utilizadores
- Tabelas de apoio
- Configurações do sistema

### 8. Perfil do Utilizador
- Dados pessoais
- Alteração de palavra-passe
- Histórico de actividade
- Preferências

## PWA Features

### Service Worker
- Cache de assets estáticos
- Fallback offline
- Actualizações automáticas
- Background sync (futuro)

### IndexedDB
- Armazenamento local de:
  - Sessão do utilizador
  - Cache de consultas
  - Operações pendentes
  - Preferências

### Manifest
- Instalação como app
- Ícones e splash screens
- Orientação portrait
- Tema dark/light

## API Integration

### Cliente API (`api.js`)
```javascript
// Autenticação
login(username, password)
me()
logout()

// Registos
pesquisarRegistos(filtros)
opcoesRegistos()
detalheRegisto(numeroRegisto)
imagemUrl(numeroRegisto, slot)

// Dashboard
 dashboard()

// Fila
filaOperacional()
atualizarEstadoFila(numeroRegisto, estado)

// Relatórios
relatorios(filtros)
exportarRelatorioCsv(filtros)

// Administração
listarUsuarios()
criarUsuario(dados)
atualizarUsuario(id, dados)
reporSenhaUsuario(id, password)

// Tabelas
 tabelasApoio()
consultarTabela(tabela, limite, offset)

// Perfil
obterPerfil()
atualizarPerfil(dados)
trocarSenha(passwordAtual, passwordNova)
atividadePerfil(limite)
```

### IndexedDB (`db.js`)
```javascript
// Sessão
guardarSessao(sessao)
lerSessao()
limparSessao()

// Cache
guardarCache(chave, valor)
lerCache(chave)

// Pendentes
guardarPendente(tipo, dados)
listarPendentes()
```

## Componentes

### PortalLayout
Layout principal com sidebar recolhível.

**Props:**
- `utilizador`: Dados do utilizador
- `moduloAtivo`: ID do módulo activo
- `onSelecionarModulo`: Callback para mudar módulo
- `onSair`: Callback para logout
- `children`: Conteúdo da página

**Funcionalidades:**
- Sidebar com módulos visíveis por nível
- Menu de conta com opções de perfil
- Indicador de sessão
- Botão de recolher/expandir
- Footer com copyright

### Páginas

#### Dashboard.jsx
- Cards de indicadores
- Gráficos de estatísticas
- Actividade recente
- Alertas e notificações

#### Pesquisa.jsx
- Formulário de pesquisa
- Tabela de resultados
- Paginação
- Exportação de resultados

#### Ficha.jsx
- Layout detalhado do registo
- Galeria de imagens
- Secções colapsáveis
- Botões de acção

#### Fila.jsx
- Lista de boletins
- Filtros por estado
- Actualização inline
- Drag-and-drop (futuro)

#### Relatorios.jsx
- Selecção de filtros
- Visualização de dados
- Botão de exportação
- Gráficos interactivos

#### Administracao.jsx
- Tabela de utilizadores
- Formulário de criação/edição
- Gestão de perfis
- Actividade de auditoria

#### TabelasApoio.jsx
- Navegação por tabelas
- Visualização de dados
- Pesquisa e filtros
- Exportação

#### Perfil.jsx
- Formulário de dados pessoais
- Alteração de palavra-passe
- Histórico de actividade
- Preferências de interface

## Estilos

### Cores Institucionais
```css
:root {
  --cor-primaria: #EC3D0D;
  --cor-secundaria: #E9AC00;
  --cor-fundo: #F5E6D3;
  --cor-cartao: #FFFFFF;
  --cor-texto: #2A1B14;
  --cor-texto-suave: #8A5A3B;
  --cor-sucesso: #05966A;
  --cor-aviso: #E67E22;
  --cor-perigo: #C83C3C;
}
```

### Layout Responsivo
- Mobile-first approach
- Breakpoints para tablets/desktops
- Sidebar adaptativa
- Touch-friendly buttons

## Build e Deploy

### Desenvolvimento
```bash
cd WebApp
npm install
npm run dev
```

### Produção
```bash
npm run build
npm run preview
```

### Deploy
1. Build de produção: `npm run build`
2. Copiar `dist/` para servidor web
3. Configurar proxy para API
4. Configurar HTTPS
5. Configurar service worker

### Vite Config
```javascript
// vite.config.js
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

## PWA Configuration

### manifest.json
```json
{
  "name": "SIBINAC Portal",
  "short_name": "SIBINAC",
  "start_url": "/",
  "display": "standalone",
  "background_color": "#F5E6D3",
  "theme_color": "#EC3D0D",
  "icons": [
    {
      "src": "/icons/icon-192.png",
      "sizes": "192x192",
      "type": "image/png"
    }
  ]
}
```

### Service Worker
- Cache-first para assets
- Network-first para API
- Background sync para offline
- Push notifications (futuro)

## Segurança

- **Token Storage**: localStorage (considerar httpOnly cookies)
- **CORS**: Configurado no ApiServer
- **XSS**: React escapa automaticamente
- **CSRF**: Implementar se necessário
- **HTTPS**: Obrigatório em produção

## Performance

- **Code Splitting**: React.lazy para páginas
- **Memoização**: useMemo, useCallback
- **Virtualização**: Para listas grandes (futuro)
- **Lazy Loading**: Imagens e componentes
- **Bundle Size**: Monitorizar com vite-bundle-visualizer

## Troubleshooting

### Erro: "API not reachable"
- Verifique se ApiServer está em execução
- Verifique configuração de proxy no vite.config.js
- Verifique CORS no ApiServer

### Erro: "IndexedDB not supported"
- Verifique se o navegador suporta IndexedDB
- Verifique se não está em modo privado
- Limpe dados do site e tente novamente

### Erro: "Token expired"
- Faça login novamente
- Verifique expiração da sessão
- Limpe localStorage

## Contribuição

Para contribuir:

1. Siga o padrão de componentes React
2. Use hooks para estado e efeitos
3. Mantenha consistência visual
4. Adicione PropTypes ou TypeScript
5. Teste em diferentes navegadores
6. Documente novos componentes

## Licença

Propriedade de SERNIC - Sistema Nacional de Identificação Criminal
