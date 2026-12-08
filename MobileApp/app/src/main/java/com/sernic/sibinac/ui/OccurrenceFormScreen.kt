package com.sernic.sibinac.ui

import android.net.Uri
import android.view.View
import android.widget.ArrayAdapter
import android.widget.Button
import android.widget.EditText
import android.widget.ImageView
import android.widget.Spinner
import android.widget.TextView
import android.widget.Toast
import com.sernic.sibinac.R
import com.sernic.sibinac.data.LocalizacaoData
import com.sernic.sibinac.data.OcorrenciaEnvio
import com.sernic.sibinac.location.LocationHelper
import com.sernic.sibinac.util.PhotoHelper
import java.io.File
import java.time.Instant
import java.util.UUID

class OccurrenceFormScreen(
    root: View,
    private val locationHelper: LocationHelper,
    private val onSolicitarCamera: (Uri, String) -> Unit,
    private val onSolicitarLocalizacao: () -> Unit,
    private val onGuardar: (OcorrenciaEnvio) -> Unit
) {
    private val appContext = root.context.applicationContext
    private val spinnerTipo = root.findViewById<Spinner>(R.id.spinnerTipo)
    private val spinnerPrioridade = root.findViewById<Spinner>(R.id.spinnerPrioridade)
    private val edtTitulo = root.findViewById<EditText>(R.id.edtTitulo)
    private val edtNumeroRegisto = root.findViewById<EditText>(R.id.edtNumeroRegisto)
    private val edtUnidade = root.findViewById<EditText>(R.id.edtUnidade)
    private val edtObservacoes = root.findViewById<EditText>(R.id.edtObservacoes)
    private val btnFoto = root.findViewById<Button>(R.id.btnFoto)
    private val imgFoto = root.findViewById<ImageView>(R.id.imgFoto)
    private val txtFoto = root.findViewById<TextView>(R.id.txtFoto)
    private val btnLocalizacao = root.findViewById<Button>(R.id.btnLocalizacao)
    private val txtLocalizacao = root.findViewById<TextView>(R.id.txtLocalizacao)
    private val txtErro = root.findViewById<TextView>(R.id.txtErro)
    private val btnGuardar = root.findViewById<Button>(R.id.btnGuardar)
    private val btnRonda = root.findViewById<Button>(R.id.btnRonda)
    private val btnNota = root.findViewById<Button>(R.id.btnNota)

    private var fotoPath: String? = null
    private var localizacao: LocalizacaoData? = null
    private var pendingFotoPath: String? = null

    init {
        val tipos = arrayOf("Ocorrência", "Pessoa Procurada", "Acidente/Incidente", "Nota/Mensagem", "Outro")
        ArrayAdapter(root.context, android.R.layout.simple_spinner_item, tipos).also { adapter ->
            adapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item)
            spinnerTipo.adapter = adapter
        }
        spinnerTipo.setSelection(0)

        val prioridades = arrayOf("Normal", "Alta", "Crítica")
        ArrayAdapter(root.context, android.R.layout.simple_spinner_item, prioridades).also { adapter ->
            adapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item)
            spinnerPrioridade.adapter = adapter
        }

        UiStyle.aplicarPilula(txtErro, UiStyle.WARN_BG, UiStyle.WARN_FG, 12f)
        UiStyle.aplicarCartao(imgFoto, UiStyle.ORANGE_SOFT, UiStyle.BORDER_LIGHT, 16f, 1f, 2f)

        btnFoto.setOnClickListener { capturarFoto() }
        btnLocalizacao.setOnClickListener { obterLocalizacao() }
        btnGuardar.setOnClickListener { guardar() }
        btnRonda.setOnClickListener { registarRonda() }
        btnNota.setOnClickListener { enviarNota() }
    }

    private fun capturarFoto() {
        val (file, uri) = PhotoHelper.novoFicheiro(btnFoto.context)
        pendingFotoPath = file.absolutePath
        onSolicitarCamera(uri, file.absolutePath)
    }

    fun onFotoCapturada(sucesso: Boolean) {
        if (!sucesso) {
            pendingFotoPath = null
            return
        }
        val path = pendingFotoPath ?: return
        val origem = File(path)
        if (!origem.exists()) {
            pendingFotoPath = null
            erro("Ficheiro da fotografia não encontrado.")
            return
        }
        val compactado = PhotoHelper.compactarSeNecessario(origem)
        fotoPath = compactado.absolutePath
        PhotoHelper.carregarImagem(imgFoto, fotoPath)
        txtFoto.text = "Fotografia pronta: ${compactado.name}"
        esconderErro()
        pendingFotoPath = null
    }

    fun tentarLocalizacao() {
        obterLocalizacao()
    }

    private fun obterLocalizacao() {
        if (!locationHelper.temPermissao()) {
            onSolicitarLocalizacao()
            return
        }
        txtLocalizacao.text = "A obter localização…"
        locationHelper.obterLocalizacao { loc ->
            definirLocalizacao(loc)
        }
    }

    fun definirLocalizacao(loc: LocalizacaoData?) {
        localizacao = loc
        txtLocalizacao.text = if (loc == null) {
            "Localização indisponível — pode guardar sem GPS."
        } else {
            "GPS: %.6f, %.6f%s".format(
                loc.latitude,
                loc.longitude,
                loc.precisaoMetros?.let { " • ±${it.toInt()} m" } ?: ""
            )
        }
    }

    /** Checkpoint de ronda: guarda só a posição GPS como ocorrência tipo "Ronda". */
    private fun registarRonda() {
        if (localizacao == null) {
            erro("Obtenha primeiro a localização (botão «OBTER LOCALIZAÇÃO»).")
            return
        }
        esconderErro()
        onGuardar(
            OcorrenciaEnvio(
                id = UUID.randomUUID().toString(),
                tipo = "Ronda",
                titulo = "Checkpoint de ronda",
                numeroRegisto = null,
                unidade = edtUnidade.text.toString().trim().ifBlank { null },
                observacoes = "Posição registada automaticamente durante ronda.",
                latitude = localizacao?.latitude,
                longitude = localizacao?.longitude,
                precisaoMetros = localizacao?.precisaoMetros?.toDouble(),
                prioridade = "Normal",
                criadoEmDispositivo = Instant.now().toString(),
                fotoPath = null,
                fotoNome = null
            )
        )
        Toast.makeText(appContext, "Ronda registada.", Toast.LENGTH_SHORT).show()
    }

    /** Nota/mensagem rápida do operador — não exige fotografia. */
    private fun enviarNota() {
        val titulo = edtTitulo.text.toString().trim()
        val observacoes = edtObservacoes.text.toString().trim()
        when {
            titulo.isBlank() && observacoes.isBlank() ->
                erro("Escreva um título ou observações para a nota.")
            else -> {
                esconderErro()
                onGuardar(
                    OcorrenciaEnvio(
                        id = UUID.randomUUID().toString(),
                        tipo = "Nota/Mensagem",
                        titulo = titulo.ifBlank { "Nota do operador" },
                        numeroRegisto = edtNumeroRegisto.text.toString().trim().ifBlank { null },
                        unidade = edtUnidade.text.toString().trim().ifBlank { null },
                        observacoes = observacoes.ifBlank { titulo },
                        latitude = localizacao?.latitude,
                        longitude = localizacao?.longitude,
                        precisaoMetros = localizacao?.precisaoMetros?.toDouble(),
                        prioridade = spinnerPrioridade.selectedItem?.toString() ?: "Normal",
                        criadoEmDispositivo = Instant.now().toString(),
                        fotoPath = fotoPath,
                        fotoNome = fotoPath?.let { File(it).name }
                    )
                )
                Toast.makeText(appContext, "Nota enviada para sincronização.", Toast.LENGTH_SHORT).show()
            }
        }
    }

    private fun guardar() {
        val titulo = edtTitulo.text.toString().trim()
        val observacoes = edtObservacoes.text.toString().trim()
        val numeroRegisto = edtNumeroRegisto.text.toString().trim().ifBlank { null }
        val unidade = edtUnidade.text.toString().trim().ifBlank { null }
        val ehNota = spinnerTipo.selectedItem?.toString() == "Nota/Mensagem"

        when {
            titulo.isBlank() -> erro("O título é obrigatório.")
            observacoes.isBlank() -> erro("As observações são obrigatórias.")
            !ehNota && fotoPath.isNullOrBlank() -> erro("Capture a fotografia da ocorrência.")
            else -> {
                esconderErro()
                val item = OcorrenciaEnvio(
                    id = UUID.randomUUID().toString(),
                    tipo = spinnerTipo.selectedItem?.toString(),
                    titulo = titulo,
                    numeroRegisto = numeroRegisto,
                    unidade = unidade,
                    observacoes = observacoes,
                    latitude = localizacao?.latitude,
                    longitude = localizacao?.longitude,
                    precisaoMetros = localizacao?.precisaoMetros?.toDouble(),
                    prioridade = spinnerPrioridade.selectedItem?.toString() ?: "Normal",
                    criadoEmDispositivo = Instant.now().toString(),
                    fotoPath = fotoPath,
                    fotoNome = fotoPath?.let { File(it).name }
                )
                onGuardar(item)
            }
        }
    }

    fun limpar() {
        edtTitulo.setText("")
        edtNumeroRegisto.setText("")
        edtUnidade.setText("")
        edtObservacoes.setText("")
        spinnerTipo.setSelection(0)
        spinnerPrioridade.setSelection(0)
        fotoPath = null
        localizacao = null
        pendingFotoPath = null
        imgFoto.setImageDrawable(null)
        txtFoto.text = "Nenhuma fotografia capturada"
        txtLocalizacao.text = "Localização não obtida"
        esconderErro()
    }

    private fun erro(mensagem: String) {
        txtErro.text = mensagem
        txtErro.visibility = View.VISIBLE
        Toast.makeText(appContext, mensagem, Toast.LENGTH_SHORT).show()
    }

    private fun esconderErro() {
        txtErro.visibility = View.GONE
    }
}