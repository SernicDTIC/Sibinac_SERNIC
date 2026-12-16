using System;
using Microsoft.Data.Sqlite;

namespace SibinacDesktop.Database
{
    /// <summary>
    /// Inicializador central do esquema da base de dados SIBINAC (SQLite).
    /// Cria todas as tabelas do sistema de forma idempotente.
    /// </summary>
    public static class InicializadorDeBaseDeDados
    {
        /// <summary>Garante que todas as tabelas e índices existem.</summary>
        public static void GarantirEsquema(SqliteConnection conn)
        {
            Executar(conn, @"
                -- Autenticação e sessão
                CREATE TABLE IF NOT EXISTS usuarios (
                    id            INTEGER PRIMARY KEY AUTOINCREMENT,
                    username      TEXT NOT NULL UNIQUE,
                    password_hash TEXT NOT NULL,
                    nome          TEXT NOT NULL,
                    perfil        TEXT NOT NULL DEFAULT 'Utilizador',
                    email         TEXT,
                    ativo         INTEGER NOT NULL DEFAULT 1,
                    ultimo_acesso TEXT
                );
                CREATE TABLE IF NOT EXISTS database_info (
                    id          INTEGER PRIMARY KEY CHECK (id = 1),
                    database_id TEXT NOT NULL UNIQUE
                );

                CREATE TABLE IF NOT EXISTS sessoes (
                    id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    token       TEXT NOT NULL UNIQUE,
                    usuario_id  INTEGER NOT NULL REFERENCES usuarios(id),
                    criado_em   TEXT NOT NULL,
                    expira_em   TEXT NOT NULL,
                    autenticado INTEGER NOT NULL DEFAULT 0
                );
                CREATE INDEX IF NOT EXISTS idx_sessoes_token ON sessoes(token);

                -- Pessoas / dados demográficos do registo
                CREATE TABLE IF NOT EXISTS pessoas (
                    id                  INTEGER PRIMARY KEY AUTOINCREMENT,
                    numero_registo      TEXT NOT NULL UNIQUE,
                    tipo_registo        TEXT,
                    procurado           TEXT,
                    nome_completo       TEXT,
                    alcunha             TEXT,
                    nome_pai            TEXT,
                    nome_mae            TEXT,
                    data_nascimento     TEXT,
                    numero_bi           TEXT,
                    naturalidade        TEXT,
                    nacionalidade       TEXT,
                    provincia           TEXT,
                    distrito            TEXT,
                    posto_administrativo TEXT,
                    localidade          TEXT,
                    residencia          TEXT,
                    estado_civil        TEXT,
                    sexo                TEXT,
                    numero_processo     TEXT,
                    numero_auto         TEXT,
                    capturado_em        TEXT NOT NULL,
                    operador_id         INTEGER REFERENCES usuarios(id)
                );
                CREATE INDEX IF NOT EXISTS idx_pessoas_registo ON pessoas(numero_registo);
                CREATE INDEX IF NOT EXISTS idx_pessoas_bi ON pessoas(numero_bi);
                CREATE INDEX IF NOT EXISTS idx_pessoas_nome ON pessoas(nome_completo);
                CREATE INDEX IF NOT EXISTS idx_pessoas_auto ON pessoas(numero_auto);

                -- Boletins de captura (workflow de aquisição)
                CREATE TABLE IF NOT EXISTS boletins (
                    id              INTEGER PRIMARY KEY AUTOINCREMENT,
                    numero_registo  TEXT NOT NULL UNIQUE REFERENCES pessoas(numero_registo),
                    boletim         TEXT,
                    impressoes      TEXT,
                    fonte           TEXT,
                    status          TEXT NOT NULL DEFAULT 'Em Captura',
                    capturado_em    TEXT NOT NULL,
                    submetido_em    TEXT
                );
                CREATE INDEX IF NOT EXISTS idx_boletins_status ON boletins(status);

                -- Imagens/impressões adquiridas por slot
                CREATE TABLE IF NOT EXISTS imagens_boletim (
                    id              INTEGER PRIMARY KEY AUTOINCREMENT,
                    numero_registo  TEXT NOT NULL REFERENCES pessoas(numero_registo),
                    slot            TEXT NOT NULL,
                    caminho_arquivo TEXT,
                    largura_px      INTEGER,
                    altura_px       INTEGER,
                    resolucao_ppi   TEXT,
                    tamanho_bytes   INTEGER,
                    metadata        TEXT
                );
                CREATE INDEX IF NOT EXISTS idx_imagens_registo ON imagens_boletim(numero_registo);

                -- Infrações/ocorrências associadas ao registo
                CREATE TABLE IF NOT EXISTS infracoes_registo (
                    id              INTEGER PRIMARY KEY AUTOINCREMENT,
                    numero_registo  TEXT NOT NULL REFERENCES pessoas(numero_registo),
                    infracao        TEXT NOT NULL
                );
                CREATE INDEX IF NOT EXISTS idx_infracoes_registro ON infracoes_registo(numero_registo);
                CREATE INDEX IF NOT EXISTS idx_infracoes_texto ON infracoes_registo(infracao);

                -- Zonas de segmentação (ROIs) do boletim
                CREATE TABLE IF NOT EXISTS zonas_segmentacao (
                    id              INTEGER PRIMARY KEY AUTOINCREMENT,
                    numero_registo  TEXT NOT NULL REFERENCES pessoas(numero_registo),
                    codigo          TEXT NOT NULL,
                    x               REAL NOT NULL,
                    y               REAL NOT NULL,
                    largura         REAL NOT NULL,
                    altura          REAL NOT NULL,
                    selecionada     INTEGER NOT NULL DEFAULT 0,
                    ordem           INTEGER NOT NULL DEFAULT 0
                );
                CREATE INDEX IF NOT EXISTS idx_zonas_registo ON zonas_segmentacao(numero_registo);

                -- Parâmetros da etapa de pesquisa/submissão
                CREATE TABLE IF NOT EXISTS parametros_pesquisa (
                    numero_registo  TEXT PRIMARY KEY REFERENCES pessoas(numero_registo),
                    adicionar_ulf   TEXT,
                    isencoes        TEXT,
                    bases_pesquisa  TEXT,
                    workflow        TEXT,
                    submetido_em    TEXT
                );

                CREATE TABLE IF NOT EXISTS analises_pericia (
                    numero_registo TEXT PRIMARY KEY REFERENCES pessoas(numero_registo),
                    estado         TEXT NOT NULL,
                    perito         TEXT,
                    observacoes    TEXT,
                    concluido_em   TEXT
                );
                CREATE INDEX IF NOT EXISTS idx_analises_pericia_estado ON analises_pericia(estado);

                CREATE TABLE IF NOT EXISTS face_expert_casos (
                    codigo       TEXT PRIMARY KEY,
                    tipo         TEXT NOT NULL,
                    estado       TEXT NOT NULL,
                    prioridade   TEXT NOT NULL,
                    responsavel  TEXT NOT NULL,
                    origem       TEXT NOT NULL,
                    criado_em    TEXT NOT NULL,
                    identidades  INTEGER NOT NULL DEFAULT 0
                );
                CREATE INDEX IF NOT EXISTS idx_face_expert_casos_estado
                    ON face_expert_casos(estado);

                -- Ocorrências recebidas da app Android.
                CREATE TABLE IF NOT EXISTS ocorrencias (
                    id                      TEXT PRIMARY KEY,
                    tipo                    TEXT,
                    titulo                  TEXT,
                    numero_registo          TEXT,
                    unidade                 TEXT,
                    observacoes             TEXT,
                    latitude                REAL,
                    longitude               REAL,
                    precisao_metros         REAL,
                    prioridade              TEXT NOT NULL DEFAULT 'Normal',
                    foto_nome               TEXT,
                    foto_path               TEXT,
                    foto_tamanho_bytes      INTEGER,
                    status                  TEXT NOT NULL DEFAULT 'Pendente de Revisão',
                    usuario_id              INTEGER REFERENCES usuarios(id),
                    username                TEXT,
                    criado_em_dispositivo   TEXT,
                    recebido_em             TEXT NOT NULL,
                    atualizado_em           TEXT NOT NULL
                );
                CREATE INDEX IF NOT EXISTS idx_ocorrencias_status ON ocorrencias(status);
                CREATE INDEX IF NOT EXISTS idx_ocorrencias_usuario ON ocorrencias(usuario_id);
                CREATE INDEX IF NOT EXISTS idx_ocorrencias_registo ON ocorrencias(numero_registo);

                CREATE TABLE IF NOT EXISTS ocorrencia_eventos (
                    id            INTEGER PRIMARY KEY AUTOINCREMENT,
                    ocorrencia_id TEXT NOT NULL REFERENCES ocorrencias(id),
                    status        TEXT NOT NULL,
                    detalhe       TEXT,
                    usuario_id    INTEGER REFERENCES usuarios(id),
                    username      TEXT,
                    criado_em     TEXT NOT NULL
                );
                CREATE INDEX IF NOT EXISTS idx_ocorrencia_eventos_ocorrencia ON ocorrencia_eventos(ocorrencia_id);

                -- Auditoria de consultas e alterações feitas através da API.
                CREATE TABLE IF NOT EXISTS audit_log (
                    id         INTEGER PRIMARY KEY AUTOINCREMENT,
                    usuario_id INTEGER REFERENCES usuarios(id),
                    username   TEXT,
                    acao       TEXT NOT NULL,
                    detalhe    TEXT,
                    criado_em  TEXT NOT NULL
                );
                CREATE INDEX IF NOT EXISTS idx_audit_usuario ON audit_log(usuario_id);
                CREATE INDEX IF NOT EXISTS idx_audit_data ON audit_log(criado_em);
            ");
        }

        private static void Executar(SqliteConnection conn, string sql)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
            }
        }
    }
}
