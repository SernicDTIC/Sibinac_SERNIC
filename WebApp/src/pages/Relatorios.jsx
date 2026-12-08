import React, { useEffect, useState } from 'react';
import { relatorios, exportarRelatorioCsv, opcoesRegistos } from '../api';
import { formatarData } from './Pesquisa';

const ESTADOS = ['Em Captura', 'Segmentado', 'Aguarda Pesquisa/ULF', 'Submetido', 'Falhou'];

const FILTROS_VAZIOS = { de: '', ate: '', tipoRegisto: '', estado: '' };

function TabelaAgregado({ titulo, linhas, rotulo }) {
  const max = Math.max(1, ...linhas.map((l) => Number(l.total)));
  return (
    <section className="ficha-secao">
      <h3>{titulo}</h3>
      {linhas.length === 0 ? (
        <div className="vazio-inline">Sem dados para os filtros indicados.</div>
      ) : (
        <div className="tabela-wrap">
          <table className="tabela">
            <thead>
              <tr><th>{rotulo}</th><th>Total</th><th style={{ width: '40%' }}>Distribuição</th></tr>
            </thead>
            <tbody>
              {linhas.map((l) => (
                <tr key={l.rotulo}>
                  <td>{l.rotulo}</td>
                  <td className="mono"><strong>{l.total}</strong></td>
                  <td>
                    <div className="barra-trilho barra-trilho-sm">
                      <div className="barra-fill" style={{ width: `${(Number(l.total) / max) * 100}%` }} />
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </section>
  );
}

export default function Relatorios() {
  const [filtros, setFiltros] = useState(FILTROS_VAZIOS);
  const [opcoes, setOpcoes] = useState({ tipos: [] });
  const [dados, setDados] = useState(null);
  const [loading, setLoading] = useState(false);
  const [exportando, setExportando] = useState(false);
  const [erro, setErro] = useState('');
  const [aviso, setAviso] = useState('');

  useEffect(() => {
    opcoesRegistos()
      .then((d) => setOpcoes({ tipos: d.tipos || [] }))
      .catch(() => {});
  }, []);

  async function gerar(e) {
    e?.preventDefault();
    setLoading(true);
    setErro('');
    setAviso('');
    try {
      const d = await relatorios(filtros);
      setDados(d.relatorio);
    } catch (err) {
      setErro(err.message || 'Falha ao gerar o relatório.');
      setDados(null);
    } finally {
      setLoading(false);
    }
  }

  async function exportarCsv() {
    setExportando(true);
    setErro('');
    setAviso('');
    try {
      const d = await exportarRelatorioCsv(filtros);
      const blob = new Blob(['﻿' + d.csv], { type: 'text/csv;charset=utf-8' });
      const url = URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = d.nome || 'sibinac-relatorio.csv';
      a.click();
      URL.revokeObjectURL(url);
      setAviso('Exportação CSV concluída.');
    } catch (err) {
      setErro(err.message || 'Falha ao exportar o relatório.');
    } finally {
      setExportando(false);
    }
  }

  const { total = 0, procurados = 0, porDia = [], porTipo = [], porEstado = [], porOperador = [] } = dados || {};

  return (
    <div className="relatorios">
      <form className="filtros" onSubmit={gerar}>
        <div className="filtros-grelha">
          <div className="filtro">
            <label>De</label>
            <input type="date" value={filtros.de} onChange={(e) => setFiltros({ ...filtros, de: e.target.value })} />
          </div>
          <div className="filtro">
            <label>Até</label>
            <input type="date" value={filtros.ate} onChange={(e) => setFiltros({ ...filtros, ate: e.target.value })} />
          </div>
          <div className="filtro">
            <label>Tipo de Registo</label>
            <select value={filtros.tipoRegisto} onChange={(e) => setFiltros({ ...filtros, tipoRegisto: e.target.value })}>
              <option value="">Todos</option>
              {opcoes.tipos.map((t) => <option key={t} value={t}>{t}</option>)}
            </select>
          </div>
          <div className="filtro">
            <label>Estado</label>
            <select value={filtros.estado} onChange={(e) => setFiltros({ ...filtros, estado: e.target.value })}>
              <option value="">Todos</option>
              {ESTADOS.map((s) => <option key={s} value={s}>{s}</option>)}
            </select>
          </div>
        </div>

        <div className="filtros-acoes">
          <button type="submit" className="btn-primario" disabled={loading}>
            {loading ? 'A GERAR…' : 'GERAR RELATÓRIO'}
          </button>
          <button type="button" className="btn-secundario" onClick={() => setFiltros(FILTROS_VAZIOS)}>
            LIMPAR
          </button>
          <button type="button" className="btn-secundario" onClick={exportarCsv} disabled={exportando || !dados}>
            {exportando ? 'A EXPORTAR…' : 'EXPORTAR CSV'}
          </button>
        </div>
      </form>

      {erro && <div className="erro">{erro}</div>}
      {aviso && <div className="sucesso-msg">{aviso}</div>}

      {dados && (
        <>
          <div className="kpis kpis-pequenos">
            <div className="kpi"><span className="kpi-valor">{total}</span><span className="kpi-titulo">Registos no Período</span></div>
            <div className="kpi"><span className="kpi-valor">{procurados}</span><span className="kpi-titulo">Procurados</span></div>
            <div className="kpi"><span className="kpi-valor">{porDia.length}</span><span className="kpi-titulo">Dias com Capturas</span></div>
          </div>

          <TabelaAgregado titulo="Capturas por Dia" linhas={porDia} rotulo="Data" />

          <div className="dashboard-grelha">
            <TabelaAgregado titulo="Por Tipo de Registo" linhas={porTipo} rotulo="Tipo" />
            <TabelaAgregado titulo="Por Estado" linhas={porEstado} rotulo="Estado" />
          </div>

          <TabelaAgregado titulo="Por Operador" linhas={porOperador} rotulo="Operador" />

          <p className="relatorio-nota">
            Relatório gerado em {formatarData(new Date().toISOString())} — filtros: {filtros.de || 'início'} → {filtros.ate || 'fim'},
            {' '}{filtros.tipoRegisto || 'todos os tipos'}, {filtros.estado || 'todos os estados'}.
          </p>
        </>
      )}
    </div>
  );
}
