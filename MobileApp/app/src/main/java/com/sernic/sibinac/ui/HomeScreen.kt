package com.sernic.sibinac.ui

import android.view.LayoutInflater
import android.view.View
import android.widget.LinearLayout
import android.widget.TextView
import com.sernic.sibinac.R
import com.sernic.sibinac.data.AppDatabase
import com.sernic.sibinac.data.Usuario
import com.sernic.sibinac.network.ApiClient
import com.sernic.sibinac.network.ApiException
import java.io.IOException
import java.text.SimpleDateFormat
import java.util.Date
import java.util.Locale
import kotlinx.coroutines.CoroutineScope
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext
import org.json.JSONArray
import org.json.JSONObject

class HomeScreen(
    root: View,
    private val api: ApiClient,
    private val db: AppDatabase,
    private val scope: CoroutineScope,
    private val usuario: Usuario,
    private val onNavegar: (Int) -> Unit
) {
    private val txtOla = root.findViewById<TextView>(R.id.txtHomeOla)
    private val txtPerfil = root.findViewById<TextView>(R.id.txtHomePerfil)
    private val txtData = root.findViewById<TextView>(R.id.txtHomeData)
    private val txtSync = root.findViewById<TextView>(R.id.txtHomeSync)
    private val txtInfo = root.findViewById<TextView>(R.id.txtHomeInfo)
    private val listaRegistos = root.findViewById<LinearLayout>(R.id.listaUltimosRegistos)

    private val kpiRegistos = root.findViewById<TextView>(R.id.txtKpiRegistos)
    private val kpiHoje = root.findViewById<TextView>(R.id.txtKpiHoje)
    private val kpiCaptura = root.findViewById<TextView>(R.id.txtKpiCaptura)
    private val kpiPendentes = root.findViewById<TextView>(R.id.txtKpiPendentes)
    private val kpiProcurados = root.findViewById<TextView>(R.id.txtKpiProcurados)
    private val kpiAlertas = root.findViewById<TextView>(R.id.txtKpiAlertas)

    init {
        estilizarTela(root)

        txtOla.text = usuario.nomeExibicao.uppercase(Locale("pt", "PT"))
        txtPerfil.text = "${usuario.perfil ?: "Utilizador"} • Nível ${usuario.nivelNome}"
        txtData.text = SimpleDateFormat("EEEE, d 'de' MMMM", Locale("pt", "PT"))
            .format(Date())
            .replaceFirstChar { it.titlecase(Locale("pt", "PT")) }

        root.findViewById<View>(R.id.btnQuickPesquisa).setOnClickListener { onNavegar(R.id.nav_pesquisa) }
        root.findViewById<View>(R.id.btnQuickOcorrencia).setOnClickListener { onNavegar(R.id.nav_nova) }
        root.findViewById<View>(R.id.btnQuickEstado).setOnClickListener { onNavegar(R.id.nav_estado) }

        carregar()
    }

    private fun estilizarTela(root: View) {
        root.findViewById<View?>(R.id.cardHomeHeader)?.let {
            UiStyle.aplicarBannerDestaque(it, UiStyle.ORANGE_PRIMARY, 20f)
        }
        listOf(
            R.id.txtKpiRegistos,
            R.id.txtKpiHoje,
            R.id.txtKpiCaptura,
            R.id.txtKpiPendentes,
            R.id.txtKpiProcurados,
            R.id.txtKpiAlertas
        ).forEach { id ->
            root.findViewById<TextView?>(id)?.setTextColor(UiStyle.ORANGE_PRIMARY)
        }
        UiStyle.aplicarPilula(txtSync, UiStyle.ORANGE_SOFT, UiStyle.WARN_FG, 12f)
    }

    fun carregar() {
        scope.launch {
            try {
                val pendentes = withContext(Dispatchers.IO) { db.contarPendentes() }
                if (pendentes > 0) {
                    txtSync.text = "$pendentes ocorrência(s) por sincronizar"
                    UiStyle.aplicarPilula(txtSync, UiStyle.WARN_BG, UiStyle.WARN_FG, 12f)
                } else {
                    txtSync.text = "Todas as ocorrências sincronizadas"
                    UiStyle.aplicarPilula(txtSync, UiStyle.SUCCESS_BG, UiStyle.SUCCESS_FG, 12f)
                }

                val resposta = withContext(Dispatchers.IO) { api.dashboard() }
                val dash = resposta.optJSONObject("dashboard") ?: JSONObject()
                val totais = dash.optJSONObject("totais") ?: JSONObject()

                kpiRegistos.text = totais.optLong("registos").toString()
                kpiHoje.text = totais.optLong("hoje").toString()
                kpiCaptura.text = totais.optLong("emCaptura").toString()
                kpiPendentes.text = totais.optLong("ocorrenciasPendentes").toString()
                kpiProcurados.text = totais.optLong("procurados").toString()

                val alertas = dash.optJSONArray("alertas") ?: JSONArray()
                kpiAlertas.text = alertas.length().toString()

                mostrarUltimosRegistos(dash.optJSONArray("ultimosRegistos"))
                val hora = SimpleDateFormat("HH:mm", Locale.getDefault()).format(Date())
                txtInfo.text = "Dados em tempo real • $hora"
            } catch (e: ApiException) {
                txtInfo.text = e.message ?: "Falha ao carregar indicadores."
            } catch (e: IOException) {
                txtInfo.text = "Sem ligação — indicadores indisponíveis offline."
            } catch (e: Exception) {
                txtInfo.text = e.message ?: "Falha ao carregar indicadores."
            }
        }
    }

    private fun mostrarUltimosRegistos(itens: JSONArray?) {
        listaRegistos.removeAllViews()
        if (itens == null || itens.length() == 0) {
            val vazio = TextView(listaRegistos.context).apply {
                text = "Sem registos recentes."
                setTextColor(UiStyle.TEXT_MUTED)
                textSize = 12f
                setPadding(8, 12, 8, 12)
            }
            listaRegistos.addView(vazio)
            return
        }
        val limite = minOf(itens.length(), 5)
        for (i in 0 until limite) {
            val item = itens.optJSONObject(i) ?: continue
            val linha = LayoutInflater.from(listaRegistos.context)
                .inflate(R.layout.item_home_registo, listaRegistos, false)
            UiStyle.aplicarCartao(linha, UiStyle.CARD_WHITE, UiStyle.BORDER_LIGHT, 14f, 1f, 2f)

            linha.findViewById<TextView>(R.id.txtHomeRegistoNumero).apply {
                text = item.optString("numero_registo").ifBlank { "—" }
                setTextColor(UiStyle.ORANGE_PRIMARY)
            }
            linha.findViewById<TextView>(R.id.txtHomeRegistoNome).apply {
                text = item.optString("nome_completo").ifBlank { "Sem nome" }
                setTextColor(UiStyle.TEXT_DARK)
            }
            linha.findViewById<TextView>(R.id.txtHomeRegistoMeta).apply {
                text = buildString {
                    append(item.optString("tipo_registo").ifBlank { "—" })
                    append(" • ")
                    append(item.optString("estado").ifBlank { "Em Captura" })
                }
                setTextColor(UiStyle.TEXT_MUTED)
            }
            listaRegistos.addView(linha)
        }
    }
}