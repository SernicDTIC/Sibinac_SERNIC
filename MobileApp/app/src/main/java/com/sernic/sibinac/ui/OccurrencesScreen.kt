package com.sernic.sibinac.ui

import android.app.AlertDialog
import android.graphics.BitmapFactory
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import android.widget.ImageView
import android.widget.TextView
import androidx.recyclerview.widget.LinearLayoutManager
import androidx.recyclerview.widget.RecyclerView
import com.sernic.sibinac.R
import com.sernic.sibinac.data.AppDatabase
import com.sernic.sibinac.network.ApiClient
import com.sernic.sibinac.network.ApiException
import java.io.File
import java.io.IOException
import kotlinx.coroutines.CoroutineScope
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext
import org.json.JSONArray
import org.json.JSONObject

class OccurrencesScreen(
    root: View,
    private val api: ApiClient,
    private val db: AppDatabase,
    private val scope: CoroutineScope,
    private val nivelUsuario: Int
) {
    private val txtInfo = root.findViewById<TextView>(R.id.txtOcorrenciasInfo)
    private val recycler = root.findViewById<RecyclerView>(R.id.recyclerOcorrencias)
    private val adapter = OcorrenciaAdapter()
    private var itens = mutableListOf<ItemOcorrencia>()

    private data class ItemOcorrencia(
        val id: String,
        val titulo: String,
        val detalhes: String,
        val status: String,
        val pendente: Boolean,
        val remoto: JSONObject?
    )

    init {
        recycler.layoutManager = LinearLayoutManager(root.context)
        recycler.adapter = adapter
        UiStyle.aplicarPilula(txtInfo, UiStyle.ORANGE_SOFT, UiStyle.TEXT_DARK, 12f)
        root.findViewById<android.widget.Button>(R.id.btnMapa)
            .setOnClickListener { mostrarMapa() }
        carregar()
    }

    // ------------------------------------------------------------------
    // Mapa simples das ocorrências com coordenadas GPS (canvas próprio,
    // projecção equirectangular — sem dependências externas)
    // ------------------------------------------------------------------

    private data class PontoMapa(val lat: Double, val lon: Double, val titulo: String)

    private fun mostrarMapa() {
        scope.launch {
            val pontos = withContext(Dispatchers.IO) {
                runCatching {
                    db.listarOcorrencias().mapNotNull { row ->
                        val lat = row["latitude"]?.toString()?.toDoubleOrNull() ?: return@mapNotNull null
                        val lon = row["longitude"]?.toString()?.toDoubleOrNull() ?: return@mapNotNull null
                        PontoMapa(lat, lon, row["titulo"]?.toString() ?: "Ocorrência")
                    }
                }.getOrDefault(emptyList())
            }
            if (pontos.isEmpty()) {
                AlertDialog.Builder(recycler.context)
                    .setTitle("Mapa de ocorrências")
                    .setMessage("Nenhuma ocorrência com coordenadas GPS.")
                    .setPositiveButton("OK", null)
                    .show()
                return@launch
            }
            val mapa = MapaView(recycler.context, pontos).apply {
                minimumHeight = (resources.displayMetrics.density * 420).toInt()
            }
            AlertDialog.Builder(recycler.context)
                .setTitle("Mapa — ${pontos.size} ponto(s)")
                .setView(mapa)
                .setPositiveButton("FECHAR", null)
                .show()
        }
    }

    private class MapaView(context: android.content.Context, private val pontos: List<PontoMapa>) :
        android.view.View(context) {

        private val paintFundo = android.graphics.Paint().apply { color = 0xFF0B1220.toInt() }
        private val paintGrade = android.graphics.Paint().apply {
            color = 0x33FFFFFF; strokeWidth = 1f; style = android.graphics.Paint.Style.STROKE
        }
        private val paintPonto = android.graphics.Paint().apply {
            color = 0xFFEC3C0C.toInt(); style = android.graphics.Paint.Style.FILL
        }
        private val paintTexto = android.graphics.Paint().apply {
            color = 0xFFF1F5F9.toInt(); textSize = 28f; isAntiAlias = true
        }
        private val paintLegenda = android.graphics.Paint().apply {
            color = 0xFFB6C2D2.toInt(); textSize = 24f; isAntiAlias = true
        }

        override fun onDraw(canvas: android.graphics.Canvas) {
            super.onDraw(canvas)
            canvas.drawRect(0f, 0f, width.toFloat(), height.toFloat(), paintFundo)

            if (pontos.size == 1) {
                val p = pontos[0]
                canvas.drawCircle(width / 2f, height / 2f, 18f, paintPonto)
                canvas.drawText("%.5f, %.5f".format(p.lat, p.lon), 30f, height - 40f, paintLegenda)
                canvas.drawText(p.titulo.take(40), 30f, 50f, paintTexto)
                return
            }

            val minLat = pontos.minOf { it.lat }; val maxLat = pontos.maxOf { it.lat }
            val minLon = pontos.minOf { it.lon }; val maxLon = pontos.maxOf { it.lon }
            val pad = 60f
            val w = width - pad * 2; val h = height - pad * 2 - 60
            fun px(lon: Double) = pad + ((lon - minLon) / (maxLon - minLon).coerceAtLeast(1e-9)).toFloat() * w
            fun py(lat: Double) = pad + (1f - ((lat - minLat) / (maxLat - minLat).coerceAtLeast(1e-9)).toFloat()) * h

            // grelha
            for (i in 1..4) {
                val x = pad + w * i / 5f; val y = pad + h * i / 5f
                canvas.drawLine(x, pad, x, pad + h, paintGrade)
                canvas.drawLine(pad, y, pad + w, y, paintGrade)
            }

            pontos.forEach { p ->
                canvas.drawCircle(px(p.lon), py(p.lat), 16f, paintPonto)
                canvas.drawCircle(px(p.lon), py(p.lat), 16f, android.graphics.Paint().apply {
                    color = 0x66FFFFFF; style = android.graphics.Paint.Style.STROKE; strokeWidth = 3f
                })
                canvas.drawText(p.titulo.take(28), px(p.lon) + 20f, py(p.lat) - 14f, paintLegenda)
            }

            canvas.drawText(
                "N ↑   %.4f,%.4f → %.4f,%.4f".format(minLat, minLon, maxLat, maxLon),
                pad, height - 24f, paintLegenda
            )
        }
    }

    fun carregar() {
        txtInfo.text = "A carregar ocorrências…"
        scope.launch {
            val locais = withContext(Dispatchers.IO) {
                runCatching { db.listarOcorrencias() }.getOrDefault(emptyList())
            }
            val resultado = mutableListOf<ItemOcorrencia>()
            val idsRemotos = mutableSetOf<String>()
            var online = false

            try {
                val resposta = withContext(Dispatchers.IO) { api.ocorrencias() }
                val arr = resposta.optJSONArray("itens") ?: JSONArray()
                online = true
                for (i in 0 until arr.length()) {
                    val o = arr.getJSONObject(i)
                    val id = o.optString("id")
                    idsRemotos.add(id)
                    resultado.add(
                        ItemOcorrencia(
                            id = id,
                            titulo = o.optString("titulo").ifBlank { o.optString("tipo").ifBlank { "Ocorrência" } },
                            detalhes = detalhesRemotos(o),
                            status = o.optString("status").ifBlank { "Pendente de Revisão" },
                            pendente = false,
                            remoto = o
                        )
                    )
                }
            } catch (e: ApiException) {
                txtInfo.text = e.message ?: "Falha ao carregar ocorrências do servidor."
            } catch (e: IOException) {
                txtInfo.text = "Sem ligação — a mostrar a fila local do dispositivo."
            } catch (e: Exception) {
                txtInfo.text = e.message ?: "Falha ao carregar ocorrências."
            }

            locais.forEach { row ->
                val id = row["id"]?.toString() ?: return@forEach
                val sincronizado = row["sincronizado"]?.toString() == "1"
                if (sincronizado && idsRemotos.contains(id)) return@forEach
                resultado.add(
                    ItemOcorrencia(
                        id = id,
                        titulo = row["titulo"]?.toString() ?: "Ocorrência",
                        detalhes = detalhesLocais(row),
                        status = if (sincronizado) {
                            row["server_status"]?.toString() ?: "Sincronizado"
                        } else {
                            "Pendente de Sincronização"
                        },
                        pendente = !sincronizado,
                        remoto = null
                    )
                )
            }

            itens = resultado
                .sortedWith(compareByDescending<ItemOcorrencia> { it.pendente }.thenByDescending { it.id })
                .toMutableList()
            adapter.notifyDataSetChanged()
            if (online || itens.isNotEmpty()) {
                txtInfo.text = "${itens.size} ocorrência(s) — ${if (online) "online" else "offline/local"}"
            }
        }
    }

    private fun detalhesRemotos(o: JSONObject): String = buildString {
        append(o.optString("tipo").ifBlank { "—" })
        append(" • ")
        append(o.optString("unidade").ifBlank { o.optString("username") }.ifBlank { "—" })
        o.optString("numero_registo").takeIf { it.isNotBlank() }?.let { append(" • NR: $it") }
        o.optString("prioridade").takeIf { it.isNotBlank() && it != "Normal" }?.let { append(" • $it") }
    }

    private fun detalhesLocais(row: Map<String, Any?>): String = buildString {
        append(row["tipo"]?.toString()?.ifBlank { "—" } ?: "—")
        append(" • ")
        append(row["unidade"]?.toString()?.ifBlank { "Dispositivo local" } ?: "Dispositivo local")
        row["numero_registo"]?.toString()?.takeIf { it.isNotBlank() }?.let { append(" • NR: $it") }
        row["prioridade"]?.toString()?.takeIf { it != "Normal" }?.let { append(" • $it") }
        row["last_error"]?.toString()?.takeIf { it.isNotBlank() }?.let { append(" • erro: $it") }
    }

    private inner class OcorrenciaAdapter : RecyclerView.Adapter<OcorrenciaAdapter.ViewHolder>() {
        inner class ViewHolder(view: View) : RecyclerView.ViewHolder(view) {
            val titulo = view.findViewById<TextView>(R.id.txtOcorrenciaTitulo)
            val detalhes = view.findViewById<TextView>(R.id.txtOcorrenciaDetalhes)
            val status = view.findViewById<TextView>(R.id.txtOcorrenciaStatus)
        }

        override fun onCreateViewHolder(parent: ViewGroup, viewType: Int): ViewHolder {
            val view = LayoutInflater.from(parent.context)
                .inflate(R.layout.item_ocorrencia, parent, false)
            UiStyle.aplicarCartao(view, UiStyle.CARD_WHITE, UiStyle.BORDER_LIGHT, 16f, 1f, 3f)
            return ViewHolder(view)
        }

        override fun onBindViewHolder(holder: ViewHolder, position: Int) {
            val item = itens[position]
            holder.titulo.text = item.titulo
            holder.detalhes.text = item.detalhes
            holder.status.text = "${if (item.pendente) "⏳ " else ""}${item.status}"
            if (item.pendente) {
                UiStyle.aplicarPilula(holder.status, UiStyle.WARN_BG, UiStyle.WARN_FG, 10f)
            } else {
                UiStyle.aplicarPilula(holder.status, UiStyle.ORANGE_SOFT, UiStyle.TEXT_DARK, 10f)
            }
            holder.itemView.setOnClickListener { abrirDetalhe(item) }
        }

        override fun getItemCount() = itens.size
    }

    private fun abrirDetalhe(item: ItemOcorrencia) {
        if (item.remoto != null) {
            consultarDetalheRemoto(item.id)
        } else {
            mostrarDetalheLocal(item)
        }
    }

    private fun mostrarDetalheLocal(item: ItemOcorrencia) {
        scope.launch {
            val row = withContext(Dispatchers.IO) {
                runCatching {
                    db.listarOcorrencias().firstOrNull { it["id"]?.toString() == item.id }
                }.getOrNull()
            } ?: return@launch
            val texto = buildString {
                appendLine("ID: ${row["id"]}")
                appendLine("Título: ${row["titulo"]}")
                appendLine("Tipo: ${row["tipo"] ?: "—"}")
                appendLine("Registo associado: ${row["numero_registo"] ?: "—"}")
                appendLine("Unidade: ${row["unidade"] ?: "—"}")
                appendLine("Prioridade: ${row["prioridade"]}")
                appendLine("Estado local: ${row["status_local"]}")
                appendLine("Estado servidor: ${row["server_status"] ?: "—"}")
                appendLine("Tentativas: ${row["tentativas"]}")
                appendLine("Erro: ${row["last_error"] ?: "—"}")
                appendLine("Observações: ${row["observacoes"]}")
            }
            mostrarDialogoDetalhe(
                "Ocorrência local", texto,
                foto = { fotoLocal(row["foto_path"]?.toString()) }
            )
        }
    }

    private fun fotoLocal(path: String?): android.graphics.Bitmap? {
        if (path.isNullOrBlank()) return null
        val file = File(path)
        if (!file.exists()) return null
        return runCatching { BitmapFactory.decodeFile(file.absolutePath) }.getOrNull()
    }

    private fun mostrarDialogoDetalhe(
        titulo: String,
        texto: String,
        botaoNeutro: Pair<String, () -> Unit>? = null,
        foto: suspend () -> android.graphics.Bitmap?
    ) {
        val view = LayoutInflater.from(recycler.context)
            .inflate(R.layout.dialog_ocorrencia_detalhe, null)
        val img = view.findViewById<ImageView>(R.id.imgDetalheFoto)
        view.findViewById<TextView>(R.id.txtDetalheInfo).text = texto

        scope.launch {
            val bitmap = withContext(Dispatchers.IO) { foto() }
            if (bitmap != null) {
                img.setImageBitmap(bitmap)
                img.visibility = View.VISIBLE
            }
        }

        val dialog = AlertDialog.Builder(recycler.context)
            .setTitle(titulo)
            .setView(view)
            .setPositiveButton("FECHAR", null)
        botaoNeutro?.let { (rotulo, acao) ->
            dialog.setNeutralButton(rotulo) { _, _ -> acao() }
        }
        dialog.show()
    }

    private fun consultarDetalheRemoto(id: String) {
        scope.launch {
            try {
                val resposta = withContext(Dispatchers.IO) { api.ocorrencia(id) }
                val o = resposta.optJSONObject("ocorrencia") ?: JSONObject()
                val eventos = resposta.optJSONArray("eventos") ?: JSONArray()
                val texto = buildString {
                    appendLine("ID: ${o.optString("id")}")
                    appendLine("Título: ${o.optString("titulo")}")
                    appendLine("Tipo: ${o.optString("tipo")}")
                    appendLine("Registo associado: ${o.optString("numero_registo").ifBlank { "—" }}")
                    appendLine("Unidade: ${o.optString("unidade").ifBlank { "—" }}")
                    appendLine("Prioridade: ${o.optString("prioridade")}")
                    appendLine("Estado: ${o.optString("status")}")
                    appendLine("Operador: ${o.optString("username")}")
                    appendLine("Recebido: ${o.optString("recebido_em")}")
                    appendLine("Observações: ${o.optString("observacoes")}")
                    if (eventos.length() > 0) {
                        appendLine("\nHistórico:")
                        for (i in 0 until minOf(eventos.length(), 8)) {
                            val e = eventos.getJSONObject(i)
                            appendLine("- ${e.optString("criado_em")} → ${e.optString("status")}")
                        }
                    }
                }

                mostrarDialogoDetalhe(
                    "Ocorrência", texto,
                    botaoNeutro = if (nivelUsuario >= 3) "ALTERAR ESTADO" to { mostrarEstados(id) } else null,
                    foto = {
                        val bytes = api.fotoOcorrencia(id) ?: return@mostrarDialogoDetalhe null
                        BitmapFactory.decodeByteArray(bytes, 0, bytes.size)
                    }
                )
            } catch (e: ApiException) {
                AlertDialog.Builder(recycler.context)
                    .setTitle("Ocorrência")
                    .setMessage(e.message ?: "Não foi possível carregar.")
                    .setPositiveButton("OK", null)
                    .show()
            } catch (e: IOException) {
                AlertDialog.Builder(recycler.context)
                    .setTitle("Sem ligação")
                    .setMessage("Não foi possível consultar a ocorrência remota.")
                    .setPositiveButton("OK", null)
                    .show()
            }
        }
    }

    private fun mostrarEstados(id: String) {
        val estados = arrayOf("Pendente de Revisão", "Em Revisão", "Em Tratamento", "Resolvido", "Arquivado")
        AlertDialog.Builder(recycler.context)
            .setTitle("Novo estado")
            .setItems(estados) { _, which ->
                scope.launch {
                    try {
                        withContext(Dispatchers.IO) {
                            api.alterarEstadoOcorrencia(id, estados[which], "Atualizado pela app Android")
                        }
                        carregar()
                    } catch (e: Exception) {
                        AlertDialog.Builder(recycler.context)
                            .setTitle("Falha")
                            .setMessage(e.message ?: "Não foi possível alterar o estado.")
                            .setPositiveButton("OK", null)
                            .show()
                    }
                }
            }
            .show()
    }
}