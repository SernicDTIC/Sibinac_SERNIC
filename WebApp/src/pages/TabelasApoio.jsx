import React, { useCallback, useEffect, useState } from 'react';
import { tabelasApoio, consultarTabela } from '../api';
import { formatarData } from './Pesquisa';

const LIMITE = 50;

export default function TabelasApoio() {
  const [tabelas, setTabelas] = useState([]);
  const [selecionada, setSelecionada] = useState(null);
  const [dados, setDados] = useState(null);
  const [pagina, setPagina] = useState(0);
  const [loading, setLoading] = useState(true);
  const [erro, setErro] = useState('');

  useEffect(() => {
    tabelasApoio()
      .then((d) => {
        const lista = d.tabelas || [];
        setTabelas(lista);
        if (lista.length > 0) setSelecionada(lista[0].nome);
      })
      .catch((e) => setErro(e.message || 'Falha ao carregar as tabelas de apoio.'))
      .finally(() => setLoading(false));
  }, []);

  const carregar = useCallback((nome, pag = 0) => {
    if (!nome) return;
    setErro('');
    consultarTabela(nome, LIMITE, pag * LIMITE)
      .then((d) => {
        setDados(d.tabela);
        setPagina(pag);
      })
      .catch((e) => setErro(e.message || 'Falha ao consultar a tabela.'));
  }, []);

  useEffect(() => {
    if (selecionada) carregar(selecionada, 0);
  }, [selecionada, carregar]);

  if (loading) return <div className="vazio">A carregar tabelas de apoio…</div>;

  const totalPaginas = dados ? Math.max(1, Math.ceil(dados.total / LIMITE)) : 1;
  const colunas = dados?.colunas || [];

  return (
    <div className="tabelas-apoio">
      {erro && <div className="erro">{erro}</div>}

      <div className="tabelas-layout">
        <aside className="tabelas-lista">
          <h3 className="admin-titulo">Tabelas de Apoio</h3>
          {tabelas.map((t) => (
            <button
              key={t.nome}
              type="button"
              className={`tabela-item ${selecionada === t.nome ? 'ativo' : ''}`}
              onClick={() => setSelecionada(t.nome)}
            >
              <span className="tabela-item-titulo">{t.titulo}</span>
              <span className="tabela-item-total mono">{t.total} reg.</span>
            </button>
          ))}
        </aside>

        <div className="tabelas-conteudo">
          {!dados ? (
            <div className="vazio">Selecione uma tabela.</div>
          ) : (
            <>
              <div className="resultados-info">
                <strong>{dados.total}</strong> registo(s) em <strong>{dados.titulo}</strong>
                {dados.total > LIMITE && ` — página ${pagina + 1} de ${totalPaginas}`}
              </div>
              <div className="tabela-wrap">
                <table className="tabela">
                  <thead>
                    <tr>
                      {colunas.map((c) => <th key={c}>{c}</th>)}
                    </tr>
                  </thead>
                  <tbody>
                    {dados.itens.map((linha, i) => (
                      <tr key={i}>
                        {colunas.map((c) => (
                          <td key={c} className={typeof linha[c] === 'number' ? 'mono' : ''}>
                            {formatarCelula(linha[c])}
                          </td>
                        ))}
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
              {dados.total > LIMITE && (
                <div className="paginacao">
                  <button className="btn-secundario" disabled={pagina === 0} onClick={() => carregar(dados.nome, pagina - 1)}>ANTERIOR</button>
                  <span>Página {pagina + 1} / {totalPaginas}</span>
                  <button className="btn-secundario" disabled={pagina + 1 >= totalPaginas} onClick={() => carregar(dados.nome, pagina + 1)}>SEGUINTE</button>
                </div>
              )}
            </>
          )}
        </div>
      </div>
    </div>
  );
}

function formatarCelula(v) {
  if (v === null || v === undefined || v === '') return '—';
  if (typeof v === 'number') return v;
  const s = String(v);
  // Datas "yyyy-MM-dd HH:mm:ss" ou "yyyy-MM-dd"
  if (/^\d{4}-\d{2}-\d{2} \d{2}:\d{2}/.test(s)) return formatarData(s);
  if (/^\d{4}-\d{2}-\d{2}$/.test(s)) return s;
  return s.length > 120 ? s.slice(0, 117) + '…' : s;
}
