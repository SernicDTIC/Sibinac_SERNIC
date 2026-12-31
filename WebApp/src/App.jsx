import React, { useEffect, useRef, useState } from 'react';
import sibinacLogo from './assets/sernic-logo.png';
import {
  guardarSessao,
  lerSessao,
  limparSessao,
  guardarCache,
  lerCache,
  guardarPendente,
} from './db.js';
import { getToken, setToken, login as apiLogin, logout as apiLogout, criarUsuario } from './api';
import PortalLayout from './components/PortalLayout.jsx';
import Dashboard from './pages/Dashboard.jsx';
import Pesquisa from './pages/Pesquisa.jsx';
import Ficha from './pages/Ficha.jsx';
import Fila from './pages/Fila.jsx';
import Relatorios from './pages/Relatorios.jsx';
import Administracao from './pages/Administracao.jsx';
import TabelasApoio from './pages/TabelasApoio.jsx';
import BemVindo from './pages/BemVindo.jsx';
import PainelValidadeSenhas from './pages/PainelValidadeSenhas.jsx';
import PainelGrupos from './pages/PainelGrupos.jsx';

const TEMPO_INATIVIDADE_MS = 15 * 60 * 1000; // logout automático após 15 min sem actividade
const CHAVE_INSTANCIA_DESKTOP = 'sibinac_desktop_instancia';

export default function App() {
  const instanciaDesktopRef = useRef(null);
  const handleLogoutRef = useRef(null);

  // Heartbeat: enquanto esta página estiver aberta, avisa a app desktop
  // (/desktop-api → AuthApiService) e a API central (/api → ApiServer).
  // Se o utilizador fechar o navegador antes de autenticar, os heartbeats
  // param e o desktop encerra todo o sistema.
  // Se o desktop reiniciar (novo InstanciaId), a sessão web é terminada
  // para forçar um novo login.
  useEffect(() => {
    const ping = () => {
      fetch('/api/auth/ping', { cache: 'no-store' }).catch(() => {});
      fetch('/desktop-api/api/auth/ping', { cache: 'no-store' })
        .then((r) => (r.ok ? r.json() : null))
        .then((d) => {
          if (!d || !d.instancia) return;
          instanciaDesktopRef.current = d.instancia;
          if (!getToken()) return;

          const gravada = localStorage.getItem(CHAVE_INSTANCIA_DESKTOP);
          if (!gravada) {
            localStorage.setItem(CHAVE_INSTANCIA_DESKTOP, d.instancia);
          } else if (gravada !== d.instancia) {
            handleLogoutRef.current?.();
          }
        })
        .catch(() => {});
    };
    ping();
    const intervalo = setInterval(ping, 2000);
    return () => clearInterval(intervalo);
  }, []);

  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [mostrarSenha, setMostrarSenha] = useState(false);
  const [estado, setEstado] = useState('form'); // 'form' | 'loading' | 'erro' | 'portal'
  const [mensagem, setMensagem] = useState('');
  const [utilizador, setUtilizador] = useState(null);
  const [sessaoCache, setSessaoCache] = useState(null);
  const [online, setOnline] = useState(() => (typeof navigator !== 'undefined' ? navigator.onLine : true));
  const [modulo, setModulo] = useState('dashboard');
  const [fichaAberta, setFichaAberta] = useState(null);
  const [splashAberto, setSplashAberto] = useState(false);
  const [cadastroAberto, setCadastroAberto] = useState(false);
  const [cadastroForm, setCadastroForm] = useState({
    username: '',
    password: '',
    nome: '',
    perfil: 'Operador',
    email: '',
  });
  const [cadastroConfirmacao, setCadastroConfirmacao] = useState('');
  const [cadastroErro, setCadastroErro] = useState('');
  const [cadastroGuardando, setCadastroGuardando] = useState(false);
  const [painelSenhasAberto, setPainelSenhasAberto] = useState(false);
  const [painelGruposAberto, setPainelGruposAberto] = useState(false);

  useEffect(() => {
    const aoOnline = () => setOnline(true);
    const aoOffline = () => setOnline(false);
    window.addEventListener('online', aoOnline);
    window.addEventListener('offline', aoOffline);

    let cancelado = false;
    (async () => {
      try {
        const url = new URL(window.location.href);
        const forcarLogout = url.searchParams.get('forceLogout') === '1';
        if (forcarLogout) {
          url.searchParams.delete('forceLogout');
          window.history.replaceState({}, '', url.toString());
        }

        const [sessao, preferencias] = await Promise.all([
          lerSessao().catch(() => null),
          lerCache('preferencias').catch(() => null),
        ]);
        if (cancelado) return;
        setSessaoCache(sessao);
        if (sessao?.usuario?.username) setUsername(sessao.usuario.username);
        if (preferencias?.username && !sessao?.usuario?.username) setUsername(preferencias.username);

        if (forcarLogout) {
          let falhaLogout = false;
          if (getToken()) {
            try {
              await apiLogout();
            } catch {
              falhaLogout = true;
            }
          }
          setToken(null);
          localStorage.removeItem(CHAVE_INSTANCIA_DESKTOP);
          try {
            await limparSessao();
          } catch {
            falhaLogout = true;
          }
          if (cancelado) return;
          setSessaoCache(null);
          setMensagem(falhaLogout
            ? 'A sessão local foi removida, mas não foi possível confirmar o logout no serviço. Verifique a ligação antes de autenticar.'
            : 'A sessão anterior foi terminada. Autentique-se novamente.');
          setEstado(falhaLogout ? 'erro' : 'form');
          return;
        }

        if (getToken()) {
          void apiLogout().catch(() => {});
          setToken(null);
        }

        localStorage.removeItem(CHAVE_INSTANCIA_DESKTOP);
        try {
          await limparSessao();
        } catch {
          // A sessão de autenticação também é removida do localStorage.
        }
        if (cancelado) return;
        setSessaoCache(null);
        setEstado('form');
      } catch {
        // IndexedDB indisponível: a PWA continua funcional online.
        setToken(null);
        localStorage.removeItem(CHAVE_INSTANCIA_DESKTOP);
        setEstado('form');
      }
    })();

    return () => {
      cancelado = true;
      window.removeEventListener('online', aoOnline);
      window.removeEventListener('offline', aoOffline);
    };
  }, []);

  async function handleSubmit(e) {
    e.preventDefault();
    setEstado('loading');
    setMensagem('');

    try {
      const dados = await apiLogin(username, password);
      const sessao = {
        usuario: dados.usuario,
        token: dados.token,
        autenticadoEm: Date.now(),
      };
      setToken(dados.token);
      setUtilizador(dados.usuario);
      setModulo('dashboard');
      setSplashAberto(true);
      setEstado('portal');

      try {
        await Promise.all([
          guardarSessao(sessao),
          guardarCache('ultimoAcesso', {
            username: dados.usuario?.username ?? username,
            perfil: dados.usuario?.perfil ?? '',
            em: Date.now(),
          }),
          guardarCache('preferencias', { username: dados.usuario?.username ?? username }),
        ]);
      } catch {
        // Falha de IndexedDB não deve bloquear o login.
      }

      // Associa a sessão à instância actual do desktop (detectada no heartbeat).
      if (instanciaDesktopRef.current) {
        localStorage.setItem(CHAVE_INSTANCIA_DESKTOP, instanciaDesktopRef.current);
      }
    } catch (err) {
      if (err instanceof TypeError) {
        try {
          await guardarPendente('login_offline', {
            username,
            em: Date.now(),
            online: navigator.onLine,
          });
        } catch { /* IndexedDB indisponível */ }

        setMensagem(
          online
            ? 'Não foi possível contactar o serviço de autenticação do SIBINAC. Verifique se a API central está em execução.'
            : 'Sem ligação à rede. A aplicação está instalada como PWA; ligue-se à rede local do SIBINAC para autenticar.'
        );
      } else {
        setMensagem(err.message || 'Credenciais inválidas.');
      }
      setEstado('erro');
    }
  }

  async function handleLogout() {
    try { await apiLogout(); } catch { /* sessão já pode ter expirado */ }
    try { await limparSessao(); } catch { /* IndexedDB indisponível */ }
    localStorage.removeItem(CHAVE_INSTANCIA_DESKTOP);
    setToken(null);
    setUtilizador(null);
    setModulo('dashboard');
    setSplashAberto(false);
    setFichaAberta(null);
    setPassword('');
    setEstado('form');
  }
  handleLogoutRef.current = handleLogout;

  // Logout automático por inatividade: reinicia o contador com qualquer
  // interacção do utilizador (cliques, teclas, scroll, toque).
  useEffect(() => {
    if (estado !== 'portal') return;

    let ultimo = Date.now();
    const marcar = () => { ultimo = Date.now(); };
    const eventos = ['click', 'keydown', 'mousemove', 'scroll', 'touchstart', 'touchmove'];
    eventos.forEach((ev) => window.addEventListener(ev, marcar, { passive: true }));

    const intervalo = setInterval(() => {
      if (Date.now() - ultimo >= TEMPO_INATIVIDADE_MS) {
        Promise.resolve(handleLogoutRef.current?.()).finally(() => {
          setMensagem('Sessão terminada por inatividade.');
          setEstado('erro');
        });
      }
    }, 30000);

    return () => {
      clearInterval(intervalo);
      eventos.forEach((ev) => window.removeEventListener(ev, marcar));
    };
  }, [estado]);

  function handleCancelar() {
    setUsername('');
    setPassword('');
    setMensagem('');
    setMostrarSenha(false);
    setEstado('form');
  }

  function selecionarModulo(id) {
    setModulo(id);
    setFichaAberta(null);
  }

  useEffect(() => {
    if (estado !== 'portal' || !splashAberto) return undefined;
    const temporizador = setTimeout(() => setSplashAberto(false), 2000);
    return () => clearTimeout(temporizador);
  }, [estado, splashAberto]);

  function abrirCadastroUtilizador() {
    setCadastroForm({ username: '', password: '', nome: '', perfil: 'Operador', email: '' });
    setCadastroConfirmacao('');
    setCadastroErro('');
    setCadastroAberto(true);
  }

  function abrirPainelSenhas() {
    setPainelSenhasAberto(true);
  }

  function fecharPainelSenhas() {
    setPainelSenhasAberto(false);
  }

  function abrirPainelGrupos() {
    setPainelGruposAberto(true);
  }

  function fecharPainelGrupos() {
    setPainelGruposAberto(false);
  }

  function fecharCadastroUtilizador() {
    if (cadastroGuardando) return;
    setCadastroErro('');
    setCadastroAberto(false);
  }

  async function guardarCadastroUtilizador(e) {
    e.preventDefault();
    if (cadastroForm.password !== cadastroConfirmacao) {
      setCadastroErro('A confirmação da palavra-passe não corresponde.');
      return;
    }

    setCadastroGuardando(true);
    setCadastroErro('');
    try {
      await criarUsuario(cadastroForm);
      setCadastroConfirmacao('');
      setCadastroAberto(false);
    } catch (err) {
      setCadastroErro(err.message || 'Falha ao cadastrar utilizador.');
    } finally {
      setCadastroGuardando(false);
    }
  }

  useEffect(() => {
    if (!cadastroAberto) return undefined;
    function fecharComEscape(event) {
      if (event.key === 'Escape') fecharCadastroUtilizador();
    }
    document.addEventListener('keydown', fecharComEscape);
    return () => document.removeEventListener('keydown', fecharComEscape);
  }, [cadastroAberto, cadastroGuardando]);

  if (estado === 'portal') {
    return (
      <>
        <header className="topo">
          <span className="sistema">SIBINAC — SISTEMA BIOMÉTRICO NACIONAL CRIMINAL</span>
          <span className="modo">PORTAL WEB DE CONSULTA E GESTÃO</span>
        </header>
        <PortalLayout
          utilizador={utilizador}
          moduloAtivo={fichaAberta ? 'pesquisa' : modulo}
          onSelecionarModulo={selecionarModulo}
          onSair={handleLogout}
          onCadastrarUsuario={abrirCadastroUtilizador}
          onAbrirPainelSenhas={abrirPainelSenhas}
          onAbrirPainelGrupos={abrirPainelGrupos}
          modalAtivo={cadastroAberto || painelSenhasAberto || painelGruposAberto}
        >
          {fichaAberta ? (
            <Ficha numeroRegisto={fichaAberta} onVoltar={() => setFichaAberta(null)} />
          ) : modulo === 'pesquisa' ? (
            <Pesquisa onAbrirFicha={setFichaAberta} />
          ) : modulo === 'fila' ? (
            <Fila onAbrirFicha={setFichaAberta} />
          ) : modulo === 'relatorios' ? (
            <Relatorios />
          ) : modulo === 'admin' ? (
            <Administracao />
          ) : modulo === 'tabelas' ? (
            <TabelasApoio />
          ) : (
            <Dashboard onAbrirFicha={setFichaAberta} />
          )}
        </PortalLayout>
        {splashAberto && (
          <div className="welcome-splash-overlay">
            <BemVindo utilizador={utilizador} />
          </div>
        )}
        {cadastroAberto && (
          <div className="modal-cadastro-overlay" role="presentation" onMouseDown={(e) => {
            if (e.target === e.currentTarget) fecharCadastroUtilizador();
          }}>
            <section
              className="modal-cadastro"
              role="dialog"
              aria-modal="true"
              aria-labelledby="titulo-cadastro-utilizador"
            >
              <div className="modal-cadastro-cabecalho">
                <div>
                  <span className="modal-cadastro-etiqueta">ADMINISTRAÇÃO</span>
                  <h2 id="titulo-cadastro-utilizador">Cadastrar Utilizador</h2>
                </div>
                <button
                  type="button"
                  className="modal-cadastro-fechar"
                  onClick={fecharCadastroUtilizador}
                  aria-label="Fechar cadastro"
                  disabled={cadastroGuardando}
                >
                  ×
                </button>
              </div>
              <form className="modal-cadastro-formulario" onSubmit={guardarCadastroUtilizador}>
                {cadastroErro && <div className="erro modal-cadastro-erro">{cadastroErro}</div>}
                <div className="modal-cadastro-grelha">
                  <label className="modal-cadastro-campo">
                    <span>Nome de utilizador</span>
                    <input
                      value={cadastroForm.username}
                      onChange={(e) => setCadastroForm({ ...cadastroForm, username: e.target.value })}
                      autoComplete="username"
                      required
                      autoFocus
                    />
                  </label>
                  <label className="modal-cadastro-campo">
                    <span>Palavra-passe</span>
                    <input
                      type="password"
                      value={cadastroForm.password}
                      onChange={(e) => setCadastroForm({ ...cadastroForm, password: e.target.value })}
                      autoComplete="new-password"
                      minLength={6}
                      required
                    />
                  </label>
                  <label className="modal-cadastro-campo">
                    <span>Confirmar palavra-passe</span>
                    <input
                      type="password"
                      value={cadastroConfirmacao}
                      onChange={(e) => setCadastroConfirmacao(e.target.value)}
                      autoComplete="new-password"
                      minLength={6}
                      required
                    />
                  </label>
                  <label className="modal-cadastro-campo">
                    <span>Nome completo</span>
                    <input
                      value={cadastroForm.nome}
                      onChange={(e) => setCadastroForm({ ...cadastroForm, nome: e.target.value })}
                      required
                    />
                  </label>
                  <label className="modal-cadastro-campo">
                    <span>Perfil</span>
                    <select
                      value={cadastroForm.perfil}
                      onChange={(e) => setCadastroForm({ ...cadastroForm, perfil: e.target.value })}
                    >
                      <option value="SuperAdmin">SuperAdmin</option>
                      <option value="Administrador">Administrador</option>
                      <option value="Expert">Expert</option>
                      <option value="Operador">Operador</option>
                      <option value="Consulta">Consulta</option>
                    </select>
                  </label>
                  <label className="modal-cadastro-campo modal-cadastro-campo-largo">
                    <span>Email</span>
                    <input
                      type="email"
                      value={cadastroForm.email}
                      onChange={(e) => setCadastroForm({ ...cadastroForm, email: e.target.value })}
                    />
                  </label>
                </div>
                <div className="modal-cadastro-acoes">
                  <button
                    type="button"
                    className="btn-secundario"
                    onClick={fecharCadastroUtilizador}
                    disabled={cadastroGuardando}
                  >
                    Cancelar
                  </button>
                  <button type="submit" className="btn-primario" disabled={cadastroGuardando}>
                    {cadastroGuardando ? 'A GUARDAR…' : 'Cadastrar'}
                  </button>
                </div>
              </form>
            </section>
          </div>
        )}
        {painelSenhasAberto && (
          <div
            className="modal-senhas-overlay"
            role="presentation"
            onMouseDown={(e) => {
              if (e.target === e.currentTarget) fecharPainelSenhas();
            }}
          >
            <PainelValidadeSenhas onFechar={fecharPainelSenhas} />
          </div>
        )}
        {painelGruposAberto && (
          <div className="modal-grupos-overlay" role="presentation">
            <PainelGrupos onFechar={fecharPainelGrupos} />
          </div>
        )}
      </>
    );
  }

  return (
    <div className="pagina">
      <div className="cartao">
        <div className="cartao-cabecalho">
          <div className="emblema">
            <img src={sibinacLogo} alt="SIBINAC" />
          </div>
          <p className="portal-texto">PORTAL WEB</p>
          <h1 className="marca">SIBINAC</h1>
          <p className="instituicao"></p>
        </div>

          {!online && <div className="aviso-offline">Sem ligação à rede. O sistema continua carregados; a autenticação exige ligação local ao SIBINAC.</div>}
          {sessaoCache && online && <div className="aviso-offline">Sessão em cache detectada no IndexedDB deste dispositivo.</div>}

          <form onSubmit={handleSubmit} className="formulario">
            <label className="campo">
              <span className="campo-label">Nome de utilizador</span>
              <span className="input-shell">
                <input
                  type="text"
                  autoComplete="username"
                  placeholder="Introduza o utilizador"
                  value={username}
                  onChange={(e) => setUsername(e.target.value)}
                  required
                  disabled={estado === 'loading'}
                />
              </span>
            </label>

            <label className="campo">
              <span className="campo-label">Palavra-passe</span>
              <span className="input-shell">
                <input
                  type={mostrarSenha ? 'text' : 'password'}
                  autoComplete="current-password"
                  placeholder="Introduza a palavra-passe"
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  required
                  disabled={estado === 'loading'}
                />
                <button
                  type="button"
                  className="btn-olho"
                  onClick={() => setMostrarSenha((v) => !v)}
                  aria-label={mostrarSenha ? 'Ocultar palavra-passe' : 'Mostrar palavra-passe'}
                  disabled={estado === 'loading'}
                >
                  {mostrarSenha ? (
                    <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
                      <path d="M17.94 17.94A10.07 10.07 0 0 1 12 20c-7 0-11-8-11-8a18.45 18.45 0 0 1 5.06-5.94" />
                      <path d="M9.9 4.24A9.12 9.12 0 0 1 12 4c7 0 11 8 11 8a18.5 18.5 0 0 1-2.16 3.19" />
                      <path d="M14.12 14.12a3 3 0 1 1-4.24-4.24" />
                      <line x1="1" y1="1" x2="23" y2="23" />
                    </svg>
                  ) : (
                    <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
                      <path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z" />
                      <circle cx="12" cy="12" r="3" />
                    </svg>
                  )}
                </button>
              </span>
            </label>

            {estado === 'erro' && <div className="erro">{mensagem}</div>}

            <div className="acoes">
              <button type="submit" className="btn-primario" disabled={estado === 'loading'}>
                {estado === 'loading' ? 'A AUTENTICAR…' : 'ENTRAR'}
              </button>
              <button
                type="button"
                className="btn-secundario"
                onClick={handleCancelar}
                disabled={estado === 'loading'}
              >
                CANCELAR
              </button>
            </div>
          </form>

          <footer className="rodape">
            © 2026 SERNIC. Todos os direitos reservados. Uso Restrito.
          </footer>
        </div>
      </div>
  );
}
