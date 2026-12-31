import React, { useCallback, useEffect, useState } from 'react';
import { criarGrupo, listarGrupos, listarPermissoes } from '../api';

export default function PainelGrupos({ onFechar }) {
  const [grupos, setGrupos] = useState([]);
  const [permissoes, setPermissoes] = useState([]);
  const [nome, setNome] = useState('');
  const [permissaoIds, setPermissaoIds] = useState([]);
  const [loading, setLoading] = useState(true);
  const [guardando, setGuardando] = useState(false);
  const [erro, setErro] = useState('');
  const [aviso, setAviso] = useState('');

  const carregar = useCallback(async () => {
    setLoading(true);
    setErro('');
    try {
      const [dadosGrupos, dadosPermissoes] = await Promise.all([
        listarGrupos(),
        listarPermissoes(),
      ]);
      setGrupos(dadosGrupos.grupos || []);
      setPermissoes(dadosPermissoes.permissoes || []);
    } catch (e) {
      setErro(e.message || 'Falha ao carregar grupos e permissões.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => { carregar(); }, [carregar]);

  useEffect(() => {
    function fecharComEscape(event) {
      if (event.key === 'Escape' && !guardando) onFechar();
    }
    document.addEventListener('keydown', fecharComEscape);
    return () => document.removeEventListener('keydown', fecharComEscape);
  }, [guardando, onFechar]);

  function alternarPermissao(id) {
    setPermissaoIds((atuais) =>
      atuais.includes(id) ? atuais.filter((item) => item !== id) : [...atuais, id]
    );
  }

  async function guardar(e) {
    e.preventDefault();
    setErro('');
    setAviso('');
    const nomeGrupo = nome.trim();
    if (!nomeGrupo) {
      setErro('Informe o nome do grupo.');
      return;
    }
    if (permissaoIds.length === 0) {
      setErro('Seleccione pelo menos uma permissão para o grupo.');
      return;
    }

    setGuardando(true);
    try {
      await criarGrupo({ nome: nomeGrupo, permissaoIds });
      const rotuloPermissoes = permissaoIds.length === 1 ? 'permissão' : 'permissões';
      setAviso(`Grupo "${nomeGrupo}" criado com ${permissaoIds.length} ${rotuloPermissoes}.`);
      setNome('');
      setPermissaoIds([]);
      await carregar();
    } catch (e) {
      setErro(e.message || 'Falha ao criar o grupo.');
    } finally {
      setGuardando(false);
    }
  }

  return (
    <section className="modal-grupos" role="dialog" aria-modal="true" aria-labelledby="modal-grupos-titulo">
      <header className="modal-grupos-cabecalho">
        <div>
          <span className="modal-cadastro-etiqueta">SUPERADMIN</span>
          <h2 id="modal-grupos-titulo">Grupos e Permissões</h2>
          <p>Crie grupos e associe uma ou mais permissões a cada grupo.</p>
        </div>
        <button
          type="button"
          className="modal-cadastro-fechar"
          onClick={onFechar}
          aria-label="Fechar grupos e permissões"
          disabled={guardando}
        >
          ×
        </button>
      </header>

      <div className="modal-grupos-conteudo">
        {erro && <div className="erro" role="alert">{erro}</div>}
        {aviso && <div className="sucesso-msg" role="status">{aviso}</div>}

        <form className="grupo-formulario" onSubmit={guardar}>
          <label className="modal-cadastro-campo">
            <span>Nome do grupo</span>
            <input
              value={nome}
              onChange={(e) => setNome(e.target.value)}
              maxLength={100}
              required
              disabled={guardando}
              placeholder="Ex.: Peritos de Campo"
            />
          </label>

          <div className="grupo-permissoes-cabecalho">
            <div>
              <h3>Permissões do grupo</h3>
              <p>Selecione todas as permissões que este grupo deve possuir.</p>
            </div>
            <span>{permissaoIds.length} selecionada(s)</span>
          </div>

          {loading ? (
            <div className="vazio">A carregar permissões…</div>
          ) : permissoes.length === 0 ? (
            <div className="vazio">Não existem permissões disponíveis.</div>
          ) : (
            <div className="grupo-permissoes-lista">
              {permissoes.map((permissao) => (
                <label
                  className={`grupo-permissao ${permissaoIds.includes(permissao.id) ? 'grupo-permissao-selecionada' : ''}`}
                  key={permissao.id}
                >
                  <input
                    type="checkbox"
                    checked={permissaoIds.includes(permissao.id)}
                    onChange={() => alternarPermissao(permissao.id)}
                    disabled={guardando}
                  />
                  <span>{permissao.nome}</span>
                </label>
              ))}
            </div>
          )}

          <div className="modal-grupos-acoes">
            <button type="button" className="btn-secundario" onClick={onFechar} disabled={guardando}>
              Fechar
            </button>
            <button
              type="submit"
              className="btn-primario"
              disabled={loading || guardando || permissoes.length === 0}
            >
              {guardando ? 'A CRIAR…' : 'CRIAR GRUPO'}
            </button>
          </div>
        </form>

        <section className="grupos-existentes">
          <h3>Grupos existentes ({grupos.length})</h3>
          {loading ? (
            <div className="vazio-inline">A carregar grupos…</div>
          ) : grupos.length === 0 ? (
            <div className="vazio-inline">Ainda não há grupos criados.</div>
          ) : (
            <ul>
              {grupos.map((grupo) => (
                <li key={grupo.id}>
                  <strong>{grupo.nome}</strong>
                  <span>{grupo.quantidade_utilizadores} utilizador(es)</span>
                </li>
              ))}
            </ul>
          )}
        </section>
      </div>
    </section>
  );
}
