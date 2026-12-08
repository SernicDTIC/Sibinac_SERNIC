import React, { useEffect, useState } from 'react';
import { obterPerfil, atualizarPerfil, trocarSenha, atividadePerfil } from '../api';
import { formatarData } from './Pesquisa';

const SECOES = [
  { id: 'dados', titulo: 'Os Meus Dados' },
  { id: 'senha', titulo: 'Trocar Palavra-passe' },
  { id: 'atividade', titulo: 'A Minha Atividade' },
];

export default function Perfil({ secaoInicial = 'dados', onFechar }) {
  const [perfil, setPerfil] = useState(null);
  const [secao, setSecao] = useState(secaoInicial);
  const [erro, setErro] = useState('');
  const [aviso, setAviso] = useState('');
  const [aGuardar, setAGuardar] = useState(false);

  const [formDados, setFormDados] = useState({ nome: '', email: '' });
  const [formSenha, setFormSenha] = useState({ atual: '', nova: '', confirmar: '' });
  const [atividade, setAtividade] = useState(null);

  useEffect(() => {
    obterPerfil()
      .then((d) => {
        setPerfil(d.usuario);
        setFormDados({ nome: d.usuario.nome || '', email: d.usuario.email || '' });
      })
      .catch((e) => setErro(e.message || 'Falha ao carregar o perfil.'));
  }, []);

  useEffect(() => {
    if (secao === 'atividade' && atividade === null) {
      atividadePerfil(30)
        .then((d) => setAtividade(d.atividade || []))
        .catch(() => setAtividade([]));
    }
  }, [secao, atividade]);

  async function guardarDados(e) {
    e.preventDefault();
    setAGuardar(true);
    setErro('');
    setAviso('');
    try {
      await atualizarPerfil({ nome: formDados.nome, email: formDados.email });
      setPerfil((p) => ({ ...p, nome: formDados.nome, email: formDados.email }));
      setAviso('Dados atualizados com sucesso.');
    } catch (err) {
      setErro(err.message || 'Falha ao atualizar os dados.');
    } finally {
      setAGuardar(false);
    }
  }

  async function guardarSenha(e) {
    e.preventDefault();
    setErro('');
    setAviso('');
    if (formSenha.nova !== formSenha.confirmar) {
      setErro('A confirmação da nova palavra-passe não coincide.');
      return;
    }
    setAGuardar(true);
    try {
      await trocarSenha(formSenha.atual, formSenha.nova);
      setFormSenha({ atual: '', nova: '', confirmar: '' });
      setAviso('Palavra-passe alterada com sucesso.');
    } catch (err) {
      setErro(err.message || 'Falha ao alterar a palavra-passe.');
    } finally {
      setAGuardar(false);
    }
  }

  return (
    <div className="perfil-overlay" onClick={onFechar}>
      <div className="perfil-modal" onClick={(e) => e.stopPropagation()}>
        <div className="perfil-cabecalho">
          <div className="perfil-avatar-grande">
            {(perfil?.nome || '?').charAt(0).toUpperCase()}
          </div>
          <div>
            <h2>{perfil?.nome || '…'}</h2>
            <p className="perfil-sub">
              {perfil?.username} • {perfil?.perfil} • Nível {perfil?.nivelNome}
            </p>
          </div>
          <button type="button" className="perfil-fechar" onClick={onFechar} aria-label="Fechar">✕</button>
        </div>

        <div className="perfil-tabs">
          {SECOES.map((s) => (
            <button
              key={s.id}
              type="button"
              className={`perfil-tab ${secao === s.id ? 'ativo' : ''}`}
              onClick={() => setSecao(s.id)}
            >
              {s.titulo}
            </button>
          ))}
        </div>

        <div className="perfil-corpo">
          {erro && <div className="erro">{erro}</div>}
          {aviso && <div className="sucesso-msg">{aviso}</div>}

          {secao === 'dados' && (
            <form onSubmit={guardarDados} className="perfil-form">
              <div className="filtro">
                <label>Nome de utilizador</label>
                <input value={perfil?.username || ''} disabled />
              </div>
              <div className="filtro">
                <label>Nome completo</label>
                <input
                  value={formDados.nome}
                  onChange={(e) => setFormDados({ ...formDados, nome: e.target.value })}
                  required
                />
              </div>
              <div className="filtro">
                <label>Email</label>
                <input
                  type="email"
                  value={formDados.email}
                  onChange={(e) => setFormDados({ ...formDados, email: e.target.value })}
                />
              </div>
              <div className="filtro">
                <label>Perfil / Nível</label>
                <input value={`${perfil?.perfil || ''} — ${perfil?.nivelNome || ''}`} disabled />
              </div>
              <div className="filtro">
                <label>Último acesso</label>
                <input value={formatarData(perfil?.ultimo_acesso)} disabled />
              </div>
              <div className="filtros-acoes">
                <button type="submit" className="btn-primario" disabled={aGuardar}>
                  {aGuardar ? 'A GUARDAR…' : 'GUARDAR ALTERAÇÕES'}
                </button>
              </div>
            </form>
          )}

          {secao === 'senha' && (
            <form onSubmit={guardarSenha} className="perfil-form">
              <div className="filtro">
                <label>Palavra-passe actual</label>
                <input
                  type="password"
                  autoComplete="current-password"
                  value={formSenha.atual}
                  onChange={(e) => setFormSenha({ ...formSenha, atual: e.target.value })}
                  required
                />
              </div>
              <div className="filtro">
                <label>Nova palavra-passe</label>
                <input
                  type="password"
                  autoComplete="new-password"
                  value={formSenha.nova}
                  onChange={(e) => setFormSenha({ ...formSenha, nova: e.target.value })}
                  required
                  minLength={6}
                />
              </div>
              <div className="filtro">
                <label>Confirmar nova palavra-passe</label>
                <input
                  type="password"
                  autoComplete="new-password"
                  value={formSenha.confirmar}
                  onChange={(e) => setFormSenha({ ...formSenha, confirmar: e.target.value })}
                  required
                  minLength={6}
                />
              </div>
              <div className="filtros-acoes">
                <button type="submit" className="btn-primario" disabled={aGuardar}>
                  {aGuardar ? 'A ALTERAR…' : 'ALTERAR PALAVRA-PASSE'}
                </button>
              </div>
            </form>
          )}

          {secao === 'atividade' && (
            atividade === null ? (
              <div className="vazio">A carregar atividade…</div>
            ) : atividade.length === 0 ? (
              <div className="vazio-inline">Sem atividade registada.</div>
            ) : (
              <ul className="atividade-lista">
                {atividade.map((a, i) => (
                  <li key={i}>
                    <span className="mono atividade-data">{formatarData(a.criado_em)}</span>
                    <span className="atividade-acao">{a.acao}</span>
                    {a.detalhe && <span className="atividade-detalhe">{a.detalhe}</span>}
                  </li>
                ))}
              </ul>
            )
          )}
        </div>
      </div>
    </div>
  );
}
