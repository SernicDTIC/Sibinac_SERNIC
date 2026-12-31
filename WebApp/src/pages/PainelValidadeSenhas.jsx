import React, { useCallback, useEffect, useState } from 'react';
import { listarUsuarios, reporSenhaUsuario } from '../api';
import { formatarData } from './Pesquisa';

function senhaExpirada(usuario) {
  return usuario.password_expired === true || Number(usuario.password_days_remaining) <= 0;
}

export default function PainelValidadeSenhas({ onFechar }) {
  const [usuarios, setUsuarios] = useState([]);
  const [loading, setLoading] = useState(true);
  const [erro, setErro] = useState('');
  const [aviso, setAviso] = useState('');
  const [senhas, setSenhas] = useState({});
  const [aGuardarId, setAGuardarId] = useState(null);

  const carregar = useCallback(() => {
    setLoading(true);
    listarUsuarios()
      .then((dados) => setUsuarios(dados.usuarios || []))
      .catch((e) => setErro(e.message || 'Falha ao carregar o estado das senhas.'))
      .finally(() => setLoading(false));
  }, []);

  useEffect(() => { carregar(); }, [carregar]);

  useEffect(() => {
    function fecharComEscape(event) {
      if (event.key === 'Escape' && aGuardarId === null) onFechar();
    }
    document.addEventListener('keydown', fecharComEscape);
    return () => document.removeEventListener('keydown', fecharComEscape);
  }, [aGuardarId, onFechar]);

  async function redefinirSenha(usuario) {
    const password = senhas[usuario.id];
    if (!password || password.length < 6) {
      setErro('A nova senha deve ter pelo menos 6 caracteres.');
      return;
    }

    setAGuardarId(usuario.id);
    setErro('');
    setAviso('');
    try {
      await reporSenhaUsuario(usuario.id, password);
      setAviso(`A senha de "${usuario.username}" foi redefinida. O prazo de 30 dias foi reiniciado.`);
      setSenhas((valores) => ({ ...valores, [usuario.id]: '' }));
      carregar();
    } catch (e) {
      setErro(e.message || 'Falha ao redefinir a senha.');
    } finally {
      setAGuardarId(null);
    }
  }

  const expiradas = usuarios.filter(senhaExpirada).length;
  const proximas = usuarios.filter((u) =>
    !senhaExpirada(u) && Number(u.password_days_remaining) <= 7
  ).length;

  return (
    <section className="modal-senhas" role="dialog" aria-modal="true" aria-labelledby="modal-senhas-titulo">
      <header className="modal-senhas-cabecalho">
        <div>
          <span className="modal-cadastro-etiqueta">ADMINISTRAÇÃO</span>
          <h2 id="modal-senhas-titulo">Controlo da validade das senhas</h2>
          <p>As senhas expiram após 30 dias. Senhas expiradas requerem redefinição por um administrador.</p>
        </div>
        <button
          type="button"
          className="modal-cadastro-fechar"
          onClick={onFechar}
          aria-label="Fechar painel de validade das senhas"
          disabled={aGuardarId !== null}
        >
          ×
        </button>
      </header>

      <div className="modal-senhas-conteudo">
        {erro && <div className="erro">{erro}</div>}
        {aviso && <div className="sucesso-msg">{aviso}</div>}

        <div className="password-dashboard-metricas">
          <article className="password-metrica">
            <span>Utilizadores registados</span>
            <strong>{usuarios.length}</strong>
          </article>
          <article className="password-metrica password-metrica-expirada">
            <span>Senhas expiradas</span>
            <strong>{expiradas}</strong>
          </article>
          <article className="password-metrica">
            <span>Expiram em até 7 dias</span>
            <strong>{proximas}</strong>
          </article>
        </div>

        {loading ? (
          <div className="vazio">A carregar validade das senhas…</div>
        ) : (
          <div className="tabela-wrap modal-senhas-tabela">
            <table className="tabela">
              <thead>
                <tr>
                  <th>Utilizador</th>
                  <th>Senha alterada</th>
                  <th>Expira em</th>
                  <th>Dias restantes</th>
                  <th>Redefinir senha</th>
                </tr>
              </thead>
              <tbody>
                {usuarios.map((usuario) => {
                  const dias = Number(usuario.password_days_remaining);
                  const expirada = senhaExpirada(usuario);
                  const estadoClass = expirada ? 'badge-falhou' : dias <= 7 ? 'badge-em-captura' : 'badge-submetido';
                  return (
                    <tr key={usuario.id}>
                      <td>
                        <strong>{usuario.nome || usuario.username}</strong>
                        <span className="modal-senhas-username">{usuario.username}</span>
                      </td>
                      <td className="mono">{formatarData(usuario.password_changed_at)}</td>
                      <td className="mono">{formatarData(usuario.password_expires_at)}</td>
                      <td>
                        <span className={`badge-estado ${estadoClass}`}>
                          {expirada ? 'Expirada' : `${dias} ${dias === 1 ? 'dia' : 'dias'}`}
                        </span>
                      </td>
                      <td>
                        <div className="modal-senhas-redefinir">
                          <input
                            type="password"
                            value={senhas[usuario.id] || ''}
                            onChange={(e) => setSenhas((valores) => ({ ...valores, [usuario.id]: e.target.value }))}
                            placeholder="Nova senha"
                            minLength={6}
                            aria-label={`Nova senha para ${usuario.username}`}
                          />
                          <button
                            type="button"
                            className="btn-mini"
                            onClick={() => redefinirSenha(usuario)}
                            disabled={aGuardarId !== null}
                          >
                            {aGuardarId === usuario.id ? 'A GUARDAR…' : 'REPOR'}
                          </button>
                        </div>
                      </td>
                    </tr>
                  );
                })}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </section>
  );
}
