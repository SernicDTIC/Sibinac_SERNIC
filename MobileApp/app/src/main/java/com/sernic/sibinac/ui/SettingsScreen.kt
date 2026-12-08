package com.sernic.sibinac.ui

import android.content.Context
import android.view.View
import android.widget.Button
import android.widget.CheckBox
import android.widget.EditText
import android.widget.RadioButton
import android.widget.Switch
import android.widget.TextView
import android.widget.Toast
import androidx.appcompat.app.AppCompatDelegate
import com.sernic.sibinac.R
import com.sernic.sibinac.data.AppDatabase
import com.sernic.sibinac.data.Prefs
import com.sernic.sibinac.network.ApiClient
import kotlinx.coroutines.CoroutineScope
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext

class SettingsScreen(
    root: View,
    private val context: Context,
    private val api: ApiClient,
    private val db: AppDatabase,
    private val prefs: Prefs,
    private val scope: CoroutineScope,
    private val temBiometria: Boolean,
    private val onVoltar: () -> Unit,
    private val onSincronizar: () -> Unit,
    private val textoConta: String
) {
    private val appContext = context.applicationContext
    private val rbTemaClaro = root.findViewById<RadioButton>(R.id.rbTemaClaro)
    private val rbTemaEscuro = root.findViewById<RadioButton>(R.id.rbTemaEscuro)
    private val rbTemaSistema = root.findViewById<RadioButton>(R.id.rbTemaSistema)
    private val rbTextoPequeno = root.findViewById<RadioButton>(R.id.rbTextoPequeno)
    private val rbTextoMedio = root.findViewById<RadioButton>(R.id.rbTextoMedio)
    private val rbTextoGrande = root.findViewById<RadioButton>(R.id.rbTextoGrande)
    private val swSyncAuto = root.findViewById<Switch>(R.id.swSyncAuto)
    private val txtSyncInfo = root.findViewById<TextView>(R.id.txtSyncInfo)
    private val txtInfoConta = root.findViewById<TextView>(R.id.txtInfoConta)
    private val chkBiometria = root.findViewById<CheckBox>(R.id.chkBiometriaDef)
    private val chkModoCampo = root.findViewById<CheckBox>(R.id.chkModoCampo)
    private val edtServer = root.findViewById<EditText>(R.id.edtServerDef)
    private val txtServerInfo = root.findViewById<TextView>(R.id.txtServerInfo)

    private fun definicao(chave: String, predefinicao: String): String =
        runCatching { db.obterDefinicao(chave, predefinicao) }.getOrDefault(predefinicao)

    private fun gravarDefinicao(chave: String, valor: String) {
        runCatching { db.gravarDefinicao(chave, valor) }
    }

    init {
        UiStyle.aplicarCartao(txtInfoConta, UiStyle.ORANGE_SOFT, UiStyle.BORDER_LIGHT, 14f, 1f, 2f)

        when (definicao("tema", "sistema")) {
            "claro" -> rbTemaClaro.isChecked = true
            "escuro" -> rbTemaEscuro.isChecked = true
            else -> rbTemaSistema.isChecked = true
        }
        when (definicao("texto", "medio")) {
            "pequeno" -> rbTextoPequeno.isChecked = true
            "grande" -> rbTextoGrande.isChecked = true
            else -> rbTextoMedio.isChecked = true
        }
        swSyncAuto.isChecked = definicao("sync_auto", "1") == "1"
        chkBiometria.isChecked = prefs.biometriaAtivo
        chkModoCampo.isChecked = definicao("campo", "0") == "1"
        chkBiometria.isEnabled = temBiometria
        if (!temBiometria) {
            chkBiometria.text = "Desbloqueio por impressão digital (indisponível neste aparelho)"
        }
        txtInfoConta.text = textoConta
        atualizarInfoSync()

        root.findViewById<View>(R.id.btnVoltarDef).setOnClickListener { onVoltar() }

        fun tema(): String = when {
            rbTemaClaro.isChecked -> "claro"
            rbTemaEscuro.isChecked -> "escuro"
            else -> "sistema"
        }

        fun aplicarTema() {
            val escolhido = tema()
            gravarDefinicao("tema", escolhido)
            when (escolhido) {
                "claro" -> AppCompatDelegate.setDefaultNightMode(AppCompatDelegate.MODE_NIGHT_NO)
                "escuro" -> AppCompatDelegate.setDefaultNightMode(AppCompatDelegate.MODE_NIGHT_YES)
                else -> AppCompatDelegate.setDefaultNightMode(AppCompatDelegate.MODE_NIGHT_FOLLOW_SYSTEM)
            }
        }

        rbTemaClaro.setOnClickListener { aplicarTema() }
        rbTemaEscuro.setOnClickListener { aplicarTema() }
        rbTemaSistema.setOnClickListener { aplicarTema() }

        fun aplicarTexto() {
            val tamanho = when {
                rbTextoPequeno.isChecked -> "pequeno"
                rbTextoGrande.isChecked -> "grande"
                else -> "medio"
            }
            gravarDefinicao("texto", tamanho)
            Toast.makeText(appContext, "O tamanho do texto aplica-se ao reiniciar a app.", Toast.LENGTH_SHORT).show()
        }
        rbTextoPequeno.setOnClickListener { aplicarTexto() }
        rbTextoMedio.setOnClickListener { aplicarTexto() }
        rbTextoGrande.setOnClickListener { aplicarTexto() }

        swSyncAuto.setOnCheckedChangeListener { _, ligado ->
            gravarDefinicao("sync_auto", if (ligado) "1" else "0")
            atualizarInfoSync()
        }
        root.findViewById<Button>(R.id.btnSyncAgora).setOnClickListener {
            onSincronizar()
            Toast.makeText(appContext, "Sincronização iniciada.", Toast.LENGTH_SHORT).show()
        }
        root.findViewById<Button>(R.id.btnLimparCache).setOnClickListener {
            scope.launch {
                withContext(Dispatchers.IO) { db.limparCache() }
                Toast.makeText(appContext, "Cache local limpo.", Toast.LENGTH_SHORT).show()
            }
        }
        chkBiometria.setOnCheckedChangeListener { _, marcado -> prefs.biometriaAtivo = marcado }
        chkModoCampo.setOnCheckedChangeListener { _, marcado ->
            gravarDefinicao("campo", if (marcado) "1" else "0")
            Toast.makeText(appContext, "O modo campo aplica-se ao reiniciar a app.", Toast.LENGTH_SHORT).show()
        }

        edtServer.setText(prefs.serverUrl)
        edtServer.setOnFocusChangeListener { _, temFoco ->
            if (!temFoco) guardarServidor()
        }
        edtServer.setOnEditorActionListener { _, _, _ ->
            guardarServidor()
            true
        }
    }

    private fun guardarServidor() {
        val url = edtServer.text.toString().trim()
        if (url.isBlank()) {
            edtServer.setText(prefs.serverUrl)
            txtServerInfo.text = "URL inválida — mantido o servidor anterior."
            return
        }
        prefs.serverUrl = url
        txtServerInfo.text = "Servidor guardado: ${prefs.serverUrl}"
        Toast.makeText(appContext, "Servidor actualizado.", Toast.LENGTH_SHORT).show()
    }

    private fun atualizarInfoSync() {
        txtSyncInfo.text = if (swSyncAuto.isChecked)
            "Sincronização automática activa — a fila local é enviada quando há ligação."
        else
            "Sincronização automática desligada — use «Sincronizar agora» manualmente."
    }
}