import React, { useEffect, useState } from 'react';
import { pesquisarRegistos, opcoesRegistos } from '../api';

const ESTADOS = ['Em Captura', 'Segmentado', 'Aguarda Pesquisa/ULF', 'Submetido', 'Falhou'];

const FILTROS_VAZIOS = {
  numeroRegisto: '', numeroBI: '', nome: '', numeroAuto: '',
  numeroProcesso: '', tipoRegisto: '', infracao: '', estado: '',
};

export default function Pesquisa({ onAbrirFicha }) {
  const [filtros, setFiltros] = useState(FILTROS_VAZIOS);
  const [opcoes, setOpcoes] = useState({ tipos: [], infracoes: [] });
  const [resultado, setResultado] = useState(null);
  const [loading, setLoading] = useState(false);
  const [erro, setErro] = useState('');
  const [pagina, setPagina] = useState(0);
  const LIMITE = 25;

  useEffect(() => {
    opcoesRegistos()
      .then((d) => setOpcoes({ tipos: d.tipos || [], infracoes: d.infracoes || [] }))
      .catch(() => {});
  }, []);

  function atualizar(campo, valor) {
    setFiltros((f) => ({ ...f, [campo]: valor }));
  }

  async function pesquisar(novaPagina = 0) {
    setLoading(true);
    setErro('');
    try {
      const dados = await pesquisarRegistos({ ...filtros, limite: LIMITE, offset: novaPagina * LIMITE });
      setResultado(dados);
      setPagina(novaPagina);
    } catch (e) {
      setErro(e.message || 'Falha na pesquisa.');
      setResultado(null);
    } finally {
      setLoading(false);
    }
  }

  function handleSubmit(e) {
    e.preventDefault();
    pesquisar(0);
  }

  const totalPaginas = resultado ? Math.max(1, Math.ceil(resultado.total / LIMITE)) : 1;

  return (
    <div className="pesquisa">
      <form className="filtros" onSubmit={handleSubmit}>
        <div className="filtros-grelha">
          <div className="filtro">
            <label>Nº de Registo / ID</label>
            <input value={filtros.numeroRegisto} onChange={(e) => atualizar('numeroRegisto', e.target.value)} placeholder="Ex.: 2026-0001" />
          </div>
          <div className="filtro">
            <label>Nº de BI</label>
            <input value={filtros.numeroBI} onChange={(e) => atualizar('numeroBI', e.target.value)} placeholder="Documento de identificação" />
          </div>
          <div className="filtro">
            <label>Nome / Alcunha</label>
            <input value={filtros.nome} onChange={(e) => atualizar('nome', e.target.value)} placeholder="Nome completo ou alcunha" />
          </div>
          <div className="filtro">
            <label>Nº Auto / Processo</label>
            <input value={filtros.numeroAuto} onChange={(e) => atualizar('numeroAuto', e.target.value)} placeholder="Auto" />
          </div>
          <div className="filtro">
            <label>Processo</label>
            <input value={filtros.numeroProcesso} onChange={(e) => atualizar('numeroProcesso', e.target.value)} placeholder="Nº de processo" />
          </div>
          <div className="filtro">
            <label>Tipo de Registo</label>
            <select value={filtros.tipoRegisto} onChange={(e) => atualizar('tipoRegisto', e.target.value)}>
              <option value="">Todos</option>
              {opcoes.tipos.map((t) => <option key={t} value={t}>{t}</option>)}
            </select>
          </div>
          <div className="filtro">
            <label>Infração / Ocorrência</label>
            <input list="lista-infracoes" value={filtros.infracao} onChange={(e) => atualizar('infracao', e.target.value)} placeholder="Texto da infração" />
            <datalist id="lista-infracoes">
              {opcoes.infracoes.map((i) => <option key={i} value={i} />)}
            </datalist>
          </div>
          <div className="filtro">
            <label>Estado</label>
            <select value={filtros.estado} onChange={(e) => atualizar('estado', e.target.value)}>
              <option value="">Todos</option>
              {ESTADOS.map((s) => <option key={s} value={s}>{s}</option>)}
            </select>
          </div>
        </div>

        <div className="filtros-acoes">
          <button type="submit" className="btn-primario" disabled={loading}>
            {loading ? 'A PESQUISAR…' : 'PESQUISAR'}
          </button>
          <button
            type="button"
            className="btn-secundario"
            onClick={() => { setFiltros(FILTROS_VAZIOS); setResultado(null); setErro(''); }}
          >
            LIMPAR
          </button>
        </div>
      </form>

      {erro && <div className="erro">{erro}</div>}

      {resultado && (
        <div className="resultados">
          <div className="resultados-info">
            <strong>{resultado.total}</strong> registo(s) encontrado(s)
            {resultado.total > LIMITE && ` — página ${pagina + 1} de ${totalPaginas}`}
          </div>

          {resultado.itens.length === 0 ? (
            <div className="vazio">Nenhum registo corresponde aos critérios indicados.</div>
          ) : (
            <div className="tabela-wrap">
              <table className="tabela">
                <thead>
                  <tr>
                    <th>Nº Registo</th>
                    <th>Nome / Alcunha</th>
                    <th>BI</th>
                    <th>Tipo</th>
                    <th>Proc.</th>
                    <th>Estado</th>
                    <th>Capturado em</th>
                    <th>Operador</th>
                  </tr>
                </thead>
                <tbody>
                  {resultado.itens.map((r) => (
                    <tr key={r.numero_registo} onClick={() => onAbrirFicha(r.numero_registo)}>
                      <td className="mono">{r.numero_registo}</td>
                      <td>
                        {r.nome_completo || '—'}
                        {r.alcunha && <span className="alcunha"> ({r.alcunha})</span>}
                        {r.procurado === 'Sim' && <span className="badge-procurado">PROCURADO</span>}
                      </td>
                      <td className="mono">{r.numero_bi || '—'}</td>
                      <td>{r.tipo_registo || '—'}</td>
                      <td className="mono">{r.numero_processo || '—'}</td>
                      <td><EstadoBadge estado={r.estado} /></td>
                      <td className="mono">{formatarData(r.capturado_em)}</td>
                      <td>{r.operador || '—'}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}

          {resultado.total > LIMITE && (
            <div className="paginacao">
              <button className="btn-secundario" disabled={pagina === 0} onClick={() => pesquisar(pagina - 1)}>ANTERIOR</button>
              <span>Página {pagina + 1} / {totalPaginas}</span>
              <button className="btn-secundario" disabled={pagina + 1 >= totalPaginas} onClick={() => pesquisar(pagina + 1)}>SEGUINTE</button>
            </div>
          )}
        </div>
      )}
    </div>
  );
}

export function EstadoBadge({ estado }) {
  const classe = (estado || '').toLowerCase().replace(/[^a-z]+/g, '-');
  return <span className={`badge-estado badge-${classe}`}>{estado || '—'}</span>;
}

export function formatarData(valor) {
  if (!valor) return '—';
  const s = String(valor);
  return s.length >= 16 ? s.slice(0, 16).replace('T', ' ') : s;
}
