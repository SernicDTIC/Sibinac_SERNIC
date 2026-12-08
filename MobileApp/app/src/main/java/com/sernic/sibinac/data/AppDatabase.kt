package com.sernic.sibinac.data

import android.content.ContentValues
import android.content.Context
import android.database.sqlite.SQLiteDatabase
import android.database.sqlite.SQLiteOpenHelper

class AppDatabase(context: Context) : SQLiteOpenHelper(context, "sibinac_mobile.db", null, 2) {

    override fun onCreate(db: SQLiteDatabase) {
        db.execSQL(
            """
            CREATE TABLE ocorrencias (
                id TEXT PRIMARY KEY,
                tipo TEXT,
                titulo TEXT NOT NULL,
                numero_registo TEXT,
                unidade TEXT,
                observacoes TEXT NOT NULL,
                latitude REAL,
                longitude REAL,
                precisao_metros REAL,
                prioridade TEXT NOT NULL,
                foto_path TEXT,
                foto_nome TEXT,
                criado_em_dispositivo TEXT,
                status_local TEXT NOT NULL,
                sincronizado INTEGER NOT NULL DEFAULT 0,
                server_status TEXT,
                tentativas INTEGER NOT NULL DEFAULT 0,
                last_error TEXT,
                criado_em TEXT NOT NULL
            );
            CREATE INDEX idx_ocorrencias_sync ON ocorrencias(sincronizado, criado_em);

            CREATE TABLE cache_consultas (
                chave TEXT PRIMARY KEY,
                payload TEXT NOT NULL,
                atualizado_em TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS definicoes (
                chave TEXT PRIMARY KEY,
                valor TEXT NOT NULL
            );
            """.trimIndent()
        )
    }

    override fun onUpgrade(db: SQLiteDatabase, oldVersion: Int, newVersion: Int) {
        // Garante todas as tabelas em instalações antigas (ex.: BD v1 sem
        // a tabela 'definicoes' usada por tema/texto/sincronização).
        db.execSQL(
            """
            CREATE TABLE IF NOT EXISTS ocorrencias (
                id TEXT PRIMARY KEY,
                tipo TEXT,
                titulo TEXT NOT NULL,
                numero_registo TEXT,
                unidade TEXT,
                observacoes TEXT NOT NULL,
                latitude REAL,
                longitude REAL,
                precisao_metros REAL,
                prioridade TEXT NOT NULL,
                foto_path TEXT,
                foto_nome TEXT,
                criado_em_dispositivo TEXT,
                status_local TEXT NOT NULL,
                sincronizado INTEGER NOT NULL DEFAULT 0,
                server_status TEXT,
                tentativas INTEGER NOT NULL DEFAULT 0,
                last_error TEXT,
                criado_em TEXT NOT NULL
            );
            CREATE INDEX IF NOT EXISTS idx_ocorrencias_sync ON ocorrencias(sincronizado, criado_em);
            CREATE TABLE IF NOT EXISTS cache_consultas (
                chave TEXT PRIMARY KEY,
                payload TEXT NOT NULL,
                atualizado_em TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS definicoes (
                chave TEXT PRIMARY KEY,
                valor TEXT NOT NULL
            );
            """.trimIndent()
        )
    }

    @Synchronized
    fun guardarOcorrencia(item: OcorrenciaEnvio) {
        val values = ContentValues().apply {
            put("id", item.id)
            put("tipo", item.tipo)
            put("titulo", item.titulo)
            put("numero_registo", item.numeroRegisto)
            put("unidade", item.unidade)
            put("observacoes", item.observacoes)
            put("latitude", item.latitude)
            put("longitude", item.longitude)
            put("precisao_metros", item.precisaoMetros)
            put("prioridade", item.prioridade)
            put("foto_path", item.fotoPath)
            put("foto_nome", item.fotoNome)
            put("criado_em_dispositivo", item.criadoEmDispositivo)
            put("status_local", "Pendente de Sincronização")
            put("sincronizado", 0)
            putNull("server_status")
            put("tentativas", 0)
            putNull("last_error")
            put("criado_em", item.criadoEmDispositivo)
        }
        writableDatabase.insertWithOnConflict("ocorrencias", null, values, SQLiteDatabase.CONFLICT_REPLACE)
    }

    @Synchronized
    fun marcarSincronizado(id: String, statusServidor: String?) {
        val values = ContentValues().apply {
            put("sincronizado", 1)
            put("status_local", "Sincronizado")
            put("server_status", statusServidor ?: "Pendente de Revisão")
            putNull("last_error")
        }
        writableDatabase.update("ocorrencias", values, "id = ?", arrayOf(id))
    }

    @Synchronized
    fun registarErro(id: String, erro: String) {
        readableDatabase.rawQuery("SELECT tentativas FROM ocorrencias WHERE id = ?", arrayOf(id)).use { cursor ->
            val tentativas = if (cursor.moveToFirst()) cursor.getInt(0) + 1 else 1
            val values = ContentValues().apply {
                put("tentativas", tentativas)
                put("last_error", erro.take(500))
            }
            writableDatabase.update("ocorrencias", values, "id = ?", arrayOf(id))
        }
    }

    @Synchronized
    fun listarOcorrencias(): List<Map<String, Any?>> {
        val lista = mutableListOf<Map<String, Any?>>()
        readableDatabase.rawQuery(
            """
            SELECT * FROM ocorrencias
            ORDER BY sincronizado ASC, criado_em DESC
            """.trimIndent(), null
        ).use { cursor ->
            while (cursor.moveToNext()) {
                val item = mutableMapOf<String, Any?>()
                for (i in 0 until cursor.columnCount) {
                    item[cursor.getColumnName(i)] = if (cursor.isNull(i)) null else cursor.getString(i)
                }
                lista.add(item)
            }
        }
        return lista
    }

    @Synchronized
    fun contarPendentes(): Int {
        readableDatabase.rawQuery("SELECT COUNT(*) FROM ocorrencias WHERE sincronizado = 0", null).use { cursor ->
            return if (cursor.moveToFirst()) cursor.getInt(0) else 0
        }
    }

    @Synchronized
    fun guardarCache(chave: String, payload: String) {
        val values = ContentValues().apply {
            put("chave", chave)
            put("payload", payload)
            put("atualizado_em", java.time.Instant.now().toString())
        }
        writableDatabase.insertWithOnConflict("cache_consultas", null, values, SQLiteDatabase.CONFLICT_REPLACE)
    }

    @Synchronized
    fun lerCache(chave: String): String? {
        readableDatabase.rawQuery("SELECT payload FROM cache_consultas WHERE chave = ?", arrayOf(chave)).use { cursor ->
            return if (cursor.moveToFirst()) cursor.getString(0) else null
        }
    }

    @Synchronized
    fun limparCache() {
        writableDatabase.delete("cache_consultas", null, null)
    }

    // ------------------------------------------------------------------
    // Definições da aplicação (persistidas em SQLite)
    // ------------------------------------------------------------------

    @Synchronized
    fun obterDefinicao(chave: String, predefinicao: String = ""): String {
        readableDatabase.rawQuery("SELECT valor FROM definicoes WHERE chave = ?", arrayOf(chave)).use { cursor ->
            return if (cursor.moveToFirst()) cursor.getString(0) else predefinicao
        }
    }

    @Synchronized
    fun gravarDefinicao(chave: String, valor: String) {
        val values = ContentValues().apply {
            put("chave", chave)
            put("valor", valor)
        }
        writableDatabase.insertWithOnConflict("definicoes", null, values, SQLiteDatabase.CONFLICT_REPLACE)
    }
}
