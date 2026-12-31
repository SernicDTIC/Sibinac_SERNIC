import React, { useCallback, useEffect, useState } from 'react';
import { listarUsuarios, criarUsuario, atualizarUsuario, reporSenhaUsuario } from '../api';
import { formatarData } from './Pesquisa';

const PERFIS = ['SuperAdmin', 'Administrador', 'Expert', 'Operador', 'Consulta'];

const NOMES_NIVEL = { 1: 'Consulta', 2: 'Operador', 3: 'Expert', 4: 'Administrador', 5: 'SuperAdmin' };

function nivelDoPerfil(perfil) {
  const p = (perfil || '').toLowerCase();
  if (p.includes('super') && (p.includes('admin') || p.includes('administrador'))) return 5;
  if (p.includes('administrador') || p.includes('admin') || p.includes('gestor') ||
      p.includes('gerente') || p.includes('coordenador') || p.includes('supervisor')) return 4;
  if (p.includes('expert')) return 3;
  if (p.includes('operador') || p.includes('analista') || p.includes('perito') ||
      p.includes('tecnico') || p.includes('especialista')) return 2;
  return 1;
}

const FORM_VAZIO = { username: '', password: '', nome: '', perfil: 'Operador', email: '' };

export default function Administracao() {
  const [usuarios, setUsuarios] = useState([]);
  const [loading, setLoading] = useState(true);
  const [erro, setErro] = useState('');
  const [aviso, setAviso] = useState('');
  const [editando, setEditando] = useState(null); // id em edição
  const [form, setForm] = useState(FORM_VAZIO);
  const [novaSenha, setNovaSenha] = useState({}); // id -> password digitada
  const [aGuardar, setAGuardar] = useState(false);

  const carregar = useCallback(() => {
    setLoading(true);
    listarUsuarios()
      .then((d) => setUsuarios(d.usuarios || []))
      .catch((e) => setErro(e.message || 'Falha ao carregar utilizadores.'))
      .finally(() => setLoading(false));
  }, []);

  useEffect(() => { carregar(); }, [carregar]);

  function iniciarNovo() {
    setEditando('novo');
    setForm(FORM_VAZIO);
    setErro('');
    setAviso('');
  }

  function iniciarEdicao(u) {
    setEditando(u.id);
    setForm({ username: u.username, password: '', nome: u.nome || '', perfil: u.perfil || 'Operador', email: u.email || '' });
    setErro('');
    setAviso('');
  }

  function cancelarEdicao() {
    setEditando(null);
    setForm(FORM_VAZIO);
  }

  async function guardar(e) {
    e.preventDefault();
    setAGuardar(true);
    setErro('');
    setAviso('');
    try {
      if (editando === 'novo') {
        await criarUsuario(form);
        setAviso(`Utilizador "${form.username}" criado com sucesso.`);
      } else {
        await atualizarUsuario(editando, {
          nome: form.nome,
          perfil: form.perfil,
          email: form.email,
        });
        setAviso('Utilizador atualizado com sucesso.');
      }
      cancelarEdicao();
      carregar();
    } catch (err) {
      setErro(err.message || 'Falha ao guardar.');
    } finally {
      setAGuardar(false);
    }
  }

  async function alternarAtivo(u) {
    setErro('');
    setAviso('');
    try {
      await atualizarUsuario(u.id, { ativo: u.ativo !== 1 });
      setAviso(`Utilizador "${u.username}" ${u.ativo === 1 ? 'desativado' : 'ativado'}.`);
      carregar();
    } catch (err) {
      setErro(err.message || 'Falha ao alterar o estado do utilizador.');
    }
  }

  async function salvarSenha(id) {
    const password = novaSenha[id];
    if (!password || password.length < 6) {
      setErro('A nova palavra-passe deve ter pelo menos 6 caracteres.');
      return;
    }
    setErro('');
    setAviso('');
    try {
      await reporSenhaUsuario(id, password);
      setAviso('Palavra-passe atualizada com sucesso.');
      setNovaSenha((s) => ({ ...s, [id]: '' }));
      carregar();
    } catch (err) {
      setErro(err.message || 'Falha ao repor a palavra-passe.');
    }
  }

  if (loading) return <div className="vazio">A carregar utilizadores…</div>;

  const aEditar = usuarios.find((u) => u.id === editando);
  return (
    <div className="admin">
      {erro && <div className="erro">{erro}</div>}
      {aviso && <div className="sucesso-msg">{aviso}</div>}

      <div className="admin-cabecalho">
        <h3 className="admin-titulo">Utilizadores do Sistema ({usuarios.length})</h3>
        <button type="button" className="btn-primario btn-pequeno" onClick={iniciarNovo} disabled={editando !== null}>
          + NOVO UTILIZADOR
        </button>
      </div>

      {editando !== null && (
        <form className="ficha-secao form-utilizador" onSubmit={guardar}>
          <h3>{editando === 'novo' ? 'Novo Utilizador' : `Editar: ${aEditar?.username}`}</h3>
          <div className="filtros-grelha">
            <div className="filtro">
              <label>Nome de Utilizador</label>
              <input
                value={form.username}
                onChange={(e) => setForm({ ...form, username: e.target.value })}
                disabled={editando !== 'novo'}
                required
              />
            </div>
            {editando === 'novo' && (
              <div className="filtro">
                <label>Palavra-passe</label>
                <input
                  type="password"
                  value={form.password}
                  onChange={(e) => setForm({ ...form, password: e.target.value })}
                  required
                  minLength={6}
                />
              </div>
            )}
            <div className="filtro">
              <label>Nome</label>
              <input value={form.nome} onChange={(e) => setForm({ ...form, nome: e.target.value })} required />
            </div>
            <div className="filtro">
              <label>Perfil</label>
              <select value={form.perfil} onChange={(e) => setForm({ ...form, perfil: e.target.value })}>
                {PERFIS.map((p) => <option key={p} value={p}>{p}</option>)}
              </select>
            </div>
            <div className="filtro">
              <label>Email</label>
              <input type="email" value={form.email} onChange={(e) => setForm({ ...form, email: e.target.value })} />
            </div>
          </div>
          <div className="filtros-acoes">
            <button type="submit" className="btn-primario" disabled={aGuardar}>
              {aGuardar ? 'A GUARDAR…' : 'GUARDAR'}
            </button>
            <button type="button" className="btn-secundario" onClick={cancelarEdicao} disabled={aGuardar}>
              CANCELAR
            </button>
          </div>
        </form>
      )}

      <div className="tabela-wrap">
        <table className="tabela">
          <thead>
            <tr>
              <th>Nome</th>
              <th>Utilizador</th>
              <th>Perfil</th>
              <th>Nível</th>
              <th>Email</th>
              <th>Estado</th>
              <th>Senha alterada</th>
              <th>Expira em</th>
              <th>Validade</th>
              <th>Último Acesso</th>
              <th>Ações</th>
            </tr>
          </thead>
          <tbody>
            {usuarios.map((u) => {
              const nivel = nivelDoPerfil(u.perfil);
              const diasSenha = Number(u.password_days_remaining);
              const senhaExpirada = u.password_expired === true || diasSenha <= 0;
              const classeValidade = senhaExpirada
                ? 'badge-falhou'
                : diasSenha <= 7
                  ? 'badge-em-captura'
                  : 'badge-submetido';
              return (
                <tr key={u.id} className={u.ativo !== 1 ? 'linha-inativa' : ''}>
                  <td>{u.nome || '—'}</td>
                  <td className="mono">{u.username}</td>
                  <td>{u.perfil || '—'}</td>
                  <td><span className="chip">{NOMES_NIVEL[nivel]}</span></td>
                  <td>{u.email || '—'}</td>
                  <td>
                    <span className={`badge-estado ${u.ativo === 1 ? 'badge-submetido' : 'badge-falhou'}`}>
                      {u.ativo === 1 ? 'Ativo' : 'Inativo'}
                    </span>
                  </td>
                  <td className="mono">{formatarData(u.password_changed_at)}</td>
                  <td className="mono">{formatarData(u.password_expires_at)}</td>
                  <td>
                    <span className={`badge-estado ${classeValidade}`}>
                      {senhaExpirada ? 'Expirada' : `${diasSenha} ${diasSenha === 1 ? 'dia' : 'dias'}`}
                    </span>
                  </td>
                  <td className="mono">{formatarData(u.ultimo_acesso)}</td>
                  <td className="acoes-celula">
                    <button type="button" className="btn-mini" onClick={() => iniciarEdicao(u)} disabled={editando !== null}>
                      EDITAR
                    </button>
                    <button type="button" className="btn-mini" onClick={() => alternarAtivo(u)}>
                      {u.ativo === 1 ? 'DESATIVAR' : 'ATIVAR'}
                    </button>
                    <span className="senha-inline">
                      <input
                        type="password"
                        placeholder="Nova senha"
                        value={novaSenha[u.id] || ''}
                        onChange={(e) => setNovaSenha((s) => ({ ...s, [u.id]: e.target.value }))}
                      />
                      <button type="button" className="btn-mini" onClick={() => salvarSenha(u.id)}>
                        REPOR
                      </button>
                    </span>
                  </td>
                </tr>
              );
            })}
          </tbody>
        </table>
      </div>
    </div>
  );
}
