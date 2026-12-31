import React from 'react';
import sibinacLogo from '../assets/sernic-logo.png';

export default function PortalLayout({
  utilizador,
  moduloAtivo,
  onCadastrarUsuario,
  onAbrirPainelSenhas,
  onAbrirPainelGrupos,
  modalAtivo,
  children,
}) {
  const podeCadastrar = (utilizador?.nivel ?? 1) >= 4;
  const podeCriarGrupos = Number(utilizador?.nivel) === 5;
  const titulos = {
    dashboard: 'Dashboard',
    pesquisa: 'Consulta de Registos',
    fila: 'Fila Operacional',
    relatorios: 'Relatórios',
    admin: 'Administração',
    tabelas: 'Tabelas de Apoio',
  };
  const tituloModulo = titulos[moduloAtivo] || 'SIBINAC';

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
            <button type="button" className="btn-painel-senhas" onClick={onAbrirPainelSenhas}>
              Validade de Senhas
            </button>
          </div>
        )}
      </aside>

      <div className="portal-corpo">
        <header className="portal-topo">
          <span className="portal-titulo">{tituloModulo}</span>
          <div className="portal-topo-acoes">
            {podeCriarGrupos && (
              <button type="button" className="portal-botao-grupos" onClick={onAbrirPainelGrupos}>
                Grupos e Permissões
              </button>
            )}
            <span className="portal-sessao">
              {utilizador?.username} • {utilizador?.nivelNome}
            </span>
          </div>
        </header>
        <main className="portal-conteudo">{children}</main>
        <footer className="portal-rodape">
          <span>© 2026 SERNIC • Uso Restrito</span>
        </footer>
      </div>
    </div>
  );
}
