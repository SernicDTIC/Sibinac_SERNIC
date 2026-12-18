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
