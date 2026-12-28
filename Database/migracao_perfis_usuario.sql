BEGIN;
SET LOCAL search_path = sibinac, pg_catalog;

DO $$
DECLARE
    nome_restricao text;
BEGIN
    IF to_regclass('sibinac.tbl_usuario') IS NULL THEN
        RAISE EXCEPTION 'A tabela sibinac.tbl_usuario não existe. Execute primeiro a migração de usuários.';
    END IF;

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

INSERT INTO tbl_grupo (nome)
VALUES ('Administradores'), ('Visitantes')
ON CONFLICT (nome) DO NOTHING;

UPDATE tbl_usuario AS u
SET id_grupo = g.id
FROM tbl_grupo AS g
WHERE g.nome = CASE
    WHEN u.perfil IN ('Administrador', 'SuperAdmin') THEN 'Administradores'
    ELSE 'Visitantes'
END
  AND u.id_grupo IS DISTINCT FROM g.id;

DO $$
BEGIN
    IF EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = 'sibinac'
          AND table_name = 'tbl_permissao'
          AND column_name = 'codigo'
    ) THEN
        EXECUTE $sql$
            INSERT INTO sibinac.tbl_permissao (codigo, descricao)
            VALUES ('CONSULTA_LEITURA', 'Consulta de dados autorizados')
            ON CONFLICT (codigo) DO NOTHING
        $sql$;
        EXECUTE $sql$
            INSERT INTO sibinac.tbl_grupo_permissao (id_grupo, id_permissao)
            SELECT g.id, p.id
            FROM sibinac.tbl_grupo AS g
            CROSS JOIN sibinac.tbl_permissao AS p
            WHERE g.nome = 'Visitantes' AND p.codigo = 'CONSULTA_LEITURA'
            ON CONFLICT (id_grupo, id_permissao) DO NOTHING
        $sql$;
    ELSIF EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = 'sibinac'
          AND table_name = 'tbl_permissao'
          AND column_name = 'nome_permissao'
    ) THEN
        EXECUTE $sql$
            INSERT INTO sibinac.tbl_permissao (nome_permissao)
            VALUES ('Consulta de dados autorizados')
            ON CONFLICT (nome_permissao) DO NOTHING
        $sql$;
        EXECUTE $sql$
            INSERT INTO sibinac.tbl_grupo_permissao (id_grupo, id_permissao)
            SELECT g.id, p.id
            FROM sibinac.tbl_grupo AS g
            CROSS JOIN sibinac.tbl_permissao AS p
            WHERE g.nome = 'Visitantes'
              AND p.nome_permissao = 'Consulta de dados autorizados'
            ON CONFLICT (id_grupo, id_permissao) DO NOTHING
        $sql$;
    ELSE
        RAISE WARNING 'Não foi possível semear a permissão de consulta: formato de tbl_permissao desconhecido.';
    END IF;
END $$;

COMMIT;
