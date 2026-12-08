package com.sernic.sibinac.ui

import android.app.AlertDialog
import android.view.LayoutInflater
import androidx.core.content.ContextCompat
import android.view.View
import android.view.ViewGroup
import android.widget.TextView
import androidx.recyclerview.widget.LinearLayoutManager
import androidx.recyclerview.widget.RecyclerView
import com.sernic.sibinac.R
import com.sernic.sibinac.network.ApiClient
import com.sernic.sibinac.network.ApiException
import java.io.IOException
import kotlinx.coroutines.CoroutineScope
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext
import org.json.JSONArray
import org.json.JSONObject

class AlertsScreen(
    root: View,
    private val api: ApiClient,
    private val scope: CoroutineScope
) {
    private val txtInfo = root.findViewById<TextView>(R.id.txtAlertasInfo)
    private val recycler = root.findViewById<RecyclerView>(R.id.recyclerAlertas)
    private val adapter = AlertaAdapter()
    private var alertas = mutableListOf<JSONObject>()

    init {
        val ctx = root.context
        UiStyle.aplicarPilula(
            txtInfo,
            ContextCompat.getColor(ctx, R.color.laranja_claro),
            ContextCompat.getColor(ctx, R.color.acento),
            12f
        )
        recycler.layoutManager = LinearLayoutManager(root.context)
        recycler.adapter = adapter
        carregar()
    }

    fun carregar() {
        txtInfo.text = "A carregar alertas…"
        scope.launch {
            try {
                val resposta = withContext(Dispatchers.IO) { api.alertas() }
                val itens = resposta.optJSONArray("alertas") ?: JSONArray()
                alertas = (0 until itens.length()).map { itens.getJSONObject(it) }.toMutableList()
                adapter.notifyDataSetChanged()
                txtInfo.text = "${alertas.size} alerta(s) crítico(s) — online"
            } catch (e: ApiException) {
                mostrarErro(e.message ?: "Falha ao carregar alertas.")
            } catch (e: IOException) {
                mostrarErro("Sem ligação. Os alertas críticos exigem sincronização com o servidor.")
            } catch (e: Exception) {
                mostrarErro(e.message ?: "Falha ao carregar alertas.")
            }
        }
    }

    private fun mostrarErro(mensagem: String) {
        alertas.clear()
        adapter.notifyDataSetChanged()
        txtInfo.text = mensagem
    }

    private inner class AlertaAdapter : RecyclerView.Adapter<AlertaAdapter.ViewHolder>() {
        inner class ViewHolder(view: View) : RecyclerView.ViewHolder(view) {
            val titulo = view.findViewById<TextView>(R.id.txtAlertaTitulo)
            val subtitulo = view.findViewById<TextView>(R.id.txtAlertaSubtitulo)
            val meta = view.findViewById<TextView>(R.id.txtAlertaMeta)
        }

        override fun onCreateViewHolder(parent: ViewGroup, viewType: Int): ViewHolder {
            val view = LayoutInflater.from(parent.context)
                .inflate(R.layout.item_alerta, parent, false)
            val ctx = parent.context
            UiStyle.aplicarCartao(
                view,
                corFundo = ContextCompat.getColor(ctx, R.color.cartao),
                corBorda = ContextCompat.getColor(ctx, R.color.borda),
                raioDp = 16f,
                bordaDp = 1f,
                elevacaoDp = 3f
            )
            return ViewHolder(view)
        }

        override fun onBindViewHolder(holder: ViewHolder, position: Int) {
            val item = alertas[position]
            val severidade = item.optString("severidade").ifBlank { "ALERTA" }
            val ctx = recycler.context
            holder.titulo.apply {
                text = "[$severidade] ${item.optString("titulo")}"
                setTextColor(ContextCompat.getColor(ctx, R.color.acento))
            }
            holder.subtitulo.apply {
                text = "${item.optString("tipo_alerta")} • ${item.optString("subtitulo").ifBlank { "—" }}"
                setTextColor(ContextCompat.getColor(ctx, R.color.texto_sec))
            }
            holder.meta.apply {
                text = "Ref: ${item.optString("referencia")} • ${item.optString("criado_em")}"
                setTextColor(ContextCompat.getColor(ctx, R.color.texto_fraco))
            }
            holder.itemView.setOnClickListener { mostrarDetalheAlerta(item) }
        }

        override fun getItemCount() = alertas.size
    }

    private fun mostrarDetalheAlerta(item: JSONObject) {
        val texto = buildString {
            appendLine("Tipo: ${item.optString("tipo_alerta")}")
            appendLine("Severidade: ${item.optString("severidade")}")
            appendLine("Referência: ${item.optString("referencia")}")
            appendLine("Título: ${item.optString("titulo")}")
            appendLine("Detalhe: ${item.optString("subtitulo").ifBlank { "—" }}")
            appendLine("Data: ${item.optString("criado_em")}")
            appendLine("Link: ${item.optString("link")}")
        }
        AlertDialog.Builder(recycler.context)
            .setTitle("Alerta crítico")
            .setMessage(texto)
            .setPositiveButton("FECHAR", null)
            .show()
    }
}