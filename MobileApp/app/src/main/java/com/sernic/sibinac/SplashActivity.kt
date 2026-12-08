package com.sernic.sibinac

import android.content.Intent
import android.content.res.Configuration
import android.os.Bundle
import android.os.Handler
import android.os.Looper
import androidx.appcompat.app.AppCompatActivity
import androidx.appcompat.app.AppCompatDelegate
import com.sernic.sibinac.data.AppDatabase

class SplashActivity : AppCompatActivity() {

    override fun attachBaseContext(newBase: android.content.Context) {
        // Aplica o tamanho de texto guardado nas definições (SQLite)
        val db = AppDatabase(newBase)
        val modoCampo = try { db.obterDefinicao("campo", "0") } catch (_: Exception) { "0" }
        val escala = try {
            when {
                modoCampo == "1" -> 1.3f
                else -> when (db.obterDefinicao("texto", "medio")) {
                    "pequeno" -> 0.85f
                    "grande" -> 1.15f
                    else -> 1.0f
                }
            }
        } catch (_: Exception) { 1.0f }
        val config = Configuration(newBase.resources.configuration)
        config.fontScale = escala
        super.attachBaseContext(newBase.createConfigurationContext(config))
    }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        // Aplica o tema guardado nas definições (SQLite)
        try {
            val dbApp = AppDatabase(this)
            val modoCampoApp = try { dbApp.obterDefinicao("campo", "0") } catch (_: Exception) { "0" }
            when {
                modoCampoApp == "1" -> AppCompatDelegate.setDefaultNightMode(AppCompatDelegate.MODE_NIGHT_YES)
                else -> when (dbApp.obterDefinicao("tema", "sistema")) {
                    "claro" -> AppCompatDelegate.setDefaultNightMode(AppCompatDelegate.MODE_NIGHT_NO)
                    "escuro" -> AppCompatDelegate.setDefaultNightMode(AppCompatDelegate.MODE_NIGHT_YES)
                    else -> AppCompatDelegate.setDefaultNightMode(AppCompatDelegate.MODE_NIGHT_FOLLOW_SYSTEM)
                }
            }
        } catch (_: Exception) { }

        setContentView(R.layout.activity_splash)

        Handler(Looper.getMainLooper()).postDelayed({
            startActivity(Intent(this, MainActivity::class.java))
            finish()
        }, 1600)
    }
}
