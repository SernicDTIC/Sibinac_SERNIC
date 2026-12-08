package com.sernic.sibinac.ui

import android.app.AlertDialog
import android.view.View
import android.view.ViewGroup
import android.widget.Button
import android.widget.EditText
import android.widget.LinearLayout
import android.widget.ScrollView
import android.widget.TextView
import androidx.recyclerview.widget.LinearLayoutManager
import androidx.recyclerview.widget.RecyclerView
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

class SearchScreen(
    root: View,
    private val api: ApiClient,
    private val db: AppDatabase,
    private val scope: CoroutineScope
) {
    private val edtNumeroRegisto = root.findViewById<EditText>(R.id.edtNumeroRegisto)
    private val edtNumeroBI = root.findViewById<EditText>(R.id.edtNumeroBI)
    private val edtNome = root.findViewById<EditText>(R.id.edtNome)
    private val btnPesquisar = root.findViewById<Button>(R.id.btnPesquisar)
    private val btnLimpar = root.findViewById<Button>(R.id.btnLimparPesquisa)
    private val btnLerBI = root.findViewById<Button>(R.id.btnLerBI)
    private val txtInfo = root.findViewById<TextView>(R.id.txtPesquisaInfo)
    private val recycler = root.findViewById<RecyclerView>(R.id.recyclerPesquisa)

    private val adapter = RegistoAdapter { numero -> mostrarDetalhe(numero) }
    private var resultados = mutableListOf<JSONObject>()

    init {
        recycler.layoutManager = LinearLayoutManager(root.context)
        recycler.adapter = adapter
        btnPesquisar.setOnClickListener { pesquisar() }
        btnLimpar.setOnClickListener { limpar() }
        btnLerBI.setOnClickListener { lerCodigo() }
        UiStyle.aplicarPilula(txtInfo, UiStyle.ORANGE_SOFT, UiStyle.TEXT_DARK, 12f)
    }

    private fun filtros(): Map<String, String> {
        val mapa = linkedMapOf<String, String>()
        edtNumeroRegisto.text.toString().trim().takeIf { it.isNotBlank() }?.let { mapa["numeroRegisto"] = it }
        edtNumeroBI.text.toString().trim().takeIf { it.isNotBlank() }?.let { mapa["numeroBI"] = it }
        edtNome.text.toString().trim().takeIf { it.isNotBlank() }?.let { mapa["nome"] = it }
        return mapa
    }

    private fun chaveCache(filtros: Map<String, String>): String =
        filtros.entries.sortedBy { it.key }.joinToString("|") { "${it.key}=${it.value}" }

    private fun mostrarInfo(texto: String) {
        txtInfo.text = texto
        txtInfo.visibility = View.VISIBLE
    }

    fun pesquisar() {
        val filtros = filtros()
        if (filtros.isEmpty()) {
            mostrarInfo("Indique pelo menos um critério: registo, BI ou nome.")
            return
        }

        btnPesquisar.isEnabled = false
        mostrarInfo("A pesquisar…")
        val chave = "pesquisa:${chaveCache(filtros)}"

        scope.launch {
            try {
                val params = filtros + mapOf("limite" to "50", "offset" to "0")
                val resposta = withContext(Dispatchers.IO) { api.pesquisar(params) }
                val itens = resposta.optJSONArray("itens") ?: JSONArray()
                withContext(Dispatchers.IO) { db.guardarCache(chave, itens.toString()) }
                mostrarResultados(itens, online = true)
            } catch (e: ApiException) {
                fallbackCache(chave, e.message ?: "Falha na pesquisa.")
            } catch (e: IOException) {
                fallbackCache(chave, "Sem ligação. A mostrar a última pesquisa em cache.")
            } catch (e: Exception) {
                fallbackCache(chave, e.message ?: "Falha na pesquisa.")
            } finally {
                btnPesquisar.isEnabled = true
            }
        }
    }

    private suspend fun fallbackCache(chave: String, erro: String) {
        val cache = withContext(Dispatchers.IO) {
            runCatching { db.lerCache(chave) }.getOrNull()
        }
        if (!cache.isNullOrBlank()) {
            try {
                mostrarResultados(JSONArray(cache), online = false)
                txtInfo.append(" ($erro)")
                return
            } catch (_: Exception) { }
        }
        resultados.clear()
        adapter.notifyDataSetChanged()
        mostrarInfo(erro)
    }

    private fun mostrarResultados(itens: JSONArray, online: Boolean) {
        resultados = (0 until itens.length()).map { itens.getJSONObject(it) }.toMutableList()
        adapter.notifyDataSetChanged()
        val total = resultados.size
        mostrarInfo(if (online) "$total resultado(s) — online" else "$total resultado(s) — cache offline")
    }

    private fun lerCodigo() {
        val activity = recycler.context as? android.app.Activity ?: return
        com.google.mlkit.vision.codescanner.GmsBarcodeScanning.getClient(activity)
            .startScan()
            .addOnSuccessListener { resultado ->
                resultado.rawValue?.let { edtNumeroBI.setText(it) }
            }
            .addOnFailureListener { erro ->
                android.widget.Toast.makeText(
                    activity,
                    erro.message ?: "Scanner indisponível neste dispositivo.",
                    android.widget.Toast.LENGTH_SHORT
                ).show()
            }
    }

    private fun limpar() {
        edtNumeroRegisto.setText("")
        edtNumeroBI.setText("")
        edtNome.setText("")
        resultados.clear()
        adapter.notifyDataSetChanged()
        txtInfo.visibility = View.GONE
    }

    private fun mostrarDetalhe(numeroRegisto: String) {
        if (numeroRegisto.isBlank()) return
        scope.launch {
            try {
                val resposta = withContext(Dispatchers.IO) { api.detalheRegisto(numeroRegisto) }
                val registo = resposta.optJSONObject("registo") ?: JSONObject()
                withContext(Dispatchers.IO) { db.guardarCache("registo:$numeroRegisto", registo.toString()) }
                mostrarDialogoRegisto(registo)
            } catch (e: ApiException) {
                mostrarCacheOuErro(numeroRegisto, e.message ?: "Registo não encontrado.")
            } catch (e: IOException) {
                mostrarCacheOuErro(numeroRegisto, "Sem ligação.")
            } catch (e: Exception) {
                mostrarCacheOuErro(numeroRegisto, e.message ?: "Falha ao abrir ficha.")
            }
        }
    }

    private suspend fun mostrarCacheOuErro(numeroRegisto: String, erro: String) {
        val cache = withContext(Dispatchers.IO) {
            runCatching { db.lerCache("registo:$numeroRegisto") }.getOrNull()
        }
        if (!cache.isNullOrBlank()) {
            try {
                mostrarDialogoRegisto(JSONObject(cache))
                return
            } catch (_: Exception) { }
        }
        AlertDialog.Builder(recycler.context)
            .setTitle("Ficha indisponível")
            .setMessage(erro)
            .setPositiveButton("OK", null)
            .show()
    }

    private fun secao(pai: LinearLayout, titulo: String, corpo: String) {
        val ctx = pai.context
        val t = TextView(ctx).apply {
            text = titulo
            textSize = 11f
            setTypeface(typeface, android.graphics.Typeface.BOLD)
            setTextColor(UiStyle.ORANGE_PRIMARY)
            setPadding(0, 18, 0, 4)
        }
        pai.addView(t)
        val c = TextView(ctx).apply {
            text = corpo.ifBlank { "—" }
            textSize = 13.5f
            setTextColor(UiStyle.TEXT_DARK)
            setLineSpacing(0f, 1.25f)
        }
        pai.addView(c)
    }

    private fun mostrarDialogoRegisto(registo: JSONObject) {
        val pessoa = registo.optJSONObject("pessoa") ?: JSONObject()
        val boletim = registo.optJSONObject("boletim")
        val operador = registo.optJSONObject("operador")
        val infracoes = registo.optJSONArray("infracoes") ?: JSONArray()
        val imagens = registo.optJSONArray("imagens") ?: JSONArray()

        val conteudo = LinearLayout(recycler.context).apply {
            orientation = LinearLayout.VERTICAL
            setPadding(36, 28, 36, 28)
        }

        secao(conteudo, "IDENTIFICAÇÃO", buildString {
            appendLine("Registo: ${pessoa.optString("numero_registo")}")
            append("Nome: ${pessoa.optString("nome_completo").ifBlank { "—" }}")
            pessoa.optString("alcunha").takeIf { it.isNotBlank() }?.let { append("\nAlcunha: $it") }
            append("\nBI: ${pessoa.optString("numero_bi").ifBlank { "—" }}")
            append("\nTipo: ${pessoa.optString("tipo_registo").ifBlank { "—" }}")
            append("\nProcurado: ${pessoa.optString("procurado").ifBlank { "—" }}")
        })

        secao(conteudo, "PROCESSO", buildString {
            append("Estado: ${boletim?.optString("status")?.ifBlank { "Em Captura" } ?: "Em Captura"}")
            append("\nProcesso: ${pessoa.optString("numero_processo").ifBlank { "—" }}")
            append("\nAuto: ${pessoa.optString("numero_auto").ifBlank { "—" }}")
            append("\nCapturado em: ${pessoa.optString("capturado_em").ifBlank { "—" }}")
            append("\nSubmetido em: ${boletim?.optString("submetido_em")?.ifBlank { "—" } ?: "—"}")
        })

        if (operador != null) {
            secao(conteudo, "OPERADOR", operador.optString("nome")
                .ifBlank { operador.optString("username") }.ifBlank { "—" })
        }

        if (infracoes.length() > 0) {
            secao(conteudo, "INFRAÇÕES", (0 until infracoes.length())
                .joinToString("\n• ", prefix = "• ") { infracoes.optString(it) })
        }

        if (imagens.length() > 0) {
            val titulo = TextView(recycler.context).apply {
                text = "IMAGENS DO BOLETIM"
                textSize = 11f
                setTypeface(typeface, android.graphics.Typeface.BOLD)
                setTextColor(UiStyle.ORANGE_PRIMARY)
                setPadding(0, 18, 0, 4)
            }
            conteudo.addView(titulo)
            val numeroRegisto = pessoa.optString("numero_registo")
            for (i in 0 until imagens.length()) {
                val img = imagens.optJSONObject(i) ?: continue
                val slot = img.optString("slot")
                val url = api.urlImagem(numeroRegisto, slot) ?: continue
                val iv = android.widget.ImageView(recycler.context).apply {
                    layoutParams = LinearLayout.LayoutParams(
                        LinearLayout.LayoutParams.MATCH_PARENT, 320
                    ).apply { topMargin = 10 }
                    scaleType = android.widget.ImageView.ScaleType.CENTER_CROP
                    setBackgroundColor(UiStyle.BORDER_LIGHT)
                }
                conteudo.addView(iv)
                scope.launch {
                    val bmp = withContext(Dispatchers.IO) {
                        runCatching {
                            java.net.URL(url).openStream().use {
                                android.graphics.BitmapFactory.decodeStream(it)
                            }
                        }.getOrNull()
                    }
                    if (bmp != null) iv.setImageBitmap(bmp)
                }
            }
        }

        val scroll = ScrollView(recycler.context)
        scroll.addView(conteudo)

        AlertDialog.Builder(recycler.context)
            .setTitle("Ficha do registo")
            .setView(scroll)
            .setPositiveButton("FECHAR", null)
            .show()
    }

    private inner class RegistoAdapter(
        private val onClick: (String) -> Unit
    ) : RecyclerView.Adapter<RegistoAdapter.ViewHolder>() {

        inner class ViewHolder(view: View) : RecyclerView.ViewHolder(view) {
            val numero = view.findViewById<TextView>(R.id.txtRegistoNumero)
            val nome = view.findViewById<TextView>(R.id.txtRegistoNome)
            val detalhes = view.findViewById<TextView>(R.id.txtRegistoDetalhes)
            val estado = view.findViewById<TextView>(R.id.txtRegistoEstado)
        }

        override fun onCreateViewHolder(parent: ViewGroup, viewType: Int): ViewHolder {
            val view = android.view.LayoutInflater.from(parent.context)
                .inflate(R.layout.item_registo, parent, false)
            UiStyle.aplicarCartao(view, UiStyle.CARD_WHITE, UiStyle.BORDER_LIGHT, 16f, 1f, 3f)
            return ViewHolder(view)
        }

        override fun onBindViewHolder(holder: ViewHolder, position: Int) {
            val item = resultados[position]
            val nome = item.optString("nome_completo").ifBlank { "—" }
            val alcunha = item.optString("alcunha")
            val procurado = item.optString("procurado") == "Sim"

            holder.numero.apply {
                text = item.optString("numero_registo")
                setTextColor(UiStyle.ORANGE_PRIMARY)
            }
            holder.nome.text = if (alcunha.isNotBlank()) "$nome ($alcunha)" else nome
            holder.estado.text = item.optString("estado").ifBlank { "Em Captura" }
            if (procurado) {
                UiStyle.aplicarPilula(holder.estado, UiStyle.WARN_BG, UiStyle.WARN_FG, 10f)
            } else {
                UiStyle.aplicarPilula(holder.estado, UiStyle.ORANGE_SOFT, UiStyle.TEXT_DARK, 10f)
            }
            holder.detalhes.text = buildString {
                append("BI: ").append(item.optString("numero_bi").ifBlank { "—" })
                append("  •  ").append(item.optString("tipo_registo").ifBlank { "—" })
                if (procurado) append("  •  PROCURADO")
            }
            holder.itemView.setOnClickListener { onClick(item.optString("numero_registo")) }
        }

        override fun getItemCount() = resultados.size
    }
}