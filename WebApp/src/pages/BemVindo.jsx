import React from 'react';
import sibinacLogo from '../assets/sernic-logo.png';

function obterSaudacao() {
  const hora = new Date().getHours();
  if (hora < 12) return 'Bom dia';
  if (hora < 18) return 'Boa tarde';
  return 'Boa noite';
}

export default function BemVindo({ utilizador }) {
  const nome = utilizador?.nomeExibicao || utilizador?.nome || utilizador?.username || 'Utilizador';
  const perfil = utilizador?.nivelNome || utilizador?.perfil || 'Utilizador';

  return (
    <section className="welcome-splash" role="dialog" aria-modal="true" aria-labelledby="welcome-splash-title">
      <div className="welcome-splash-card">
        <div className="welcome-splash-logo">
          <img src={sibinacLogo} alt="" />
        </div>
        <div className="welcome-splash-copy">
          <span className="welcome-splash-greeting">{obterSaudacao()} · LOGIN CONFIRMADO</span>
          <h1 id="welcome-splash-title">Bem-vindo ao SIBINAC</h1>
          <p>Sistema Biométrico Nacional Criminal</p>
          <div className="welcome-splash-user">
            <strong>{nome}</strong>
            <span>{perfil}</span>
          </div>
        </div>
      </div>
      <div className="welcome-splash-loading" aria-label="A preparar o portal">
        <span />
      </div>
      <p className="welcome-splash-status">A preparar o Portal Web…</p>
    </section>
  );
}
