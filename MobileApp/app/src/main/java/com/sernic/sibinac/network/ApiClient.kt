package com.sernic.sibinac.network

import com.sernic.sibinac.data.OcorrenciaEnvio
import com.sernic.sibinac.data.Prefs
import com.sernic.sibinac.data.Usuario
import java.io.File
import java.io.IOException
import java.net.URLEncoder
import java.util.concurrent.TimeUnit
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.withContext
import okhttp3.MediaType.Companion.toMediaType
import okhttp3.MediaType.Companion.toMediaTypeOrNull
import okhttp3.MultipartBody
import okhttp3.OkHttpClient
import okhttp3.Request
import okhttp3.RequestBody.Companion.asRequestBody
import okhttp3.RequestBody.Companion.toRequestBody
import org.json.JSONObject

class ApiException(message: String, val status: Int = 0) : Exception(message)
class SessaoExpiradaException : Exception("Sessão inválida ou expirada.")

class ApiClient(
    private val prefs: Prefs,
    private val onSessaoExpirada: () -> Unit = {}
) {
    private val client = OkHttpClient.Builder()
        .connectTimeout(15, TimeUnit.SECONDS)
        .readTimeout(30, TimeUnit.SECONDS)
        .writeTimeout(60, TimeUnit.SECONDS)
        .build()

    val temToken: Boolean get() = !prefs.token.isNullOrBlank()

    private fun url(path: String): String {
        val base = prefs.serverUrl.trim().trimEnd('/')
        return if (path.startsWith("/")) base + path else "$base/$path"
    }

    private fun Request.Builder.comAutenticacao(): Request.Builder {
        prefs.token?.let { header("Authorization", "Bearer $it") }
        return this
    }

    private suspend fun executar(request: Request, notificar401: Boolean = true): JSONObject = withContext(Dispatchers.IO) {
        client.newCall(request).execute().use { response ->
            val corpo = response.body?.string().orEmpty()
            val json = try {
                if (corpo.isBlank()) JSONObject() else JSONObject(corpo)
            } catch (e: Exception) {
                throw ApiException("Resposta inválida do servidor.", response.code)
            }

            if (response.code == 401 && notificar401) {
                prefs.limparSessao()
                onSessaoExpirada()
                throw SessaoExpiradaException()
            }

            val sucesso = if (json.has("success")) json.optBoolean("success") else response.isSuccessful
            if (!response.isSuccessful || !sucesso) {
                throw ApiException(json.optString("erro", "Erro ${response.code}"), response.code)
            }
            json
        }
    }

    private fun jsonBody(json: JSONObject): okhttp3.RequestBody =
        json.toString().toRequestBody("application/json".toMediaType())

    suspend fun login(username: String, password: String): Pair<String, Usuario> {
        val payload = JSONObject().put("username", username).put("password", password)
        val request = Request.Builder()
            .url(url("/api/auth/login"))
            .post(jsonBody(payload))
            .header("Content-Type", "application/json")
            .build()

        val resposta = executar(request, notificar401 = false)
        val token = resposta.getString("token")
        val usuarioJson = resposta.getJSONObject("usuario")
        val usuario = Usuario(
            id = usuarioJson.optInt("id"),
            username = usuarioJson.optString("username"),
            nome = usuarioJson.optString("nome").ifBlank { null },
            nomeExibicao = usuarioJson.optString("nomeExibicao", usuarioJson.optString("username")),
            perfil = usuarioJson.optString("perfil").ifBlank { null },
            email = usuarioJson.optString("email").ifBlank { null },
            nivel = usuarioJson.optInt("nivel"),
            nivelNome = usuarioJson.optString("nivelNome")
        )
        return token to usuario
    }

    suspend fun me(): Usuario? {
        val request = Request.Builder()
            .url(url("/api/auth/me"))
            .get()
            .comAutenticacao()
            .build()
        val resposta = executar(request)
        if (!resposta.optBoolean("autenticado")) return null
        val u = resposta.optJSONObject("usuario") ?: return null
        return Usuario(
            id = u.optInt("id"),
            username = u.optString("username"),
            nome = u.optString("nome").ifBlank { null },
            nomeExibicao = u.optString("nomeExibicao", u.optString("username")),
            perfil = u.optString("perfil").ifBlank { null },
            email = u.optString("email").ifBlank { null },
            nivel = u.optInt("nivel"),
            nivelNome = u.optString("nivelNome")
        )
    }

    suspend fun logout() {
        val request = Request.Builder()
            .url(url("/api/auth/logout"))
            .post("{}".toRequestBody("application/json".toMediaType()))
            .header("Content-Type", "application/json")
            .comAutenticacao()
            .build()
        try { executar(request, notificar401 = false) } catch (_: Exception) { }
    }

    suspend fun pesquisar(filtros: Map<String, String>): JSONObject {
        val query = filtros.entries
            .filter { it.value.isNotBlank() }
            .joinToString("&") { "${it.key}=${URLEncoder.encode(it.value, "UTF-8")}" }
        val request = Request.Builder()
            .url(url("/api/registos/pesquisa?$query"))
            .get()
            .comAutenticacao()
            .build()
        return executar(request)
    }

    suspend fun detalheRegisto(numeroRegisto: String): JSONObject {
        val nr = URLEncoder.encode(numeroRegisto, "UTF-8").replace("+", "%20")
        val request = Request.Builder()
            .url(url("/api/registos/$nr"))
            .get()
            .comAutenticacao()
            .build()
        return executar(request)
    }

    suspend fun dashboard(): JSONObject {
        val request = Request.Builder()
            .url(url("/api/dashboard"))
            .get()
            .comAutenticacao()
            .build()
        return executar(request)
    }

    suspend fun alertas(limite: Int = 50): JSONObject {
        val request = Request.Builder()
            .url(url("/api/mobile/alertas?limite=$limite"))
            .get()
            .comAutenticacao()
            .build()
        return executar(request)
    }

    suspend fun ocorrencias(): JSONObject {
        val request = Request.Builder()
            .url(url("/api/mobile/ocorrencias?limite=100"))
            .get()
            .comAutenticacao()
            .build()
        return executar(request)
    }

    suspend fun ocorrencia(id: String): JSONObject {
        val request = Request.Builder()
            .url(url("/api/mobile/ocorrencias/$id"))
            .get()
            .comAutenticacao()
            .build()
        return executar(request)
    }

    suspend fun estadoRegisto(numeroRegisto: String): JSONObject {
        val nr = URLEncoder.encode(numeroRegisto, "UTF-8").replace("+", "%20")
        val request = Request.Builder()
            .url(url("/api/mobile/registos/$nr/estado"))
            .get()
            .comAutenticacao()
            .build()
        return executar(request)
    }

    suspend fun criarOcorrencia(item: OcorrenciaEnvio): JSONObject {
        val builder = MultipartBody.Builder()
            .setType(MultipartBody.FORM)
            .addFormDataPart("id", item.id)
            .addFormDataPart("tipo", item.tipo.orEmpty())
            .addFormDataPart("titulo", item.titulo)
            .addFormDataPart("numeroRegisto", item.numeroRegisto.orEmpty())
            .addFormDataPart("unidade", item.unidade.orEmpty())
            .addFormDataPart("observacoes", item.observacoes)
            .addFormDataPart("prioridade", item.prioridade)
            .addFormDataPart("criadoEmDispositivo", item.criadoEmDispositivo)

        item.latitude?.let { builder.addFormDataPart("latitude", it.toString()) }
        item.longitude?.let { builder.addFormDataPart("longitude", it.toString()) }
        item.precisaoMetros?.let { builder.addFormDataPart("precisaoMetros", it.toString()) }

        val foto = item.fotoPath?.let(::File)?.takeIf { it.exists() && it.length() > 0 }
        if (foto != null) {
            val mime = when (foto.extension.lowercase()) {
                "png" -> "image/png"
                "webp" -> "image/webp"
                "gif" -> "image/gif"
                "bmp" -> "image/bmp"
                else -> "image/jpeg"
            }
            builder.addFormDataPart(
                "foto",
                item.fotoNome ?: foto.name,
                foto.asRequestBody(mime.toMediaType())
            )
        }

        val request = Request.Builder()
            .url(url("/api/mobile/ocorrencias"))
            .post(builder.build())
            .comAutenticacao()
            .build()
        return executar(request)
    }

    /** URL autenticada de uma imagem do boletim (o servidor aceita ?token=). */
    fun urlImagem(numeroRegisto: String, slot: String): String? {
        val token = prefs.token ?: return null
        val nr = URLEncoder.encode(numeroRegisto, "UTF-8").replace("+", "%20")
        return url("/api/imagens/$nr/$slot?token=$token")
    }

    /** Devolve os bytes da fotografia da ocorrência, ou null se não existir/acessível. */
    suspend fun fotoOcorrencia(id: String): ByteArray? = withContext(Dispatchers.IO) {
        val request = Request.Builder()
            .url(url("/api/mobile/ocorrencias/$id/foto"))
            .get()
            .comAutenticacao()
            .build()
        try {
            client.newCall(request).execute().use { response ->
                if (!response.isSuccessful) null else response.body?.bytes()
            }
        } catch (_: Exception) {
            null
        }
    }

    /** Envia o relatório de crash para o servidor (best-effort, não lança excepções). */
    suspend fun reportarCrash(relatorio: String, dispositivo: String?) {
        try {
            val payload = JSONObject()
                .put("relatorio", relatorio.take(8000))
                .put("dispositivo", dispositivo.orEmpty())
            val request = Request.Builder()
                .url(url("/api/mobile/crash"))
                .post(jsonBody(payload))
                .header("Content-Type", "application/json")
                .comAutenticacao()
                .build()
            executar(request, notificar401 = false)
        } catch (_: Exception) { }
    }

    suspend fun alterarEstadoOcorrencia(id: String, status: String, detalhe: String?): JSONObject {
        val payload = JSONObject()
            .put("status", status)
            .put("detalhe", detalhe.orEmpty())
        val request = Request.Builder()
            .url(url("/api/mobile/ocorrencias/$id/estado"))
            .post(jsonBody(payload))
            .header("Content-Type", "application/json")
            .comAutenticacao()
            .build()
        return executar(request)
    }
}
