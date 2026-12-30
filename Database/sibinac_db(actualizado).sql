

BEGIN;

CREATE SCHEMA IF NOT EXISTS sibinac;
SET LOCAL search_path = sibinac, pg_catalog;

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM pg_catalog.pg_type AS t
        JOIN pg_catalog.pg_namespace AS n ON n.oid = t.typnamespace
        WHERE n.nspname = 'sibinac'
          AND t.typname = 'texto'
          AND t.typtype = 'd'
    ) THEN
        CREATE DOMAIN sibinac.texto AS text CHECK (VALUE ~ '[^[:space:]]');
    END IF;
END
$$;

-- ============================================================================
-- 1. TABELAS DE DOMÍNIO / CATÁLOGOS (ORIGINAIS)
-- ============================================================================

-- cmbSexo
CREATE TABLE tbl_sexo (
    id   bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nome texto NOT NULL UNIQUE
);
INSERT INTO tbl_sexo (nome) VALUES ('Masculino'), ('Feminino');

-- cmbEstadoCivil
CREATE TABLE tbl_estado_civil (
    id   bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nome texto NOT NULL UNIQUE
);
INSERT INTO tbl_estado_civil (nome) VALUES ('Solteiro(a)'), ('Casado(a)'), ('Divorciado(a)'), ('Viúvo(a)');

-- cmbTipoRegisto
CREATE TABLE tbl_tipo_registo (
    id   bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nome texto NOT NULL UNIQUE
);
INSERT INTO tbl_tipo_registo (nome) VALUES
    ('Abertura de Empresa'), ('Crime'), ('Demente'), ('Identificação Pessoal'),
    ('Licença de Arma de Fogo'), ('Outros'), ('Pedido de Emprego'), ('Refugiados');

-- clbInfracoes
CREATE TABLE tbl_infraccao (
    id   bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nome texto NOT NULL UNIQUE
);
INSERT INTO tbl_infraccao (nome) VALUES
    ('Abuso de cargo ou funções'),
    ('Abuso de confiança'),
    ('Abuso de meios de pagamento electrónico'),
    ('Acesso ilegítimo'),
    ('Acesso ilegítimo a sistemas informáticos'),
    ('Acolhimento'),
    ('Acolhimentos de malfeitores'),
    ('Administração danosa'),
    ('Agiotagem'),
    ('Aliciamento e instigação'),
    ('Aliciamento material pela fé'),
    ('Homicídio simples'),
    ('Homicídio qualificado'),
    ('Homicídio por negligência'),
    ('Ofensas à integridade física'),
    ('Linchamento'),
    ('Envenenamento'),
    ('Rapto'),
    ('Sequestro'),
    ('Ameaça e coação'),
    ('Violação de domicílio'),
    ('Violação (estupro)'),
    ('Abuso sexual de menores'),
    ('Assédio sexual'),
    ('Difamação'),
    ('Calúnia'),
    ('Injúria'),
    ('Furto simples'),
    ('Furto qualificado'),
    ('Roubo'),
    ('Apropriação ilegítima'),
    ('Burla (estelionato)'),
    ('Extorsão'),
    ('Chantagem'),
    ('Recetação'),
    ('Dano'),
    ('Falsificação de dados informáticos'),
    ('Dano ou sabotagem de dados informáticos'),
    ('Fraude informática'),
    ('Utilização indevida de dados pessoais'),
    ('Associação criminosa'),
    ('Terrorismo'),
    ('Financiamento ao terrorismo'),
    ('Motim'),
    ('Posse e tráfico ilícito de armas de fogo'),
    ('Incitação à violência ou desobediência pública'),
    ('Vandalismo de bens públicos'),
    ('Corrupção passiva'),
    ('Corrupção ativa'),
    ('Peculato'),
    ('Peculato de uso'),
    ('Participação económica em negócio'),
    ('Concussão'),
    ('Tráfico de influências'),
    ('Tráfico de pessoas'),
    ('Traição à pátria'),
    ('Espionagem'),
    ('Atentado à segurança do Estado'),
    ('Alteração violenta do Estado de Direito'),
    ('Ofensa contra a honra de órgãos de soberania'),
    ('Falsificação de documentos'),
    ('Falsificação e contrafação de moeda'),
    ('Branqueamento de capitais'),
    ('Fraude fiscal e aduaneira'),
    ('Contrabando'),
    ('Especulação e infrações contra a economia')
ON CONFLICT (nome) DO NOTHING;

CREATE TABLE tbl_grupo (
    id   bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nome text NOT NULL UNIQUE
);
INSERT INTO tbl_grupo (nome)
VALUES ('Administradores')
ON CONFLICT (nome) DO NOTHING;
INSERT INTO tbl_grupo (nome)
VALUES ('Visitantes')
ON CONFLICT (nome) DO NOTHING;

create table tbl_permissao (
    id   bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nome_permissao varchar(50) NOT NULL UNIQUE
);
INSERT INTO tbl_permissao (nome_permissao) VALUES
    ('Aquisição (Desktop)'),
    ('Aquisição (Mobile)'),
    ('Busca nominal - Data de nascimento'),
    ('Busca nominal - Número de registo'),
    ('Busca nominal - Alcunha'),
    ('Busca nominal - Nome completo'),
    ('Busca nominal - Filiação'),
    ('Busca nominal - Número de auto'),
    ('Busca impressão digital (TP-TP)'),
    ('Busca impressão digital (TP-LP)'),
    ('Busca impressão digital (LP-LP)'),
    ('Relatório (Base de dados)'),
    ('Consulta de dados autorizados'),
    ('Editar Registos'),
    ('Apagar Registos'),
    ('Fazer comparação');
create table tbl_grupo_permissao (
    id_grupo      bigint NOT NULL REFERENCES tbl_grupo ON DELETE CASCADE,
    id_permissao  bigint NOT NULL REFERENCES tbl_permissao ON DELETE CASCADE,
    PRIMARY KEY (id_grupo, id_permissao)
);
INSERT INTO tbl_grupo_permissao (id_grupo, id_permissao)
SELECT g.id, p.id
FROM tbl_grupo AS g
CROSS JOIN tbl_permissao AS p
WHERE g.nome = 'Administradores';
INSERT INTO tbl_grupo_permissao (id_grupo, id_permissao)
SELECT g.id, p.id
FROM tbl_grupo AS g
CROSS JOIN tbl_permissao AS p
WHERE g.nome = 'Visitantes'
  AND p.nome_permissao = 'Consulta de dados autorizados'
ON CONFLICT (id_grupo, id_permissao) DO NOTHING;

create index idx_tbl_grupo_permissao_grupo ON tbl_grupo_permissao (id_grupo);
create index idx_tbl_grupo_permissao_permissao ON tbl_grupo_permissao (id_permissao);

-- clbBasesPesquisa
CREATE TABLE tbl_base_pesquisa (
    id   bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nome texto NOT NULL UNIQUE
);
INSERT INTO tbl_base_pesquisa (nome) VALUES
    ('Dedo Latente'), ('Palma latente'), ('Pessoa'), ('Rosto Latente');

-- cmbBoletim
CREATE TABLE tbl_tipo_boletim (
    id   bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nome texto NOT NULL UNIQUE
);
INSERT INTO tbl_tipo_boletim (nome) VALUES ('Cartão MZ'), ('Boletim Latente');

-- cmbImpressoes
CREATE TABLE tbl_tipo_impressao (
    id   bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nome texto NOT NULL UNIQUE
);
INSERT INTO tbl_tipo_impressao (nome) VALUES ('Somente dedos'), ('Dedos/Palmas');

-- cmbIsencoes
CREATE TABLE tbl_isencao (
    id   bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nome texto NOT NULL UNIQUE
);
INSERT INTO tbl_isencao (nome) VALUES
    ('Nenhuma'), ('Amputação'), ('Cicatriz / Bandagem'), ('Impossibilidade temporária');

-- cmbNacionalidade
CREATE TABLE tbl_nacionalidade (
    id   bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nome texto NOT NULL UNIQUE
);
INSERT INTO tbl_nacionalidade (nome) VALUES ('Moçambicana'), ('Outra');

-- ============================================================================
-- 2. DIVISÃO ADMINISTRATIVA E MORADA (ORIGINAIS)
-- ============================================================================

CREATE TABLE tbl_provincia (
    id   bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nome texto UNIQUE NOT NULL
);

CREATE TABLE tbl_distrito (
    id           bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_provincia bigint NOT NULL REFERENCES tbl_provincia,
    nome         texto NOT NULL,
    UNIQUE (id_provincia, nome)
);

CREATE TABLE tbl_posto (
    id          bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_distrito bigint NOT NULL REFERENCES tbl_distrito,
    nome        texto NOT NULL,
    UNIQUE (id_distrito, nome)
);

CREATE TABLE tbl_localidade (
    id       bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_posto bigint NOT NULL REFERENCES tbl_posto,
    nome     texto NOT NULL,
    UNIQUE (id_posto, nome)
);

-- Morada estruturada completa ou um único nível mais específico conhecido.
CREATE TABLE tbl_morada (
    id            bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_provincia  bigint REFERENCES tbl_provincia,
    id_distrito   bigint REFERENCES tbl_distrito,
    id_posto      bigint REFERENCES tbl_posto,
    id_localidade bigint REFERENCES tbl_localidade,
    residencia    texto,
    CHECK (num_nonnulls(id_provincia, id_distrito, id_posto, id_localidade) <= 1),
    CHECK (num_nonnulls(id_provincia, id_distrito, id_posto, id_localidade, residencia) > 0)
);

-- ============================================================================
-- 3. IDENTIDADE, OPERADORES, AUTENTICAÇÃO, SESSÃO E AUDITORIA
-- ============================================================================

CREATE TABLE tbl_operador (
    id                 bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    referencia_externa texto UNIQUE NOT NULL,
    nome               texto NOT NULL
);

CREATE TABLE tbl_usuario (
    id            bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    username      texto NOT NULL UNIQUE,
    password_hash texto NOT NULL,
    nome          texto NOT NULL,
    perfil        texto NOT NULL DEFAULT 'Consulta'
                  CHECK (perfil IN ('Consulta', 'Operador', 'Expert', 'Administrador', 'SuperAdmin')),
    id_grupo      bigint NOT NULL REFERENCES tbl_grupo ON DELETE RESTRICT,
    email         text,
    ativo         boolean NOT NULL DEFAULT true,
    id_operador   bigint REFERENCES tbl_operador ON DELETE SET NULL,
    ultimo_acesso timestamptz,
    criado_em     timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX idx_tbl_usuario_perfil ON tbl_usuario (perfil);
CREATE INDEX idx_tbl_usuario_id_grupo ON tbl_usuario (id_grupo);
CREATE INDEX idx_tbl_usuario_ativo  ON tbl_usuario (ativo);

CREATE TABLE tbl_usuario_grupo (
    id_usuario bigint NOT NULL REFERENCES tbl_usuario ON DELETE CASCADE,
    id_grupo   bigint NOT NULL REFERENCES tbl_grupo ON DELETE CASCADE,
    PRIMARY KEY (id_usuario, id_grupo)
);
CREATE INDEX idx_tbl_usuario_grupo_grupo ON tbl_usuario_grupo (id_grupo);

CREATE TABLE tbl_database_info (
    id          integer PRIMARY KEY CHECK (id = 1),
    database_id texto NOT NULL UNIQUE,
    criado_em   timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE tbl_sessao (
    id          bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    token       texto NOT NULL UNIQUE,
    id_usuario  bigint NOT NULL REFERENCES tbl_usuario ON DELETE CASCADE,
    criado_em   timestamptz NOT NULL DEFAULT now(),
    expira_em   timestamptz NOT NULL,
    autenticado boolean NOT NULL DEFAULT false,
    dispositivo text
);
CREATE INDEX idx_tbl_sessao_token   ON tbl_sessao (token);
CREATE UNIQUE INDEX uq_tbl_sessao_usuario_autenticada
    ON tbl_sessao (id_usuario)
    WHERE autenticado = true;
CREATE INDEX idx_tbl_sessao_expira  ON tbl_sessao (expira_em);

CREATE TABLE tbl_auditoria (
    id         bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_usuario bigint REFERENCES tbl_usuario ON DELETE SET NULL,
    username   text,
    acao       texto NOT NULL,
    detalhe    text,
    criado_em  timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX idx_tbl_auditoria_usuario ON tbl_auditoria (id_usuario);
CREATE INDEX idx_tbl_auditoria_data    ON tbl_auditoria (criado_em);
CREATE INDEX idx_tbl_auditoria_acao    ON tbl_auditoria (acao);

-- ============================================================================
-- 4. PESSOA, FICHA E BOLETIM (ORIGINAIS + COLUNAS DE WORKFLOW)
-- ============================================================================

CREATE TABLE tbl_pessoa (
    id        bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    criada_em timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE tbl_ficha (
    id               bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_pessoa        bigint NOT NULL REFERENCES tbl_pessoa,
    nome_completo    texto NOT NULL,
    id_sexo          bigint NOT NULL REFERENCES tbl_sexo,
    nascimento       date,
    naturalidade     texto,
    id_nacionalidade bigint REFERENCES tbl_nacionalidade,
    id_estado_civil  bigint REFERENCES tbl_estado_civil,
    id_morada        bigint REFERENCES tbl_morada,
    declarada_em     timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX ficha_pessoa ON tbl_ficha (id_pessoa);
CREATE INDEX idx_tbl_ficha_nome ON tbl_ficha (upper(nome_completo));

CREATE TABLE tbl_alcunha (
    id_ficha bigint NOT NULL REFERENCES tbl_ficha ON DELETE CASCADE,
    alcunha  texto NOT NULL,
    PRIMARY KEY (id_ficha, alcunha)
);

CREATE TABLE tbl_filiacao (
    id_ficha       bigint NOT NULL REFERENCES tbl_ficha ON DELETE CASCADE,
    vinculo        texto NOT NULL CHECK (vinculo IN ('Pai', 'Mãe')),
    nome_declarado texto NOT NULL,
    PRIMARY KEY (id_ficha, vinculo)
);

CREATE TABLE tbl_documento (
    id_ficha bigint NOT NULL REFERENCES tbl_ficha ON DELETE CASCADE,
    tipo     texto NOT NULL,
    numero   texto NOT NULL,
    PRIMARY KEY (id_ficha, tipo, numero)
);
CREATE INDEX consulta_documento ON tbl_documento (tipo, numero);

CREATE TABLE tbl_processo (
    id     bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    numero texto NOT NULL
);
CREATE INDEX idx_tbl_processo_numero ON tbl_processo (upper(numero));

CREATE TABLE tbl_auto (
    id     bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    numero texto NOT NULL
);
CREATE INDEX idx_tbl_auto_numero ON tbl_auto (upper(numero));

CREATE TABLE tbl_boletim (
    id                bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    numero_registo    texto UNIQUE NOT NULL,
    id_ficha          bigint NOT NULL REFERENCES tbl_ficha,
    id_operador       bigint NOT NULL REFERENCES tbl_operador,
    id_tipo_registo   bigint NOT NULL REFERENCES tbl_tipo_registo,
    procurado         boolean,
    id_processo       bigint REFERENCES tbl_processo,
    id_auto           bigint REFERENCES tbl_auto,
    id_tipo_boletim   bigint REFERENCES tbl_tipo_boletim,
    id_tipo_impressao bigint REFERENCES tbl_tipo_impressao,
    id_isencao        bigint REFERENCES tbl_isencao,
    adicionar_ulf     boolean NOT NULL DEFAULT false,
    status            texto NOT NULL DEFAULT 'Em Captura',
    workflow          text,
    submetido_em      timestamptz,
    criado_em         timestamptz NOT NULL DEFAULT now(),
    atualizado_em     timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX boletim_ficha ON tbl_boletim (id_ficha);
CREATE INDEX idx_tbl_boletim_status ON tbl_boletim (status);
CREATE INDEX idx_tbl_boletim_criado ON tbl_boletim (criado_em);

CREATE TABLE tbl_boletim_infraccao (
    id_boletim   bigint NOT NULL REFERENCES tbl_boletim ON DELETE CASCADE,
    id_infraccao bigint NOT NULL REFERENCES tbl_infraccao,
    PRIMARY KEY (id_boletim, id_infraccao)
);

CREATE TABLE tbl_boletim_base (
    id_boletim bigint NOT NULL REFERENCES tbl_boletim ON DELETE CASCADE,
    id_base    bigint NOT NULL REFERENCES tbl_base_pesquisa,
    PRIMARY KEY (id_boletim, id_base)
);

CREATE TABLE tbl_imagem (
    id            bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_boletim    bigint NOT NULL REFERENCES tbl_boletim ON DELETE CASCADE,
    slot          texto NOT NULL CHECK (slot IN ('FormMz', 'Foto', 'Foto1', 'Foto2', 'FaceFrontal', 'FaceEsq', 'FaceDir')),
    origem        texto NOT NULL CHECK (origem IN ('scanner', 'importacao', 'demonstracao', 'camera')),
    fonte         texto,
    chave_arquivo texto NOT NULL UNIQUE,
    sha256        text CHECK (sha256 ~ '^[a-f0-9]{64}$'),
    ppi           integer CHECK (ppi > 0),
    largura_px    integer CHECK (largura_px IS NULL OR largura_px > 0),
    altura_px     integer CHECK (altura_px IS NULL OR altura_px > 0),
    tamanho_bytes bigint CHECK (tamanho_bytes IS NULL OR tamanho_bytes >= 0),
    metadata      text,
    UNIQUE (id_boletim, slot)
);
CREATE INDEX idx_tbl_imagem_boletim ON tbl_imagem (id_boletim);

CREATE TABLE tbl_zona (
    id_imagem    bigint NOT NULL REFERENCES tbl_imagem ON DELETE CASCADE,
    classe       texto NOT NULL CHECK (classe IN ('ROI', 'AMARELA')),
    codigo       texto NOT NULL,
    codigo_pai   texto,
    x            numeric NOT NULL,
    y            numeric NOT NULL,
    largura      numeric NOT NULL CHECK (largura > 0),
    altura       numeric NOT NULL CHECK (altura > 0),
    angulo       numeric NOT NULL DEFAULT 0,
    seleccionada boolean NOT NULL DEFAULT false,
    PRIMARY KEY (id_imagem, classe, codigo)
);

-- ============================================================================
-- 5. PERÍCIA, WORKFLOW, COMPARAÇÃO BIOMÉTRICA E EDIÇÃO
-- ============================================================================

CREATE TABLE tbl_analise_pericia (
    id_boletim    bigint PRIMARY KEY REFERENCES tbl_boletim ON DELETE CASCADE,
    estado        texto NOT NULL,
    id_perito     bigint REFERENCES tbl_operador ON DELETE SET NULL,
    perito_nome   text,
    observacoes   text,
    concluido_em  timestamptz,
    atualizado_em timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX idx_tbl_analise_pericia_estado ON tbl_analise_pericia (estado);

CREATE TABLE tbl_historico_workflow (
    id             bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_boletim     bigint REFERENCES tbl_boletim ON DELETE SET NULL,
    numero_registo texto NOT NULL,
    origem         text,
    destino        text,
    evento         text,
    operador       text,
    servidor       text,
    data_hora      timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX idx_tbl_historico_workflow_boletim ON tbl_historico_workflow (id_boletim);
CREATE INDEX idx_tbl_historico_workflow_registo ON tbl_historico_workflow (numero_registo);

CREATE TABLE tbl_comparacao_biometrica (
    id             bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_boletim     bigint REFERENCES tbl_boletim ON DELETE SET NULL,
    numero_registo texto NOT NULL,
    posicao        integer NOT NULL,
    id_candidato   texto NOT NULL,
    estado_decisao texto NOT NULL,
    decisao        integer NOT NULL DEFAULT 0,
    score          integer NOT NULL DEFAULT 0,
    visualizado    boolean NOT NULL DEFAULT false,
    observacao     text,
    perito         text,
    atualizado_em  timestamptz NOT NULL DEFAULT now(),
    UNIQUE (numero_registo, posicao, id_candidato)
);
CREATE INDEX idx_tbl_comparacao_registo ON tbl_comparacao_biometrica (numero_registo);

CREATE TABLE tbl_edicao_impressao (
    id                   bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_boletim           bigint REFERENCES tbl_boletim ON DELETE SET NULL,
    numero_registo       texto NOT NULL,
    numero_dedo          integer NOT NULL,
    is_plano             boolean NOT NULL DEFAULT false,
    brilho               integer NOT NULL DEFAULT 0,
    contraste            integer NOT NULL DEFAULT 0,
    angulo_rotacao       numeric NOT NULL DEFAULT 0,
    isento               boolean NOT NULL DEFAULT false,
    motivo_isencao       text,
    preferencia_composta text,
    limite_minucia       integer NOT NULL DEFAULT 0,
    status               text,
    bbox_x               numeric NOT NULL DEFAULT 0,
    bbox_y               numeric NOT NULL DEFAULT 0,
    bbox_w               numeric NOT NULL DEFAULT 0,
    bbox_h               numeric NOT NULL DEFAULT 0,
    minucias_texto       text,
    perito               text,
    atualizado_em        timestamptz NOT NULL DEFAULT now(),
    UNIQUE (numero_registo, numero_dedo, is_plano)
);
CREATE INDEX idx_tbl_edicao_impressao_registo ON tbl_edicao_impressao (numero_registo);

CREATE TABLE tbl_filtro_favorito_pericia (
    id                bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nome              texto NOT NULL UNIQUE,
    id_usuario        bigint REFERENCES tbl_usuario ON DELETE SET NULL,
    id_filtro         text,
    dossier_filtro    text,
    tipo_filtro       text,
    data_filtro       text,
    prioridade_filtro text,
    utilizador_filtro text,
    estado_filtro     text,
    nota_filtro       text,
    criado_em         timestamptz NOT NULL DEFAULT now()
);

-- ============================================================================
-- 6. MÓDULO FACE EXPERT-busca e Comparacao facial
-- ============================================================================

CREATE TABLE tbl_face_expert_caso (
    id          bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    codigo      texto NOT NULL UNIQUE,
    tipo        texto NOT NULL,
    estado      texto NOT NULL,
    prioridade  texto NOT NULL,
    responsavel texto NOT NULL,
    origem      texto NOT NULL,
    identidades integer NOT NULL DEFAULT 0,
    criado_em   timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX idx_tbl_face_expert_caso_estado ON tbl_face_expert_caso (estado);

-- ============================================================================
-- 7. AQUISIÇÃO AO VIVO (DESKTOPAPP - AquisicaoStorageService)
-- ============================================================================

CREATE TABLE tbl_estacao_config (
    id             integer PRIMARY KEY CHECK (id = 1),
    nivel          texto NOT NULL,
    nome_unidade   texto NOT NULL,
    codigo_unidade texto NOT NULL UNIQUE,
    provincia      text,
    distrito       text,
    url_central    text,
    modo_offline   boolean NOT NULL DEFAULT false,
    modelo_scanner text,
    atualizado_em  timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE tbl_aquisicao_aovivo (
    id                      bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    numero_registo          texto NOT NULL UNIQUE,
    id_boletim              bigint REFERENCES tbl_boletim ON DELETE SET NULL,
    numero_cadastro         text,
    agente                  text,
    nivel_organico          text,
    nome_unidade            text,
    criado_em               timestamptz NOT NULL DEFAULT now(),
    estado_sincronizacao    texto NOT NULL,
    hash_integridade        text NOT NULL CHECK (hash_integridade ~ '^[a-f0-9]{64}$'),
    nome_completo           text,
    nome_pai                text,
    nome_mae                text,
    data_nascimento         text,
    nacionalidade           text,
    natural_de              text,
    provincia               text,
    distrito                text,
    posto_administrativo    text,
    localidade              text,
    numero_bi               text,
    residencia              text,
    sexo                    text,
    estado_civil            text,
    local_trabalho          text,
    entidade_identificadora text,
    data_identificacao      text,
    endereco_trabalho       text,
    motivo_boletim          text
);
CREATE INDEX idx_tbl_aquisicao_aovivo_sync ON tbl_aquisicao_aovivo (estado_sincronizacao);

CREATE TABLE tbl_aquisicao_imagem (
    id              bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_aquisicao    bigint NOT NULL REFERENCES tbl_aquisicao_aovivo ON DELETE CASCADE,
    etapa           texto NOT NULL,
    codigo_slot     texto NOT NULL,
    caminho_arquivo texto NOT NULL,
    hash_sha256     text NOT NULL CHECK (hash_sha256 ~ '^[a-f0-9]{64}$'),
    qualidade       integer NOT NULL,
    origem          text,
    capturada_em    timestamptz NOT NULL DEFAULT now(),
    UNIQUE (id_aquisicao, codigo_slot)
);

-- ============================================================================
-- 8. OCORRÊNCIAS MOBILE (MOBILEAPP + APISERVER + WEBAPP)
-- ============================================================================

CREATE TABLE tbl_ocorrencia (
    id                    texto PRIMARY KEY,
    tipo                  text,
    titulo                text,
    id_boletim            bigint REFERENCES tbl_boletim ON DELETE SET NULL,
    numero_registo        text,
    unidade               text,
    observacoes           text,
    latitude              double precision,
    longitude             double precision,
    precisao_metros       double precision,
    prioridade            texto NOT NULL DEFAULT 'Normal',
    foto_nome             text,
    foto_path             text,
    foto_tamanho_bytes    bigint,
    status                texto NOT NULL DEFAULT 'Pendente de Revisão',
    id_usuario            bigint REFERENCES tbl_usuario ON DELETE SET NULL,
    username              text,
    criado_em_dispositivo timestamptz,
    recebido_em           timestamptz NOT NULL DEFAULT now(),
    atualizado_em         timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX idx_tbl_ocorrencia_status  ON tbl_ocorrencia (status);
CREATE INDEX idx_tbl_ocorrencia_usuario ON tbl_ocorrencia (id_usuario);
CREATE INDEX idx_tbl_ocorrencia_registo ON tbl_ocorrencia (numero_registo);

CREATE TABLE tbl_ocorrencia_evento (
    id            bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_ocorrencia texto NOT NULL REFERENCES tbl_ocorrencia ON DELETE CASCADE,
    status        texto NOT NULL,
    detalhe       text,
    id_usuario    bigint REFERENCES tbl_usuario ON DELETE SET NULL,
    username      text,
    criado_em     timestamptz NOT NULL DEFAULT now()
);
CREATE INDEX idx_tbl_ocorrencia_evento_ocorrencia ON tbl_ocorrencia_evento (id_ocorrencia);

-- ============================================================================
-- 9. FUNÇÕES E TRIGGERS DE INTEGRIDADE
-- ============================================================================

CREATE FUNCTION bloquear_remocao() RETURNS trigger
LANGUAGE plpgsql SET search_path = sibinac, pg_catalog AS $$
BEGIN
    UPDATE tbl_boletim SET id_ficha = id_ficha WHERE id = OLD.id_boletim;
    IF TG_OP = 'DELETE' THEN RETURN OLD; END IF;
    RETURN NEW;
END $$;

CREATE TRIGGER proteger_lista
    BEFORE DELETE OR UPDATE ON tbl_boletim_infraccao
    FOR EACH ROW EXECUTE FUNCTION bloquear_remocao();

CREATE FUNCTION verificar_lista() RETURNS trigger
LANGUAGE plpgsql SET search_path = sibinac, pg_catalog AS $$
BEGIN
    IF EXISTS (SELECT 1 FROM tbl_boletim WHERE id = NEW.id)
       AND NOT EXISTS (SELECT 1 FROM tbl_boletim_infraccao WHERE id_boletim = NEW.id)
    THEN
        RAISE EXCEPTION 'O boletim % exige pelo menos uma infracção ou ocorrência', NEW.id
            USING ERRCODE = '23514';
    END IF;
    RETURN NULL;
END $$;

CREATE CONSTRAINT TRIGGER exigir_infraccao
    AFTER INSERT OR UPDATE ON tbl_boletim
    DEFERRABLE INITIALLY DEFERRED
    FOR EACH ROW EXECUTE FUNCTION verificar_lista();

CREATE FUNCTION verificar_remocao() RETURNS trigger
LANGUAGE plpgsql SET search_path = sibinac, pg_catalog AS $$
BEGIN
    IF EXISTS (SELECT 1 FROM tbl_boletim WHERE id = OLD.id_boletim)
       AND NOT EXISTS (SELECT 1 FROM tbl_boletim_infraccao WHERE id_boletim = OLD.id_boletim)
    THEN
        RAISE EXCEPTION 'O boletim não pode perder a última infracção'
            USING ERRCODE = '23514';
    END IF;
    RETURN NULL;
END $$;

CREATE CONSTRAINT TRIGGER validar_remocao
    AFTER DELETE OR UPDATE ON tbl_boletim_infraccao
    DEFERRABLE INITIALLY DEFERRED
    FOR EACH ROW EXECUTE FUNCTION verificar_remocao();

CREATE FUNCTION atualizar_timestamp_modificacao() RETURNS trigger
LANGUAGE plpgsql SET search_path = sibinac, pg_catalog AS $$
BEGIN
    NEW.atualizado_em = now();
    RETURN NEW;
END $$;

CREATE FUNCTION sincronizar_grupo_primario_usuario() RETURNS trigger
LANGUAGE plpgsql SET search_path = sibinac, pg_catalog AS $$
BEGIN
    INSERT INTO tbl_usuario_grupo (id_usuario, id_grupo)
    VALUES (NEW.id, NEW.id_grupo)
    ON CONFLICT (id_usuario, id_grupo) DO NOTHING;
    RETURN NEW;
END $$;

CREATE TRIGGER trg_usuario_grupo_inserido
    AFTER INSERT ON tbl_usuario
    FOR EACH ROW EXECUTE FUNCTION sincronizar_grupo_primario_usuario();

CREATE TRIGGER trg_usuario_grupo_primario_atualizado
    AFTER UPDATE OF id_grupo ON tbl_usuario
    FOR EACH ROW EXECUTE FUNCTION sincronizar_grupo_primario_usuario();

CREATE TRIGGER trg_boletim_atualizado_em
    BEFORE UPDATE ON tbl_boletim
    FOR EACH ROW EXECUTE FUNCTION atualizar_timestamp_modificacao();

CREATE TRIGGER trg_analise_pericia_atualizado_em
    BEFORE UPDATE ON tbl_analise_pericia
    FOR EACH ROW EXECUTE FUNCTION atualizar_timestamp_modificacao();

CREATE TRIGGER trg_estacao_config_atualizado_em
    BEFORE UPDATE ON tbl_estacao_config
    FOR EACH ROW EXECUTE FUNCTION atualizar_timestamp_modificacao();

CREATE TRIGGER trg_ocorrencia_atualizado_em
    BEFORE UPDATE ON tbl_ocorrencia
    FOR EACH ROW EXECUTE FUNCTION atualizar_timestamp_modificacao();

-- ============================================================================
-- 10. VISTAS (ORIGINAL vw_captura + vw_fila_operacional)
-- ============================================================================

CREATE VIEW vw_captura AS
SELECT
    b.id, b.numero_registo, b.criado_em, b.submetido_em, b.status, b.workflow,
    b.atualizado_em, b.id_operador, f.id_pessoa, f.id AS id_ficha,
    tr.nome AS tipo_registo, b.procurado, f.nome_completo, s.nome AS sexo,
    f.nascimento, f.naturalidade, n.nome AS nacionalidade, ec.nome AS estado_civil,
    pv.nome AS provincia, d.nome AS distrito, po.nome AS posto_administrativo,
    l.nome AS localidade, m.residencia,
    pr.numero AS numero_processo, au.numero AS numero_auto,
    tb.nome AS tipo_boletim, ti.nome AS impressoes, ie.nome AS isencao,
    b.adicionar_ulf,
    (SELECT nome_declarado FROM tbl_filiacao WHERE id_ficha = f.id AND vinculo = 'Pai') AS nome_pai,
    (SELECT nome_declarado FROM tbl_filiacao WHERE id_ficha = f.id AND vinculo = 'Mãe') AS nome_mae,
    ARRAY(SELECT alcunha FROM tbl_alcunha WHERE id_ficha = f.id ORDER BY 1) AS alcunhas,
    ARRAY(SELECT numero FROM tbl_documento WHERE id_ficha = f.id AND tipo = 'BI' ORDER BY 1) AS numeros_bi,
    ARRAY(SELECT i.nome FROM tbl_boletim_infraccao a JOIN tbl_infraccao i ON i.id = a.id_infraccao WHERE a.id_boletim = b.id ORDER BY 1) AS infraccoes,
    ARRAY(SELECT bp.nome FROM tbl_boletim_base a JOIN tbl_base_pesquisa bp ON bp.id = a.id_base WHERE a.id_boletim = b.id ORDER BY 1) AS bases
FROM tbl_boletim b
JOIN tbl_ficha f           ON f.id = b.id_ficha
JOIN tbl_sexo s            ON s.id = f.id_sexo
JOIN tbl_tipo_registo tr   ON tr.id = b.id_tipo_registo
LEFT JOIN tbl_nacionalidade n  ON n.id = f.id_nacionalidade
LEFT JOIN tbl_estado_civil ec  ON ec.id = f.id_estado_civil
LEFT JOIN tbl_morada m         ON m.id = f.id_morada
LEFT JOIN tbl_localidade l     ON l.id = m.id_localidade
LEFT JOIN tbl_posto po         ON po.id = coalesce(l.id_posto, m.id_posto)
LEFT JOIN tbl_distrito d       ON d.id = coalesce(po.id_distrito, m.id_distrito)
LEFT JOIN tbl_provincia pv     ON pv.id = coalesce(d.id_provincia, m.id_provincia)
LEFT JOIN tbl_processo pr      ON pr.id = b.id_processo
LEFT JOIN tbl_auto au          ON au.id = b.id_auto
LEFT JOIN tbl_tipo_boletim tb  ON tb.id = b.id_tipo_boletim
LEFT JOIN tbl_tipo_impressao ti ON ti.id = b.id_tipo_impressao
LEFT JOIN tbl_isencao ie       ON ie.id = b.id_isencao;

CREATE VIEW vw_fila_operacional AS
SELECT
    b.id AS id_boletim,
    b.numero_registo,
    b.status,
    b.criado_em,
    b.submetido_em,
    f.nome_completo,
    tr.nome AS tipo_registo,
    pr.numero AS numero_processo,
    au.numero AS numero_auto,
    ap.estado AS estado_pericia,
    ap.perito_nome,
    ap.concluido_em
FROM tbl_boletim b
JOIN tbl_ficha f         ON f.id = b.id_ficha
JOIN tbl_tipo_registo tr ON tr.id = b.id_tipo_registo
LEFT JOIN tbl_processo pr ON pr.id = b.id_processo
LEFT JOIN tbl_auto au     ON au.id = b.id_auto
LEFT JOIN tbl_analise_pericia ap ON ap.id_boletim = b.id;

COMMIT;