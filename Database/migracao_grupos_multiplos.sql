BEGIN;
SET LOCAL search_path = sibinac, pg_catalog;

CREATE TABLE IF NOT EXISTS tbl_usuario_grupo (
    id_usuario bigint NOT NULL REFERENCES tbl_usuario (id) ON DELETE CASCADE,
    id_grupo   bigint NOT NULL REFERENCES tbl_grupo (id) ON DELETE CASCADE,
    PRIMARY KEY (id_usuario, id_grupo)
);
CREATE INDEX IF NOT EXISTS idx_tbl_usuario_grupo_grupo
    ON tbl_usuario_grupo (id_grupo);

INSERT INTO tbl_usuario_grupo (id_usuario, id_grupo)
SELECT id, id_grupo
FROM tbl_usuario
ON CONFLICT (id_usuario, id_grupo) DO NOTHING;

CREATE OR REPLACE FUNCTION sincronizar_grupo_primario_usuario() RETURNS trigger
LANGUAGE plpgsql SET search_path = sibinac, pg_catalog AS $$
BEGIN
    INSERT INTO tbl_usuario_grupo (id_usuario, id_grupo)
    VALUES (NEW.id, NEW.id_grupo)
    ON CONFLICT (id_usuario, id_grupo) DO NOTHING;
    RETURN NEW;
END $$;

DROP TRIGGER IF EXISTS trg_usuario_grupo_inserido ON tbl_usuario;
CREATE TRIGGER trg_usuario_grupo_inserido
    AFTER INSERT ON tbl_usuario
    FOR EACH ROW EXECUTE FUNCTION sincronizar_grupo_primario_usuario();

DROP TRIGGER IF EXISTS trg_usuario_grupo_primario_atualizado ON tbl_usuario;
CREATE TRIGGER trg_usuario_grupo_primario_atualizado
    AFTER UPDATE OF id_grupo ON tbl_usuario
    FOR EACH ROW EXECUTE FUNCTION sincronizar_grupo_primario_usuario();

COMMIT;
