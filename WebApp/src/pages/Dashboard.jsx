import React, { useEffect, useState } from 'react';
import { dashboard } from '../api';
import { EstadoBadge, formatarData } from './Pesquisa';

function CartaoKpi({ titulo, valor, destaque }) {
  return (
    <div className={`kpi ${destaque ? 'kpi-destaque' : ''}`}>
      <span className="kpi-valor">{valor ?? '—'}</span>
      <span className="kpi-titulo">{titulo}</span>
    </div>
  );
}

function Secao({ titulo, children, extra }) {
  return (
    <section className="ficha-secao">
      <div className="secao-cabecalho">
        <h3>{titulo}</h3>
        {extra}
      </div>
      {children}
    </section>
  );
}

const CORES_ESTADO = {
  'Em Captura': '#d97706',
  'Segmentado': '#2563EB',
  'Aguarda Pesquisa/ULF': '#7c3aed',
  'Submetido': '#16a34a',
  'Falhou': '#dc2626',
};

export default function Dashboard({ onAbrirFicha }) {
  const [dados, setDados] = useState(null);
  const [erro, setErro] = useState('');
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    dashboard()
      .then((d) => setDados(d.dashboard))
      .catch((e) => setErro(e.message || 'Falha ao carregar o dashboard.'))
      .finally(() => setLoading(false));
  }, []);

  if (loading) return <div className="vazio">A carregar dashboard…</div>;
  if (erro) return <div className="erro">{erro}</div>;
  if (!dados) return null;

  const { totais, porEstado = [], porTipo = [], capturasPorDia = [], ultimosRegistos = [], alertas = [], atividade = [] } = dados;

  // Série diária: preenche os últimos 14 dias com zero.
  const dias = [];
  for (let i = 13; i >= 0; i--) {
    const d = new Date(Date.now() - i * 86400000);
    dias.push(d.toISOString().slice(0, 10));
  }
  const mapaDias = Object.fromEntries(capturasPorDia.map((r) => [String(r.dia).slice(0, 10), Number(r.total)]));
  const serie = dias.map((dia) => ({ dia, total: mapaDias[dia] || 0 }));
  const maxDia = Math.max(1, ...serie.map((s) => s.total));
  const maxEstado = Math.max(1, ...porEstado.map((e) => Number(e.total)));

  return (
    <div className="dashboard">
      <div className="kpis">
        <CartaoKpi titulo="Total de Registos" valor={totais?.registos} destaque />
        <CartaoKpi titulo="Capturados Hoje" valor={totais?.hoje} />
        <CartaoKpi titulo="Últimos 7 Dias" valor={totais?.ultimos7dias} />
        <CartaoKpi titulo="Em Captura" valor={totais?.emCaptura} />
        <CartaoKpi titulo="Submetidos" valor={totais?.submetidos} />
        <CartaoKpi titulo="Falhados" valor={totais?.falhados} />
        <CartaoKpi titulo="Procurados" valor={totais?.procurados} />
        <CartaoKpi titulo="Ocorrências Pendentes" valor={totais?.ocorrenciasPendentes} />
        <CartaoKpi titulo="Utilizadores Ativos" valor={totais?.utilizadoresAtivos} />
      </div>

      <div className="dashboard-grelha">
        <Secao titulo="Registos por Estado">
          {porEstado.length === 0 ? (
            <div className="vazio-inline">Sem dados.</div>
          ) : (
            <div className="barras-lista">
              {porEstado.map((e) => (
                <div key={e.estado} className="barra-linha">
                  <span className="barra-rotulo">{e.estado}</span>
                  <div className="barra-trilho">
                    <div
                      className="barra-fill"
                      style={{
                        width: `${(Number(e.total) / maxEstado) * 100}%`,
                        background: CORES_ESTADO[e.estado] || '#2563EB',
                      }}
                    />
                  </div>
                  <span className="barra-valor mono">{e.total}</span>
                </div>
              ))}
            </div>
          )}
        </Secao>

        <Secao titulo="Capturas — Últimos 14 Dias">
          <div className="grafico-colunas">
            {serie.map((s) => (
              <div key={s.dia} className="coluna" title={`${s.dia}: ${s.total} registo(s)`}>
                <div
                  className="coluna-fill"
                  style={{ height: `${Math.max(2, (s.total / maxDia) * 100)}%` }}
                />
                <span className="coluna-valor mono">{s.total || ''}</span>
              </div>
            ))}
          </div>
          <div className="grafico-eixo">
            <span>{serie[0]?.dia?.slice(5)}</span>
            <span>{serie[serie.length - 1]?.dia?.slice(5)}</span>
          </div>
        </Secao>
      </div>

      <div className="dashboard-grelha">
        <Secao titulo="Últimos Registos">
          {ultimosRegistos.length === 0 ? (
            <div className="vazio-inline">Sem registos.</div>
          ) : (
            <div className="tabela-wrap">
              <table className="tabela">
                <thead>
                  <tr><th>Nº Registo</th><th>Nome</th><th>Tipo</th><th>Estado</th><th>Capturado</th></tr>
                </thead>
                <tbody>
                  {ultimosRegistos.map((r) => (
                    <tr key={r.numero_registo} onClick={() => onAbrirFicha?.(r.numero_registo)}>
                      <td className="mono">{r.numero_registo}</td>
                      <td>
                        {r.nome_completo || '—'}
                        {r.alcunha && <span className="alcunha"> ({r.alcunha})</span>}
                        {r.procurado === 'Sim' && <span className="badge-procurado">PROCURADO</span>}
                      </td>
                      <td>{r.tipo_registo || '—'}</td>
                      <td><EstadoBadge estado={r.estado} /></td>
                      <td className="mono">{formatarData(r.capturado_em)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </Secao>

        <div>
          <Secao titulo="Alertas Operacionais">
            {alertas.length === 0 ? (
              <div className="vazio-inline">Sem alertas no momento.</div>
            ) : (
              <ul className="alertas-lista">
                {alertas.map((a, i) => (
                  <li key={i} className={`alerta-item alerta-${(a.severidade || '').toLowerCase()}`}>
                    <span className="alerta-titulo">{a.titulo}</span>
                    <span className="alerta-sub">
                      {a.tipo_alerta === 'INDIVIDUO_PROCURADO' ? 'Indivíduo procurado' : 'Ocorrência prioritária'}
                      {a.subtitulo ? ` • ${a.subtitulo}` : ''} • {formatarData(a.criado_em)}
                    </span>
                  </li>
                ))}
              </ul>
            )}
          </Secao>

          <Secao titulo="Tipos de Registo (Top 10)">
            {porTipo.length === 0 ? (
              <div className="vazio-inline">Sem dados.</div>
            ) : (
              <ul className="top-lista">
                {porTipo.map((t) => (
                  <li key={t.tipo}>
                    <span>{t.tipo}</span>
                    <strong className="mono">{t.total}</strong>
                  </li>
                ))}
              </ul>
            )}
          </Secao>
        </div>
      </div>

      <Secao titulo="Atividade Recente">
        {atividade.length === 0 ? (
          <div className="vazio-inline">Sem atividade registada.</div>
        ) : (
          <ul className="atividade-lista">
            {atividade.map((a, i) => (
              <li key={i}>
                <span className="mono atividade-data">{formatarData(a.criado_em)}</span>
                <span className="atividade-usuario">{a.username || '—'}</span>
                <span className="atividade-acao">{a.acao}</span>
                {a.detalhe && <span className="atividade-detalhe">{a.detalhe}</span>}
              </li>
            ))}
          </ul>
        )}
      </Secao>
    </div>
  );
}
