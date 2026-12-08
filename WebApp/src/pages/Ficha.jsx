import React, { useEffect, useState } from 'react';
import { detalheRegisto, imagemUrl } from '../api';
import { EstadoBadge, formatarData } from './Pesquisa';

function Secao({ titulo, children }) {
  return (
    <section className="ficha-secao">
      <h3>{titulo}</h3>
      <div className="ficha-grelha">{children}</div>
    </section>
  );
}

function Campo({ label, valor, mono }) {
  return (
    <div className="ficha-campo">
      <span className="ficha-label">{label}</span>
      <span className={`ficha-valor ${mono ? 'mono' : ''}`}>{valor ?? '—'}</span>
    </div>
  );
}

export default function Ficha({ numeroRegisto, onVoltar }) {
  const [dados, setDados] = useState(null);
  const [loading, setLoading] = useState(true);
  const [erro, setErro] = useState('');

  useEffect(() => {
    setLoading(true);
    setErro('');
    detalheRegisto(numeroRegisto)
      .then((d) => setDados(d.registo))
      .catch((e) => setErro(e.message || 'Falha ao carregar o registo.'))
      .finally(() => setLoading(false));
  }, [numeroRegisto]);

  if (loading) return <div className="vazio">A carregar ficha do registo…</div>;
  if (erro) return <div className="erro">{erro}</div>;
  if (!dados) return null;

  const { pessoa, boletim, operador, infracoes, zonas, parametros, imagens } = dados;
  const estado = boletim?.status || 'Em Captura';

  return (
    <div className="ficha">
      <div className="ficha-cabecalho">
        <button type="button" className="btn-secundario" onClick={onVoltar}>← VOLTAR À PESQUISA</button>
        <div>
          <h2>Registo {pessoa.numero_registo}</h2>
          <p className="ficha-sub">
            {pessoa.nome_completo || 'Nome não preenchido'}
            {pessoa.alcunha ? ` (${pessoa.alcunha})` : ''}
          </p>
        </div>
        <div className="ficha-estado">
          <EstadoBadge estado={estado} />
          {pessoa.procurado === 'Sim' && <span className="badge-procurado">PROCURADO</span>}
        </div>
      </div>

      <Secao titulo="Identificação">
        <Campo label="Nº de Registo" valor={pessoa.numero_registo} mono />
        <Campo label="Tipo de Registo" valor={pessoa.tipo_registo} />
        <Campo label="Procurado" valor={pessoa.procurado} />
        <Campo label="Nº de BI" valor={pessoa.numero_bi} mono />
        <Campo label="Nº Auto" valor={pessoa.numero_auto} mono />
        <Campo label="Nº Processo" valor={pessoa.numero_processo} mono />
        <Campo label="Sexo" valor={pessoa.sexo} />
        <Campo label="Data de Nascimento" valor={pessoa.data_nascimento} mono />
      </Secao>

      <Secao titulo="Dados Demográficos">
        <Campo label="Nome Completo" valor={pessoa.nome_completo} />
        <Campo label="Alcunha" valor={pessoa.alcunha} />
        <Campo label="Nome do Pai" valor={pessoa.nome_pai} />
        <Campo label="Nome da Mãe" valor={pessoa.nome_mae} />
        <Campo label="Naturalidade" valor={pessoa.naturalidade} />
        <Campo label="Nacionalidade" valor={pessoa.nacionalidade} />
        <Campo label="Estado Civil" valor={pessoa.estado_civil} />
        <Campo label="Província" valor={pessoa.provincia} />
        <Campo label="Distrito" valor={pessoa.distrito} />
        <Campo label="Posto Administrativo" valor={pessoa.posto_administrativo} />
        <Campo label="Localidade" valor={pessoa.localidade} />
        <Campo label="Residência" valor={pessoa.residencia} />
      </Secao>

      <Secao titulo="Boletim e Workflow">
        <Campo label="Estado" valor={estado} />
        <Campo label="Boletim" valor={boletim?.boletim} mono />
        <Campo label="Fonte de aquisição" valor={boletim?.fonte} />
        <Campo label="Impressões" valor={boletim?.impressoes} />
        <Campo label="Capturado em" valor={formatarData(boletim?.capturado_em || pessoa.capturado_em)} mono />
        <Campo label="Submetido em" valor={formatarData(boletim?.submetido_em)} mono />
        <Campo label="Operador" valor={operador ? `${operador.nome} (${operador.username})` : '—'} />
        <Campo label="Workflow" valor={parametros?.workflow} />
      </Secao>

      <Secao titulo="Infrações / Ocorrências">
        {infracoes.length === 0 ? (
          <div className="vazio-inline">Sem infrações associadas.</div>
        ) : (
          infracoes.map((i) => <span key={i} className="chip">{i}</span>)
        )}
      </Secao>

      <Secao titulo="Pesquisa e Submissão">
        <Campo label="Adicionar à ULF" valor={parametros?.adicionar_ulf} />
        <Campo label="Isenções" valor={parametros?.isencoes} />
        <Campo label="Bases de Pesquisa" valor={parametros?.bases_pesquisa?.replace(/\|/g, ', ')} />
        <Campo label="Submetido em (pesquisa)" valor={formatarData(parametros?.submetido_em)} mono />
      </Secao>

      <Secao titulo={`Zonas de Segmentação (${zonas.length})`}>
        {zonas.length === 0 ? (
          <div className="vazio-inline">Sem zonas segmentadas.</div>
        ) : (
          <table className="tabela tabela-compacta">
            <thead>
              <tr><th>Código</th><th>X</th><th>Y</th><th>Largura</th><th>Altura</th><th>Selecionada</th></tr>
            </thead>
            <tbody>
              {zonas.map((z, i) => (
                <tr key={i}>
                  <td className="mono">{z.codigo}</td>
                  <td className="mono">{z.x}</td>
                  <td className="mono">{z.y}</td>
                  <td className="mono">{z.largura}</td>
                  <td className="mono">{z.altura}</td>
                  <td>{z.selecionada ? 'Sim' : 'Não'}</td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </Secao>

      <Secao titulo={`Imagens / Slots Adquiridos (${imagens.length})`}>
        {imagens.length === 0 ? (
          <div className="vazio-inline">Sem imagens registadas.</div>
        ) : (
          imagens.map((img, i) => (
            <div key={i} className="imagem-slot">
              <div className="imagem-slot-info">
                <strong className="mono">{img.slot}</strong>
                <span>{img.largura_px && img.altura_px ? `${img.largura_px}×${img.altura_px}px` : ''}</span>
                <span>{img.resolucao_ppi || ''}</span>
              </div>
              {img.caminho_arquivo ? (
                <a href={imagemUrl(numeroRegisto, img.slot)} target="_blank" rel="noreferrer">
                  <img
                    className="imagem-thumb"
                    src={imagemUrl(numeroRegisto, img.slot)}
                    alt={`Imagem ${img.slot}`}
                    loading="lazy"
                  />
                </a>
              ) : (
                <span className="mono">{img.caminho_arquivo || '—'}</span>
              )}
            </div>
          ))
        )}
      </Secao>
    </div>
  );
}
