package com.sernic.sibinac.data

import android.content.Context

data class Usuario(
    val id: Int,
    val username: String,
    val nome: String?,
    val nomeExibicao: String,
    val perfil: String?,
    val email: String?,
    val nivel: Int,
    val nivelNome: String
)

data class OcorrenciaEnvio(
    val id: String,
    val tipo: String?,
    val titulo: String,
    val numeroRegisto: String?,
    val unidade: String?,
    val observacoes: String,
    val latitude: Double?,
    val longitude: Double?,
    val precisaoMetros: Double?,
    val prioridade: String,
    val criadoEmDispositivo: String,
    val fotoPath: String?,
    val fotoNome: String?
)

data class LocalizacaoData(
    val latitude: Double,
    val longitude: Double,
    val precisaoMetros: Float?
)

class Prefs(context: Context) {
    private val prefs = context.getSharedPreferences("sibinac_mobile", Context.MODE_PRIVATE)

    var serverUrl: String
        get() {
            val guardado = prefs.getString("server_url", null)
            // 10.0.2.2 só funciona no emulador — num telemóvel físico é preciso o IP da rede local
            return if (guardado.isNullOrBlank() || guardado.contains("10.0.2.2"))
                "http://192.168.1.140:5080"
            else guardado.trim().trimEnd('/')
        }
        set(value) = prefs.edit().putString("server_url", value.trim().trimEnd('/')).apply()

    var token: String?
        get() = prefs.getString("token", null)
        set(value) = prefs.edit().putString("token", value).apply()

    var usuarioJson: String?
        get() = prefs.getString("usuario_json", null)
        set(value) = prefs.edit().putString("usuario_json", value).apply()

    var ultimoUsername: String
        get() = prefs.getString("ultimo_username", "") ?: ""
        set(value) = prefs.edit().putString("ultimo_username", value).apply()

    var biometriaAtivo: Boolean
        get() = prefs.getBoolean("biometria_ativo", false)
        set(value) = prefs.edit().putBoolean("biometria_ativo", value).apply()

    fun limparSessao() {
        token = null
        usuarioJson = null
    }
}
