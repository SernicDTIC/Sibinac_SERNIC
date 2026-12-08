package com.sernic.sibinac

import android.app.Application
import android.os.Handler
import android.os.Looper
import android.widget.TextView
import android.widget.Toast
import java.io.File
import java.io.PrintWriter
import java.io.StringWriter
import java.text.SimpleDateFormat
import java.util.Date
import java.util.Locale
import kotlinx.coroutines.CoroutineScope
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.launch

class SibinacApp : Application() {

    override fun onCreate() {
        super.onCreate()

        val handlerPadrao = Thread.getDefaultUncaughtExceptionHandler()
        Thread.setDefaultUncaughtExceptionHandler { thread, throwable ->
            try {
                registarCrash(throwable)
            } catch (_: Throwable) { }
            handlerPadrao?.uncaughtException(thread, throwable)
        }
    }

    private fun registarCrash(throwable: Throwable) {
        val sw = StringWriter()
        throwable.printStackTrace(PrintWriter(sw))
        val stack = sw.toString()

        try {
            val dir = File(filesDir, "logs").apply { mkdirs() }
            val ficheiro = File(dir, "crash.log")
            val cabecalho = "[${SimpleDateFormat("yyyy-MM-dd HH:mm:ss", Locale.getDefault()).format(Date())}]\n"
            ficheiro.appendText(cabecalho + stack + "\n\n")
        } catch (_: Throwable) { }

        // Envia o crash para o servidor (best-effort)
        try {
            val prefs = com.sernic.sibinac.data.Prefs(this)
            val api = com.sernic.sibinac.network.ApiClient(prefs)
            val dispositivo = "${android.os.Build.MANUFACTURER} ${android.os.Build.MODEL} (Android ${android.os.Build.VERSION.RELEASE})"
            CoroutineScope(Dispatchers.IO).launch {
                api.reportarCrash(stack, dispositivo)
            }
        } catch (_: Throwable) { }

        // Mostra o erro no ecrã para diagnóstico imediato
        try {
            Handler(Looper.getMainLooper()).post {
                runCatching {
                    val texto = "ERRO FATAL:\n" +
                        (throwable.javaClass.simpleName) + ": " +
                        (throwable.message ?: "sem mensagem") +
                        "\n\n" + stack.take(1500)
                    val tv = TextView(this@SibinacApp).apply {
                        this.text = texto
                        textSize = 10f
                        setPadding(24, 24, 24, 24)
                    }
                    android.app.AlertDialog.Builder(this@SibinacApp)
                        .setTitle("SIBINAC — Erro")
                        .setView(tv)
                        .setCancelable(false)
                        .setPositiveButton("FECHAR") { _, _ ->
                            android.os.Process.killProcess(android.os.Process.myPid())
                        }
                        .show()
                }
            }
        } catch (_: Throwable) { }
    }
}
