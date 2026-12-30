-- ============================================================================
-- SIBINAC / SERNIC — Idempotência e Sincronização Offline (PostgreSQL)
-- Schema: sibinac
-- Pode ser executado várias vezes em segurança (idempotente).
-- ============================================================================

CREATE SCHEMA IF NOT EXISTS sibinac;

-- Tabela central de operações já recebidas/processadas (evita duplicados
-- caso a ligação caia entre o servidor gravar e o cliente receber resposta).
CREATE TABLE IF NOT EXISTS sibinac.tbl_sync_recebido (
    operation_id   UUID         PRIMARY KEY,
    tipo_operacao  VARCHAR(80)  NOT NULL,
    origem_estacao VARCHAR(120) NULL,
    referencia_id  VARCHAR(120) NULL,
    versao_cliente INTEGER      NULL,
    recebido_em    TIMESTAMPTZ  NOT NULL DEFAULT NOW()
);

CREATE INDEX IF NOT EXISTS idx_sync_recebido_tipo_data
    ON sibinac.tbl_sync_recebido (tipo_operacao, recebido_em DESC);

-- Adiciona client_operation_id UUID às tabelas principais caso existam.
DO $$
BEGIN
    IF EXISTS (
        SELECT 1 FROM information_schema.tables
        WHERE table_schema = 'sibinac' AND table_name = 'tbl_boletim'
    ) THEN
        ALTER TABLE sibinac.tbl_boletim
            ADD COLUMN IF NOT EXISTS client_operation_id UUID;
        CREATE UNIQUE INDEX IF NOT EXISTS ux_boletim_client_operation_id
            ON sibinac.tbl_boletim (client_operation_id)
            WHERE client_operation_id IS NOT NULL;
    END IF;

    IF EXISTS (
        SELECT 1 FROM information_schema.tables
        WHERE table_schema = 'sibinac' AND table_name = 'tbl_aquisicao_aovivo'
    ) THEN
        ALTER TABLE sibinac.tbl_aquisicao_aovivo
            ADD COLUMN IF NOT EXISTS client_operation_id UUID;
        CREATE UNIQUE INDEX IF NOT EXISTS ux_aquisicao_aovivo_client_operation_id
            ON sibinac.tbl_aquisicao_aovivo (client_operation_id)
            WHERE client_operation_id IS NOT NULL;
    END IF;

    IF EXISTS (
        SELECT 1 FROM information_schema.tables
        WHERE table_schema = 'sibinac' AND table_name = 'tbl_ocorrencia'
    ) THEN
        ALTER TABLE sibinac.tbl_ocorrencia
            ADD COLUMN IF NOT EXISTS client_operation_id UUID;
        CREATE UNIQUE INDEX IF NOT EXISTS ux_ocorrencia_client_operation_id
            ON sibinac.tbl_ocorrencia (client_operation_id)
            WHERE client_operation_id IS NOT NULL;
    END IF;
END $$;

-- ============================================================================
-- Tabela de Boletins Digitalizados (Digitalização simples Frente e Verso,
-- sem extração de impressões digitais nem delimitadores).
-- Os registos aqui armazenados podem posteriormente ser carregados no fluxo
-- de Captura de Boletim para extração das impressões digitais e submissão.
-- ============================================================================
CREATE TABLE IF NOT EXISTS sibinac.tbl_boletim_digitalizado (
    id                    BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    numero_registo        VARCHAR(80)  UNIQUE NOT NULL,
    client_operation_id   UUID         NULL,

    -- Metadados de aquisição
    tipo_registo          VARCHAR(80)  NULL,
    procurado             VARCHAR(20)  NULL,
    numero_processo       VARCHAR(120) NULL,
    numero_auto           VARCHAR(120) NULL,
    tipo_boletim          VARCHAR(80)  NULL,
    tipo_impressoes       VARCHAR(80)  NULL,
    resolucao_ppi         INTEGER      NOT NULL DEFAULT 500,
    usar_adf              BOOLEAN      NOT NULL DEFAULT FALSE,
    fonte                 VARCHAR(200) NULL,

    -- Dados demográficos
    nome_completo         VARCHAR(250) NOT NULL,
    alcunha               VARCHAR(150) NULL,
    nome_pai              VARCHAR(250) NULL,
    nome_mae              VARCHAR(250) NULL,
    data_nascimento       VARCHAR(40)  NULL,
    numero_bi             VARCHAR(80)  NULL,
    naturalidade          VARCHAR(150) NULL,
    nacionalidade         VARCHAR(100) NULL,
    provincia             VARCHAR(120) NULL,
    distrito              VARCHAR(120) NULL,
    posto_administrativo  VARCHAR(120) NULL,
    localidade            VARCHAR(150) NULL,
    residencia            VARCHAR(250) NULL,
    estado_civil          VARCHAR(60)  NULL,
    sexo                  VARCHAR(30)  NULL,
    infracoes             TEXT         NULL,

    -- Imagens digitalizadas (Frente e Verso, já melhoradas)
    imagem_frente         BYTEA        NULL,
    imagem_verso          BYTEA        NULL,
    frente_dimensoes      VARCHAR(50)  NULL,
    verso_dimensoes       VARCHAR(50)  NULL,

    -- Estado e auditoria
    status                VARCHAR(40)  NOT NULL DEFAULT 'Digitalizado',
    operador_nome         VARCHAR(150) NULL,
    operador_perfil       VARCHAR(80)  NULL,
    criado_em             TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    atualizado_em         TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    capturado_em          TIMESTAMPTZ  NULL
);

CREATE INDEX IF NOT EXISTS idx_boletim_dig_status_data
    ON sibinac.tbl_boletim_digitalizado (status, criado_em DESC);

CREATE INDEX IF NOT EXISTS idx_boletim_dig_nome
    ON sibinac.tbl_boletim_digitalizado (UPPER(nome_completo));

CREATE INDEX IF NOT EXISTS idx_boletim_dig_bi
    ON sibinac.tbl_boletim_digitalizado (UPPER(COALESCE(numero_bi, '')));

CREATE UNIQUE INDEX IF NOT EXISTS ux_boletim_dig_client_operation_id
    ON sibinac.tbl_boletim_digitalizado (client_operation_id)
    WHERE client_operation_id IS NOT NULL;
