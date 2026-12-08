import React, { useCallback, useEffect, useState } from 'react';
import { filaOperacional, atualizarEstadoFila } from '../api';
import { EstadoBadge, formatarData } from './Pesquisa';

const ESTADOS = ['Em Captura', 'Segmentado', 'Aguarda Pesquisa/ULF', 'Submetido', 'Falhou'];

export default function Fila({ onAbrirFicha }) {
  const [dados, setDados] = useState(null);
  const [loading, setLoading] = useState(true);
  const [erro, setErro] = useState('');
  const [atualizando, setAtualizando] = useState(null);
  const [aviso, setAviso] = useState('');

  const carregar = useCallback(() => {
    setLoading(true);
    setErro('');
    filaOperacional()
      .then((d) => setDados(d.fila))
      .catch((e) => setErro(e.message || 'Falha ao carregar a fila operacional.'))
      .finally(() => setLoading(false));
  }, []);

  useEffect(() => { carregar(); }, [carregar]);

  async function mudarEstado(numeroRegisto, estado) {
    setAtualizando(numeroRegisto);
    setAviso('');
    try {
      await atualizarEstadoFila(numeroRegisto, estado);
      setAviso(`Registo ${numeroRegisto} atualizado para "${estado}".`);
      carregar();
    } catch (e) {
      setErro(e.message || 'Falha ao atualizar o estado.');
    } finally {
      setAtualizando(null);
    }
  }

  if (loading) return <div className="vazio">A carregar fila operacional…</div>;

  const registos = dados?.registos || [];
  const ocorrencias = dados?.ocorrencias || [];
  const porEstado = dados?.porEstado || [];

  return (
    <div className="fila">
      {erro && <div className="erro">{erro}</div>}
      {aviso && <div className="sucesso-msg">{aviso}</div>}

      <div className="fila-resumo">
        {porEstado.length === 0 ? (
          <span className="vazio-inline">Fila de boletins vazia — tudo submetido.</span>
        ) : (
          porEstado.map((e) => (
            <span key={e.estado} className="chip">
              {e.estado}: <strong className="mono">{e.total}</strong>
            </span>
          ))
        )}
      </div>

      <section className="ficha-secao">
        <h3>Boletins por Tratar ({registos.length})</h3>
        {registos.length === 0 ? (
          <div className="vazio-inline">Não existem boletins pendentes.</div>
        ) : (
          <div className="tabela-wrap">
            <table className="tabela">
              <thead>
                <tr>
                  <th>Nº Registo</th>
                  <th>Nome / Alcunha</th>
                  <th>Tipo</th>
                  <th>Estado Atual</th>
                  <th>Novo Estado</th>
                  <th>Capturado em</th>
                  <th>Operador</th>
                </tr>
              </thead>
              <tbody>
                {registos.map((r) => (
                  <tr key={r.numero_registo} onClick={() => onAbrirFicha?.(r.numero_registo)}>
                    <td className="mono">{r.numero_registo}</td>
                    <td>
                      {r.nome_completo || '—'}
                      {r.alcunha && <span className="alcunha"> ({r.alcunha})</span>}
                      {r.procurado === 'Sim' && <span className="badge-procurado">PROCURADO</span>}
                    </td>
                    <td>{r.tipo_registo || '—'}</td>
                    <td><EstadoBadge estado={r.estado} /></td>
                    <td onClick={(e) => e.stopPropagation()}>
                      <select
                        className="select-estado"
                        value={r.estado}
                        disabled={atualizando === r.numero_registo}
                        onChange={(e) => mudarEstado(r.numero_registo, e.target.value)}
                      >
                        {ESTADOS.map((s) => <option key={s} value={s}>{s}</option>)}
                      </select>
                    </td>
                    <td className="mono">{formatarData(r.capturado_em)}</td>
                    <td>{r.operador || '—'}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </section>

      <section className="ficha-secao">
        <h3>Ocorrências Pendentes ({ocorrencias.length})</h3>
        {ocorrencias.length === 0 ? (
          <div className="vazio-inline">Não existem ocorrências por tratar.</div>
        ) : (
          <div className="tabela-wrap">
            <table className="tabela">
              <thead>
                <tr>
                  <th>ID</th>
                  <th>Tipo</th>
                  <th>Título</th>
                  <th>Registo</th>
                  <th>Unidade</th>
                  <th>Prioridade</th>
                  <th>Estado</th>
                  <th>Recebida em</th>
                  <th>Enviada por</th>
                </tr>
              </thead>
              <tbody>
                {ocorrencias.map((o) => (
                  <tr key={o.id}>
                    <td className="mono">{o.id}</td>
                    <td>{o.tipo || '—'}</td>
                    <td>{o.titulo || '—'}</td>
                    <td className="mono">{o.numero_registo || '—'}</td>
                    <td>{o.unidade || '—'}</td>
                    <td><span className={`badge-prioridade prio-${(o.prioridade || 'normal').toLowerCase()}`}>{o.prioridade || 'Normal'}</span></td>
                    <td><EstadoBadge estado={o.status} /></td>
                    <td className="mono">{formatarData(o.recebido_em)}</td>
                    <td>{o.username || '—'}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </section>
    </div>
  );
}
