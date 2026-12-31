import React from 'react';
import sibinacLogo from '../assets/sernic-logo.png';

export default function PortalLayout({ utilizador, moduloAtivo, onCadastrarUsuario, modalAtivo, children }) {
  const podeCadastrar = (utilizador?.nivel ?? 1) >= 4;
  const tituloModulo = moduloAtivo === 'admin' ? 'Cadastrar Utilizador' : moduloAtivo || 'SIBINAC';

  return (
    <div className={`portal ${modalAtivo ? 'portal-com-modal' : ''}`}>
      <aside className="sidebar">
        <div className="sidebar-topo">
          <div className="sidebar-logo">
            <img src={sibinacLogo} alt="SIBINAC" />
            <div>
              <strong>SIBINAC</strong>
              <span>Portal Web</span>
            </div>
          </div>
        </div>
        {podeCadastrar && (
          <div className="sidebar-acoes">
            <button type="button" className="btn-cadastrar-usuario" onClick={onCadastrarUsuario}>
              Cadastrar Utilizador
            </button>
          </div>
        )}
      </aside>

      <div className="portal-corpo">
        <header className="portal-topo">
          <span className="portal-titulo">{tituloModulo}</span>
          <span className="portal-sessao">
            {utilizador?.username} • {utilizador?.nivelNome}
          </span>
        </header>
        <main className="portal-conteudo">{children}</main>
        <footer className="portal-rodape">
          <span>© 2026 SERNIC • Uso Restrito</span>
        </footer>
      </div>
    </div>
  );
}
