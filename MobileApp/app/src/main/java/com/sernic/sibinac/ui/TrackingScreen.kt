package com.sernic.sibinac.ui

import android.view.View
import android.widget.Button
import android.widget.EditText
import android.widget.TextView
import com.sernic.sibinac.R
import com.sernic.sibinac.data.AppDatabase
import com.sernic.sibinac.network.ApiClient
import com.sernic.sibinac.network.ApiException
import java.io.IOException
import kotlinx.coroutines.CoroutineScope
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext
import org.json.JSONArray
import org.json.JSONObject

class TrackingScreen(
    root: View,
    private val api: ApiClient,
    private val db: AppDatabase,
    private val scope: CoroutineScope
) {
    private val edtNumero = root.findViewById<EditText>(R.id.edtNumeroRegistoEstado)
    private val btnConsultar = root.findViewById<Button>(R.id.btnConsultarEstado)
    private val cardResultado = root.findViewById<View>(R.id.cardEstadoResultado)
    private val txtEstado = root.findViewById<TextView>(R.id.txtEstado)

    init {
        UiStyle.aplicarCartao(txtEstado, UiStyle.CARD_WHITE, UiStyle.BORDER_LIGHT, 16f, 1f, 3f)
        txtEstado.setTextColor(UiStyle.TEXT_DARK)
        btnConsultar.setOnClickListener { consultar() }
    }

    fun consultar() {
        val numero = edtNumero.text.toString().trim()
        if (numero.isBlank()) {
            txtEstado.text = "Introduza um número de registo."
            return
        }

        cardResultado.visibility = View.VISIBLE
        btnConsultar.isEnabled = false
        txtEstado.text = "A consultar estado…"
        scope.launch {
            try {
                val resposta = withContext(Dispatchers.IO) { api.estadoRegisto(numero) }
                val estado = resposta.optJSONObject("estado") ?: JSONObject()
                withContext(Dispatchers.IO) { db.guardarCache("estado:$numero", estado.toString()) }
                txtEstado.text = formatarEstado(estado, online = true)
            } catch (e: ApiException) {
                mostrarCache(numero, e.message ?: "Registo não encontrado.")
            } catch (e: IOException) {
                mostrarCache(numero, "Sem ligação — a mostrar cache local.")
            } catch (e: Exception) {
                mostrarCache(numero, e.message ?: "Falha ao consultar estado.")
            } finally {
                btnConsultar.isEnabled = true
            }
        }
    }

    private suspend fun mostrarCache(numero: String, erro: String) {
        val cache = withContext(Dispatchers.IO) {
            runCatching { db.lerCache("estado:$numero") }.getOrNull()
        }
        if (!cache.isNullOrBlank()) {
            try {
                txtEstado.text = formatarEstado(JSONObject(cache), online = false) + "\n\n($erro)"
                return
            } catch (_: Exception) { }
        }
        txtEstado.text = erro
    }

    private fun formatarEstado(estado: JSONObject, online: Boolean): String {
        val pessoa = estado.optJSONObject("pessoa") ?: JSONObject()
        val boletim = estado.optJSONObject("boletim")
        val ocorrencias = estado.optJSONArray("ocorrencias") ?: JSONArray()

        return buildString {
            appendLine("REGISTO: ${pessoa.optString("numero_registo")}")
            appendLine("Nome: ${pessoa.optString("nome_completo").ifBlank { "—" }}")
            appendLine("BI: ${pessoa.optString("numero_bi").ifBlank { "—" }}")
            appendLine("Procurado: ${pessoa.optString("procurado").ifBlank { "—" }}")
            appendLine(
                "Estado do boletim: ${
                    estado.optString("estado").ifBlank {
                        boletim?.optString("status")?.ifBlank { "Em Captura" } ?: "Em Captura"
                    }
                }"
            )
            appendLine("Capturado em: ${pessoa.optString("capturado_em").ifBlank { "—" }}")
            appendLine("Submetido em: ${boletim?.optString("submetido_em")?.ifBlank { "—" } ?: "—"}")
            appendLine("\nOcorrências associadas: ${ocorrencias.length()}")
            for (i in 0 until ocorrencias.length()) {
                val o = ocorrencias.getJSONObject(i)
                appendLine("- ${o.optString("titulo").ifBlank { o.optString("tipo") }} → ${o.optString("status")}")
            }
            appendLine("\nFonte: ${if (online) "servidor" else "cache local"}")
        }
    }
}