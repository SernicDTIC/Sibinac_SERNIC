const TOKEN_KEY = 'sibinac_token';

export function getToken() {
  return localStorage.getItem(TOKEN_KEY);
}

export function setToken(token) {
  if (token) localStorage.setItem(TOKEN_KEY, token);
  else localStorage.removeItem(TOKEN_KEY);
}

export async function api(path, { method = 'GET', body } = {}) {
  const headers = {};
  const token = getToken();
  if (token) headers['Authorization'] = 'Bearer ' + token;
  if (body !== undefined) headers['Content-Type'] = 'application/json';

  const res = await fetch(path, {
    method,
    headers,
    body: body !== undefined ? JSON.stringify(body) : undefined,
  });

  if (res.status === 401) setToken(null);

  const data = await res.json().catch(() => ({ success: false, erro: 'Resposta inválida do servidor.' }));
  if (!res.ok) {
    const err = new Error(data.erro || `Erro ${res.status}`);
    err.status = res.status;
    err.data = data;
    throw err;
  }
  return data;
}

export function login(username, password) {
  return api('/api/auth/login', { method: 'POST', body: { username, password } });
}

export function me() {
  return api('/api/auth/me');
}

export function logout() {
  return api('/api/auth/logout', { method: 'POST' });
}

export function pesquisarRegistos(filtros) {
  const params = new URLSearchParams();
  Object.entries(filtros).forEach(([k, v]) => {
    if (v !== '' && v != null) params.set(k, v);
  });
  params.set('limite', filtros.limite || 50);
  params.set('offset', filtros.offset || 0);
  return api('/api/registos/pesquisa?' + params.toString());
}

export function opcoesRegistos() {
  return api('/api/registos/tipos');
}

export function detalheRegisto(numeroRegisto) {
  return api('/api/registos/' + encodeURIComponent(numeroRegisto));
}

// URL direta para <img> — o endpoint aceita o token via query string.
export function imagemUrl(numeroRegisto, slot) {
  const token = getToken();
  return `/api/imagens/${encodeURIComponent(numeroRegisto)}/${encodeURIComponent(slot)}?token=${encodeURIComponent(token || '')}`;
}

// Dashboard
export function dashboard() {
  return api('/api/dashboard');
}

// Fila operacional
export function filaOperacional() {
  return api('/api/fila');
}

export function atualizarEstadoFila(numeroRegisto, estado) {
  return api('/api/fila/' + encodeURIComponent(numeroRegisto) + '/estado', {
    method: 'POST',
    body: { estado },
  });
}

// Relatórios
export function relatorios(filtros = {}) {
  const params = new URLSearchParams();
  Object.entries(filtros).forEach(([k, v]) => {
    if (v !== '' && v != null) params.set(k, v);
  });
  return api('/api/relatorios/resumo?' + params.toString());
}

export function exportarRelatorioCsv(filtros = {}) {
  const params = new URLSearchParams();
  Object.entries(filtros).forEach(([k, v]) => {
    if (v !== '' && v != null) params.set(k, v);
  });
  return api('/api/relatorios/exportar?' + params.toString());
}

// Administração de utilizadores
export function listarUsuarios() {
  return api('/api/admin/usuarios');
}

export function criarUsuario(dados) {
  return api('/api/admin/usuarios', { method: 'POST', body: dados });
}

export function atualizarUsuario(id, dados) {
  return api('/api/admin/usuarios/' + id, { method: 'PUT', body: dados });
}

export function reporSenhaUsuario(id, password) {
  return api('/api/admin/usuarios/' + id + '/senha', { method: 'POST', body: { password } });
}

// Administração de grupos e permissões
export function listarGrupos() {
  return api('/api/admin/grupos');
}

export function listarPermissoes() {
  return api('/api/admin/permissoes');
}

export function criarGrupo(dados) {
  return api('/api/admin/grupos', { method: 'POST', body: dados });
}

// Tabelas de apoio
export function tabelasApoio() {
  return api('/api/tabelas');
}

export function consultarTabela(tabela, limite = 50, offset = 0) {
  return api('/api/tabelas/' + encodeURIComponent(tabela) + '?limite=' + limite + '&offset=' + offset);
}

// Perfil do próprio utilizador
export function obterPerfil() {
  return api('/api/perfil');
}

export function atualizarPerfil(dados) {
  return api('/api/perfil', { method: 'PUT', body: dados });
}

export function trocarSenha(passwordAtual, passwordNova) {
  return api('/api/perfil/senha', { method: 'POST', body: { passwordAtual, passwordNova } });
}

export function atividadePerfil(limite = 30) {
  return api('/api/perfil/atividade?limite=' + limite);
}
