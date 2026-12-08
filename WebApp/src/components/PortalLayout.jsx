import React, { useEffect, useRef, useState } from 'react';
import sibinacLogo from '../assets/sernic-logo.png';
import Perfil from '../pages/Perfil.jsx';

// Módulos do portal. `minNivel` usa a mesma escala do desktop:
// 1=Consulta, 2=Operador, 3=Expert, 4=Administrador, 5=SuperAdmin.
// O "todo o web" fica reservado a Administrador e SuperAdmin;
// Operador e Expert usam o web apenas para autenticar e consultar registos.
const MODULOS = [
  { id: 'dashboard', titulo: 'Dashboard', subtitulo: 'Painel principal e indicadores', minNivel: 1 },
  { id: 'pesquisa', titulo: 'Consulta de Registos', subtitulo: 'Pesquisa rápida e ficha detalhada', minNivel: 1 },
  { id: 'fila', titulo: 'Fila Operacional', subtitulo: 'Pendências e acompanhamento de boletins', minNivel: 4 },
  { id: 'relatorios', titulo: 'Relatórios', subtitulo: 'Estatísticas e exportações', minNivel: 4 },
  { id: 'admin', titulo: 'Administração', subtitulo: 'Utilizadores, perfis e acessos', minNivel: 4 },
  { id: 'tabelas', titulo: 'Tabelas de Apoio', subtitulo: 'Dados de apoio do sistema', minNivel: 4 },
];

// Ícones SVG (estilo outline, stroke atual)
function Icone({ id }) {
  const comum = {
    width: 18, height: 18, viewBox: '0 0 24 24', fill: 'none',
    stroke: 'currentColor', strokeWidth: 2, strokeLinecap: 'round', strokeLinejoin: 'round',
    'aria-hidden': 'true',
  };
  switch (id) {
    case 'dashboard':
      return (
        <svg {...comum}>
          <rect x="3" y="3" width="7" height="9" rx="1" />
          <rect x="14" y="3" width="7" height="5" rx="1" />
          <rect x="14" y="12" width="7" height="9" rx="1" />
          <rect x="3" y="16" width="7" height="5" rx="1" />
        </svg>
      );
    case 'pesquisa':
      return (
        <svg {...comum}>
          <circle cx="11" cy="11" r="7" />
          <line x1="21" y1="21" x2="16.5" y2="16.5" />
        </svg>
      );
    case 'fila':
      return (
        <svg {...comum}>
          <line x1="8" y1="6" x2="21" y2="6" />
          <line x1="8" y1="12" x2="21" y2="12" />
          <line x1="8" y1="18" x2="21" y2="18" />
          <line x1="3" y1="6" x2="3.01" y2="6" />
          <line x1="3" y1="12" x2="3.01" y2="12" />
          <line x1="3" y1="18" x2="3.01" y2="18" />
        </svg>
      );
    case 'relatorios':
      return (
        <svg {...comum}>
          <line x1="18" y1="20" x2="18" y2="10" />
          <line x1="12" y1="20" x2="12" y2="4" />
          <line x1="6" y1="20" x2="6" y2="14" />
          <line x1="3" y1="20" x2="21" y2="20" />
        </svg>
      );
    case 'admin':
      return (
        <svg {...comum}>
          <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z" />
          <polyline points="9 12 11 14 15 10" />
        </svg>
      );
    case 'tabelas':
      return (
        <svg {...comum}>
          <rect x="3" y="3" width="18" height="18" rx="2" />
          <line x1="3" y1="9" x2="21" y2="9" />
          <line x1="3" y1="15" x2="21" y2="15" />
          <line x1="9" y1="3" x2="9" y2="21" />
        </svg>
      );
    default:
      return (
        <svg {...comum}>
          <circle cx="12" cy="12" r="9" />
        </svg>
      );
  }
}

function IconeSair() {
  return (
    <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor"
      strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
      <path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4" />
      <polyline points="16 17 21 12 16 7" />
      <line x1="21" y1="12" x2="9" y2="12" />
    </svg>
  );
}

function IconeMini({ children }) {
  return (
    <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor"
      strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
      {children}
    </svg>
  );
}

const IconePerfil = () => (
  <IconeMini>
    <path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2" />
    <circle cx="12" cy="7" r="4" />
  </IconeMini>
);

const IconeEditar = () => (
  <IconeMini>
    <path d="M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7" />
    <path d="M18.5 2.5a2.12 2.12 0 0 1 3 3L12 15l-4 1 1-4z" />
  </IconeMini>
);

const IconeChave = () => (
  <IconeMini>
    <path d="M21 2l-2 2m-7.61 7.61a5.5 5.5 0 1 1-7.778 7.778 5.5 5.5 0 0 1 7.777-7.777zm0 0L15.5 7.5m0 0l3 3L22 7l-3-3m-3.5 3.5L19 4" />
  </IconeMini>
);

const IconeAtividade = () => (
  <IconeMini>
    <polyline points="22 12 18 12 15 21 9 3 6 12 2 12" />
  </IconeMini>
);

function IconeMenu({ recolhido }) {  return recolhido ? (
    <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor"
      strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
      <line x1="3" y1="6" x2="21" y2="6" />
      <line x1="3" y1="12" x2="21" y2="12" />
      <line x1="3" y1="18" x2="21" y2="18" />
    </svg>
  ) : (
    <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor"
      strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
      <rect x="3" y="3" width="18" height="18" rx="2" />
      <line x1="9" y1="3" x2="9" y2="21" />
    </svg>
  );
}

const CHAVE_SIDEBAR = 'sibinac_sidebar_recolhida';

export default function PortalLayout({ utilizador, moduloAtivo, onSelecionarModulo, onSair, children }) {
  const [recolhido, setRecolhido] = useState(
    () => typeof localStorage !== 'undefined' && localStorage.getItem(CHAVE_SIDEBAR) === '1'
  );
  const [menuConta, setMenuConta] = useState(false);
  const [perfilAberto, setPerfilAberto] = useState(null); // secção inicial ou null
  const menuRef = useRef(null);
  const nivel = utilizador?.nivel ?? 1;
  const modulosVisiveis = MODULOS.filter((m) => nivel >= m.minNivel);

  // Fecha o menu de conta ao clicar fora
  useEffect(() => {
    if (!menuConta) return;
    function aoClicarFora(e) {
      if (menuRef.current && !menuRef.current.contains(e.target)) setMenuConta(false);
    }
    document.addEventListener('mousedown', aoClicarFora);
    return () => document.removeEventListener('mousedown', aoClicarFora);
  }, [menuConta]);

  function abrirPerfil(secao) {
    setMenuConta(false);
    setPerfilAberto(secao);
  }

  function alternarSidebar() {
    setRecolhido((v) => {
      const novo = !v;
      try { localStorage.setItem(CHAVE_SIDEBAR, novo ? '1' : '0'); } catch { /* sem storage */ }
      return novo;
    });
  }

  return (
    <div className={`portal ${recolhido ? 'sidebar-recolhida' : ''}`}>
      <aside className="sidebar">
        <div className="sidebar-topo">
          <div className="sidebar-logo">
            <img src={sibinacLogo} alt="SIBINAC" />
            {!recolhido && (
              <div>
                <strong>SIBINAC</strong>
                <span>Portal Web</span>
              </div>
            )}
          </div>
          <button
            type="button"
            className="btn-toggle-sidebar"
            onClick={alternarSidebar}
            title={recolhido ? 'Expandir menu' : 'Recolher menu'}
            aria-label={recolhido ? 'Expandir menu' : 'Recolher menu'}
          >
            <IconeMenu recolhido={recolhido} />
          </button>
        </div>

        <nav className="sidebar-nav">
          {modulosVisiveis.map((m) => (
            <button
              key={m.id}
              type="button"
              className={`nav-item ${moduloAtivo === m.id ? 'ativo' : ''}`}
              onClick={() => onSelecionarModulo(m.id)}
              title={recolhido ? m.titulo : m.subtitulo}
            >
              <span className="nav-icone"><Icone id={m.id} /></span>
              {!recolhido && (
                <span className="nav-textos">
                  <span className="nav-titulo">{m.titulo}</span>
                  <span className="nav-sub">{m.subtitulo}</span>
                </span>
              )}
            </button>
          ))}
        </nav>

        <div className="sidebar-rodape" ref={menuRef}>
          <div className="sidebar-utilizador menu-conta">
            <button
              type="button"
              className="avatar-btn"
              onClick={() => setMenuConta((v) => !v)}
              title="A minha conta"
              aria-label="A minha conta"
              aria-expanded={menuConta}
            >
              <span className="avatar">{(utilizador?.nomeExibicao || '?').charAt(0).toUpperCase()}</span>
            </button>
            {!recolhido && (
              <button
                type="button"
                className="conta-info"
                onClick={() => setMenuConta((v) => !v)}
                title="A minha conta"
              >
                <strong>{utilizador?.nomeExibicao}</strong>
                <span>{utilizador?.nivelNome || utilizador?.perfil}</span>
              </button>
            )}
            {menuConta && (
              <div className={`menu-conta-dropdown ${recolhido ? 'dropdown-cima' : ''}`}>
                <button type="button" onClick={() => abrirPerfil('dados')}>
                  <IconePerfil /> Os meus dados
                </button>
                <button type="button" onClick={() => abrirPerfil('dados')}>
                  <IconeEditar /> Atualizar dados
                </button>
                <button type="button" onClick={() => abrirPerfil('senha')}>
                  <IconeChave /> Trocar palavra-passe
                </button>
                <button type="button" onClick={() => abrirPerfil('atividade')}>
                  <IconeAtividade /> A minha atividade
                </button>
                <div className="menu-conta-separador" />
                <button type="button" className="menu-conta-sair" onClick={() => { setMenuConta(false); onSair(); }}>
                  <IconeSair /> Sair do sistema
                </button>
              </div>
            )}
          </div>
          <button
            type="button"
            className="btn-sair-sidebar"
            onClick={onSair}
            title={recolhido ? 'Sair do sistema' : undefined}
          >
            <IconeSair />
            {!recolhido && <span>Sair do sistema</span>}
          </button>
        </div>
      </aside>

      <div className="portal-corpo">
        <header className="portal-topo">
          <span className="portal-titulo">
            {modulosVisiveis.find((m) => m.id === moduloAtivo)?.titulo || 'SIBINAC'}
          </span>
          <span className="portal-sessao">
            {utilizador?.username} • {utilizador?.nivelNome}
          </span>
        </header>
        <main className="portal-conteudo">{children}</main>
        <footer className="portal-rodape">
          <span>© 2026 SERNIC • Uso Restrito</span>
        </footer>
      </div>

      {perfilAberto && (
        <Perfil secaoInicial={perfilAberto} onFechar={() => setPerfilAberto(null)} />
      )}
    </div>
  );
}
