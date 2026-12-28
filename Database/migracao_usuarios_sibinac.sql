BEGIN;
SET LOCAL search_path = sibinac, pg_catalog;

CREATE TABLE IF NOT EXISTS tbl_usuario (
    id            bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    username      texto NOT NULL UNIQUE,
    password_hash texto NOT NULL,
    nome          texto NOT NULL,
    perfil        texto NOT NULL DEFAULT 'Consulta'
                  CHECK (perfil IN ('Consulta', 'Operador', 'Expert', 'Administrador', 'SuperAdmin')),
    id_grupo      bigint NOT NULL REFERENCES tbl_grupo (id) ON DELETE RESTRICT,
    email         text,
    ativo         boolean NOT NULL DEFAULT true,
    id_operador   bigint REFERENCES tbl_operador (id) ON DELETE SET NULL,
    ultimo_acesso timestamptz,
    criado_em     timestamptz NOT NULL DEFAULT now()
);

DO $$
DECLARE
    nome_restricao text;
BEGIN
    FOR nome_restricao IN
        SELECT conname
        FROM pg_catalog.pg_constraint
        WHERE conrelid = 'sibinac.tbl_usuario'::regclass
          AND contype = 'c'
          AND pg_catalog.pg_get_constraintdef(oid) ILIKE '%perfil%'
    LOOP
        EXECUTE format('ALTER TABLE sibinac.tbl_usuario DROP CONSTRAINT %I', nome_restricao);
    END LOOP;
END $$;

UPDATE tbl_usuario
SET perfil = CASE lower(btrim(perfil))
    WHEN 'visitante' THEN 'Consulta'
    WHEN 'consulta' THEN 'Consulta'
    WHEN 'perito' THEN 'Expert'
    WHEN 'expert' THEN 'Expert'
    WHEN 'operador' THEN 'Operador'
    WHEN 'administrador' THEN 'Administrador'
    WHEN 'superadmin' THEN 'SuperAdmin'
    ELSE perfil
END;

ALTER TABLE tbl_usuario ALTER COLUMN perfil SET DEFAULT 'Consulta';
ALTER TABLE tbl_usuario
    ADD CONSTRAINT chk_tbl_usuario_perfil
    CHECK (perfil IN ('Consulta', 'Operador', 'Expert', 'Administrador', 'SuperAdmin'));

DO $$
BEGIN
    IF EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = 'sibinac'
          AND table_name = 'tbl_permissao'
          AND column_name = 'codigo'
    ) AND EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = 'sibinac'
          AND table_name = 'tbl_permissao'
          AND column_name = 'descricao'
    ) THEN
        EXECUTE $sql$
            INSERT INTO tbl_permissao (codigo, descricao)
            SELECT permissao.codigo, permissao.descricao
            FROM (
                VALUES
                    ('AQUISICAO_DESKTOP', 'Aquisição (Desktop)'),
                    ('AQUISICAO_MOBILE', 'Aquisição (Mobile)'),
                    ('BUSCA_DATA_NASCIMENTO', 'Busca nominal - Data de nascimento'),
                    ('BUSCA_NUMERO_REGISTO', 'Busca nominal - Número de registo'),
                    ('BUSCA_ALCUNHA', 'Busca nominal - Alcunha'),
                    ('BUSCA_NOME_COMPLETO', 'Busca nominal - Nome completo'),
                    ('BUSCA_FILACAO', 'Busca nominal - Filiação'),
                    ('BUSCA_NUMERO_AUTO', 'Busca nominal - Número de auto'),
                    ('BUSCA_DIGITAL_TP_TP', 'Busca impressão digital (TP-TP)'),
                    ('BUSCA_DIGITAL_TP_LP', 'Busca impressão digital (TP-LP)'),
                    ('BUSCA_DIGITAL_LP_LP', 'Busca impressão digital (LP-LP)'),
                    ('RELATORIO_BASE_DADOS', 'Relatório (Base de dados)'),
                    ('EDITAR_REGISTOS', 'Editar Registos'),
                    ('APAGAR_REGISTOS', 'Apagar Registos'),
                    ('FAZER_COMPARACAO', 'Fazer comparação'),
                    ('CONSULTA_LEITURA', 'Consulta de dados autorizados')
            ) AS permissao(codigo, descricao)
            WHERE NOT EXISTS (
                SELECT 1
                FROM tbl_permissao AS existente
                WHERE existente.codigo = permissao.codigo
            )
        $sql$;
    ELSIF EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = 'sibinac'
          AND table_name = 'tbl_permissao'
          AND column_name = 'nome_permissao'
    ) THEN
        EXECUTE $sql$
            INSERT INTO tbl_permissao (nome_permissao)
            SELECT permissao.descricao
            FROM (
                VALUES
                    ('AQUISICAO_DESKTOP', 'Aquisição (Desktop)'),
                    ('AQUISICAO_MOBILE', 'Aquisição (Mobile)'),
                    ('BUSCA_DATA_NASCIMENTO', 'Busca nominal - Data de nascimento'),
                    ('BUSCA_NUMERO_REGISTO', 'Busca nominal - Número de registo'),
                    ('BUSCA_ALCUNHA', 'Busca nominal - Alcunha'),
                    ('BUSCA_NOME_COMPLETO', 'Busca nominal - Nome completo'),
                    ('BUSCA_FILACAO', 'Busca nominal - Filiação'),
                    ('BUSCA_NUMERO_AUTO', 'Busca nominal - Número de auto'),
                    ('BUSCA_DIGITAL_TP_TP', 'Busca impressão digital (TP-TP)'),
                    ('BUSCA_DIGITAL_TP_LP', 'Busca impressão digital (TP-LP)'),
                    ('BUSCA_DIGITAL_LP_LP', 'Busca impressão digital (LP-LP)'),
                    ('RELATORIO_BASE_DADOS', 'Relatório (Base de dados)'),
                    ('EDITAR_REGISTOS', 'Editar Registos'),
                    ('APAGAR_REGISTOS', 'Apagar Registos'),
                    ('FAZER_COMPARACAO', 'Fazer comparação'),
                    ('CONSULTA_LEITURA', 'Consulta de dados autorizados')
            ) AS permissao(codigo, descricao)
            WHERE NOT EXISTS (
                SELECT 1
                FROM tbl_permissao AS existente
                WHERE existente.nome_permissao = permissao.descricao
            )
        $sql$;
    ELSE
        RAISE EXCEPTION 'Formato de sibinac.tbl_permissao desconhecido.';
    END IF;
END $$;

INSERT INTO tbl_grupo (nome)
SELECT 'Administradores'
WHERE NOT EXISTS (
    SELECT 1 FROM tbl_grupo WHERE nome = 'Administradores'
);

INSERT INTO tbl_grupo (nome)
SELECT 'Visitantes'
WHERE NOT EXISTS (
    SELECT 1 FROM tbl_grupo WHERE nome = 'Visitantes'
);

UPDATE tbl_usuario AS u
SET id_grupo = g.id
FROM tbl_grupo AS g
WHERE g.nome = CASE
    WHEN u.perfil IN ('Administrador', 'SuperAdmin') THEN 'Administradores'
    ELSE 'Visitantes'
END
  AND u.id_grupo IS DISTINCT FROM g.id;

INSERT INTO tbl_grupo_permissao (id_grupo, id_permissao)
SELECT g.id, p.id
FROM tbl_grupo AS g
CROSS JOIN tbl_permissao AS p
WHERE g.nome = 'Administradores'
  AND NOT EXISTS (
      SELECT 1
      FROM tbl_grupo_permissao AS gp
      WHERE gp.id_grupo = g.id
        AND gp.id_permissao = p.id
  );

DO $$
BEGIN
    IF EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = 'sibinac'
          AND table_name = 'tbl_permissao'
          AND column_name = 'codigo'
    ) THEN
        EXECUTE $sql$
            INSERT INTO tbl_grupo_permissao (id_grupo, id_permissao)
            SELECT g.id, p.id
            FROM tbl_grupo AS g
            JOIN tbl_permissao AS p ON p.codigo = 'CONSULTA_LEITURA'
            WHERE g.nome = 'Visitantes'
              AND NOT EXISTS (
                  SELECT 1
                  FROM tbl_grupo_permissao AS gp
                  WHERE gp.id_grupo = g.id
                    AND gp.id_permissao = p.id
              )
        $sql$;
    ELSIF EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = 'sibinac'
          AND table_name = 'tbl_permissao'
          AND column_name = 'nome_permissao'
    ) THEN
        EXECUTE $sql$
            INSERT INTO tbl_grupo_permissao (id_grupo, id_permissao)
            SELECT g.id, p.id
            FROM tbl_grupo AS g
            JOIN tbl_permissao AS p
              ON p.nome_permissao = 'Consulta de dados autorizados'
            WHERE g.nome = 'Visitantes'
              AND NOT EXISTS (
                  SELECT 1
                  FROM tbl_grupo_permissao AS gp
                  WHERE gp.id_grupo = g.id
                    AND gp.id_permissao = p.id
              )
        $sql$;
    ELSE
        RAISE EXCEPTION 'Formato de sibinac.tbl_permissao desconhecido.';
    END IF;
END $$;

CREATE INDEX IF NOT EXISTS idx_tbl_usuario_perfil ON tbl_usuario (perfil);
CREATE INDEX IF NOT EXISTS idx_tbl_usuario_id_grupo ON tbl_usuario (id_grupo);
CREATE INDEX IF NOT EXISTS idx_tbl_usuario_ativo ON tbl_usuario (ativo);

CREATE TABLE IF NOT EXISTS tbl_database_info (
    id          integer PRIMARY KEY CHECK (id = 1),
    database_id texto NOT NULL UNIQUE,
    criado_em   timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS tbl_sessao (
    id          bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    token       texto NOT NULL UNIQUE,
    id_usuario  bigint NOT NULL REFERENCES tbl_usuario (id) ON DELETE CASCADE,
    criado_em   timestamptz NOT NULL DEFAULT now(),
    expira_em   timestamptz NOT NULL,
    autenticado boolean NOT NULL DEFAULT false,
    dispositivo text
);
CREATE INDEX IF NOT EXISTS idx_tbl_sessao_token ON tbl_sessao (token);
CREATE UNIQUE INDEX IF NOT EXISTS uq_tbl_sessao_usuario_autenticada
    ON tbl_sessao (id_usuario)
    WHERE autenticado = true;
CREATE INDEX IF NOT EXISTS idx_tbl_sessao_expira ON tbl_sessao (expira_em);

CREATE TABLE IF NOT EXISTS tbl_auditoria (
    id         bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_usuario bigint REFERENCES tbl_usuario (id) ON DELETE SET NULL,
    username   text,
    acao       texto NOT NULL,
    detalhe    text,
    criado_em  timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX IF NOT EXISTS idx_tbl_auditoria_usuario ON tbl_auditoria (id_usuario);
CREATE INDEX IF NOT EXISTS idx_tbl_auditoria_data ON tbl_auditoria (criado_em);

COMMIT;
