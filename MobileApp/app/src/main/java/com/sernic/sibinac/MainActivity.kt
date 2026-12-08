package com.sernic.sibinac

import android.Manifest
import android.app.AlertDialog
import android.app.NotificationChannel
import android.app.NotificationManager
import android.app.PendingIntent
import android.content.Intent
import android.content.pm.PackageManager
import android.os.Build
import android.content.res.Configuration
import android.net.Uri
import android.os.Bundle
import android.provider.MediaStore
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import android.widget.FrameLayout
import android.widget.ImageView
import android.widget.ScrollView
import android.widget.TextView
import android.widget.Toast
import androidx.activity.result.contract.ActivityResultContracts
import androidx.appcompat.app.AppCompatActivity
import androidx.biometric.BiometricManager
import androidx.biometric.BiometricPrompt
import androidx.core.content.ContextCompat
import androidx.lifecycle.lifecycleScope
import com.sernic.sibinac.data.AppDatabase
import com.sernic.sibinac.data.OcorrenciaEnvio
import com.sernic.sibinac.data.Prefs
import com.sernic.sibinac.data.Usuario
import com.sernic.sibinac.location.LocationHelper
import com.sernic.sibinac.network.ApiClient
import com.sernic.sibinac.sync.SyncManager
import com.sernic.sibinac.ui.AlertsScreen
import com.sernic.sibinac.ui.HomeScreen
import com.sernic.sibinac.ui.LoginScreen
import com.sernic.sibinac.ui.OccurrenceFormScreen
import com.sernic.sibinac.ui.OccurrencesScreen
import com.sernic.sibinac.ui.SearchScreen
import com.sernic.sibinac.ui.SettingsScreen
import com.sernic.sibinac.ui.TrackingScreen
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext
import org.json.JSONObject

class MainActivity : AppCompatActivity() {

    private lateinit var prefs: Prefs
    private lateinit var db: AppDatabase
    private lateinit var api: ApiClient
    private lateinit var sync: SyncManager
    private lateinit var locationHelper: LocationHelper

    private lateinit var content: FrameLayout
    private lateinit var tabsStrip: ViewGroup
    private lateinit var chromeTop: View
    private lateinit var chromeBottom: View
    private lateinit var drawerPanel: View
    private lateinit var drawerScrim: View
    private lateinit var txtOffline: TextView
    private lateinit var txtDrawerNome: TextView
    private lateinit var txtDrawerNivel: TextView
    private lateinit var txtDrawerAvatar: TextView

    private var usuario: Usuario? = null
    private var loginScreen: LoginScreen? = null
    private var homeScreen: HomeScreen? = null
    private var searchScreen: SearchScreen? = null
    private var alertsScreen: AlertsScreen? = null
    private var occurrencesScreen: OccurrencesScreen? = null
    private var occurrenceForm: OccurrenceFormScreen? = null
    private var trackingScreen: TrackingScreen? = null
    private var settingsScreen: SettingsScreen? = null

    private val telas = mutableMapOf<Int, View>()
    private val navIds = listOf(
        R.id.nav_pesquisa, R.id.nav_alertas, R.id.nav_home,
        R.id.nav_ocorrencias, R.id.nav_nova
    )

    private val cameraLauncher = registerForActivityResult(ActivityResultContracts.StartActivityForResult()) { resultado ->
        occurrenceForm?.onFotoCapturada(resultado.resultCode == RESULT_OK)
    }

    private val locationPermissionLauncher = registerForActivityResult(
        ActivityResultContracts.RequestMultiplePermissions()
    ) { resultados ->
        if (resultados.values.any { it }) {
            occurrenceForm?.tentarLocalizacao()
        } else {
            Toast.makeText(this, "Permissão de localização negada.", Toast.LENGTH_LONG).show()
        }
    }

    override fun attachBaseContext(newBase: android.content.Context) {
        val dbBoot = AppDatabase(newBase)
        val modoCampoBoot = try { dbBoot.obterDefinicao("campo", "0") } catch (_: Exception) { "0" }
        val escala = try {
            when {
                modoCampoBoot == "1" -> 1.3f
                else -> when (dbBoot.obterDefinicao("texto", "medio")) {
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
        setContentView(R.layout.activity_main)

        prefs = Prefs(this)
        db = AppDatabase(this)
        locationHelper = LocationHelper(this)
        api = ApiClient(prefs) {
            runOnUiThread { encerrarSessao("Sessão expirada. Autentique novamente.") }
        }
        sync = SyncManager(this, api, db, lifecycleScope)

        content = findViewById(R.id.content)
        tabsStrip = findViewById(R.id.tabsStrip)
        chromeTop = findViewById(R.id.chromeTop)
        chromeBottom = findViewById(R.id.bottomNav)
        drawerPanel = findViewById(R.id.drawerPanel)
        drawerScrim = findViewById(R.id.drawerScrim)
        txtOffline = findViewById(R.id.txtOffline)
        txtDrawerAvatar = findViewById(R.id.txtDrawerAvatar)
        txtDrawerNome = findViewById(R.id.txtDrawerNome)
        txtDrawerNivel = findViewById(R.id.txtDrawerNivel)

        findViewById<View>(R.id.btnMenuTop).setOnClickListener { abrirDrawer() }
        findViewById<View>(R.id.btnNotificacoesTop).setOnClickListener { mostrarNotificacoes() }
        drawerScrim.setOnClickListener { fecharDrawer() }
        findViewById<View>(R.id.btnSair).setOnClickListener { confirmarSaida() }

        // Tabs de categorias
        navIds.forEach { id -> tabsStrip.findViewById<View>(id).setOnClickListener { selecionarAba(id) } }

        // Itens do menu lateral
        val mapaDrawer = mapOf(
            R.id.drawer_home to R.id.nav_home,
            R.id.drawer_pesquisa to R.id.nav_pesquisa,
            R.id.drawer_alertas to R.id.nav_alertas,
            R.id.drawer_ocorrencias to R.id.nav_ocorrencias,
            R.id.drawer_nova to R.id.nav_nova,
            R.id.drawer_estado to R.id.nav_estado
        )
        mapaDrawer.forEach { (drawerId, navId) ->
            findViewById<View>(drawerId).setOnClickListener {
                selecionarAba(navId)
                fecharDrawer()
            }
        }
        findViewById<View>(R.id.drawer_definicoes).setOnClickListener {
            mostrarDefinicoes()
            fecharDrawer()
        }

        sync.onPendentesAlterados = { pendentes -> atualizarInfoPendentes(pendentes) }
        if (Build.VERSION.SDK_INT >= 33 &&
            ContextCompat.checkSelfPermission(this, Manifest.permission.POST_NOTIFICATIONS) != PackageManager.PERMISSION_GRANTED
        ) {
            requestPermissions(arrayOf(Manifest.permission.POST_NOTIFICATIONS), 1001)
        }
        iniciarPollNotificacoes()
        sync.onOnlineChange = { online -> atualizarEstadoRede(online) }
        sync.onSessaoExpirada = {
            runOnUiThread { encerrarSessao("Sessão expirada. Autentique novamente.") }
        }
        sync.iniciar()
    }

    private var sessaoVerificada = false

    override fun onResume() {
        super.onResume()
        // A verificação de sessão (e o eventual prompt biométrico) tem de
        // correr depois do onResume — chamá-la no onCreate faz o
        // BiometricPrompt falhar e a app fechar logo após o splash.
        if (!sessaoVerificada) {
            sessaoVerificada = true
            verificarSessao()
        }
    }

    override fun onDestroy() {
        sync.parar()
        handlerNotificacoes.removeCallbacksAndMessages(null)
        super.onDestroy()
    }

    // ------------------------------------------------------------------
    // Drawer lateral
    // ------------------------------------------------------------------

    private fun abrirDrawer() {
        if (drawerPanel.visibility == View.VISIBLE) return
        drawerScrim.visibility = View.VISIBLE
        drawerScrim.alpha = 0f
        drawerPanel.visibility = View.VISIBLE
        drawerPanel.translationX = -drawerPanel.width.coerceAtLeast(1).toFloat()
        drawerPanel.animate().translationX(0f).setDuration(220).start()
        drawerScrim.animate().alpha(1f).setDuration(220).start()
    }

    private fun fecharDrawer() {
        if (drawerPanel.visibility != View.VISIBLE) return
        drawerPanel.animate().translationX(-drawerPanel.width.toFloat()).setDuration(200)
            .withEndAction { drawerPanel.visibility = View.GONE }
            .start()
        drawerScrim.animate().alpha(0f).setDuration(200)
            .withEndAction { drawerScrim.visibility = View.GONE }
            .start()
    }

    // ------------------------------------------------------------------
    // Sessão e biometria
    // ------------------------------------------------------------------

    private fun verificarSessao() {
        if (prefs.token.isNullOrBlank()) {
            mostrarLogin()
            return
        }
        if (prefs.biometriaAtivo && temBiometria()) {
            mostrarPromptBiometrico { validarSessao() }
        } else {
            validarSessao()
        }
    }

    private fun validarSessao() {
        lifecycleScope.launch {
            try {
                val u = api.me()
                if (u != null) mostrarPortal(u) else mostrarLogin()
            } catch (e: Exception) {
                prefs.limparSessao()
                mostrarLogin("Não foi possível validar a sessão no servidor.")
            }
        }
    }

    fun temBiometria(): Boolean {
        val bm = BiometricManager.from(this)
        return bm.canAuthenticate(BiometricManager.Authenticators.BIOMETRIC_WEAK or
            BiometricManager.Authenticators.DEVICE_CREDENTIAL) ==
            BiometricManager.BIOMETRIC_SUCCESS
    }

    fun mostrarPromptBiometrico(onSucesso: () -> Unit) {
        val executor = ContextCompat.getMainExecutor(this)
        val prompt = BiometricPrompt(this, executor,
            object : BiometricPrompt.AuthenticationCallback() {
                override fun onAuthenticationSucceeded(result: BiometricPrompt.AuthenticationResult) {
                    onSucesso()
                }

                override fun onAuthenticationError(code: Int, errString: CharSequence) {
                    mostrarLogin("Autenticação biométrica cancelada ou falhou.")
                }
            })
        val info = BiometricPrompt.PromptInfo.Builder()
            .setTitle("SIBINAC")
            .setSubtitle("Confirme a sua identidade para entrar")
            .setNegativeButtonText("Usar palavra-passe")
            .build()
        prompt.authenticate(info)
    }

    private fun mostrarDefinicoes() {
        val info = usuario?.let {
            "${it.nomeExibicao}\n${it.perfil ?: "Utilizador"} • ${it.nivelNome}\n${prefs.serverUrl}"
        } ?: prefs.serverUrl
        val root = LayoutInflater.from(this).inflate(R.layout.view_definicoes, content, false)
        settingsScreen = SettingsScreen(
            root = root,
            context = this,
            api = api,
            db = db,
            prefs = prefs,
            scope = lifecycleScope,
            temBiometria = temBiometria(),
            onVoltar = { selecionarAba(R.id.nav_home) },
            onSincronizar = { sync.sincronizar(forcar = true) },
            textoConta = info
        )
        content.removeAllViews()
        content.addView(root)
    }

    private fun mostrarLogin(mensagem: String? = null) {
        usuario = null
        telas.clear()
        loginScreen = null
        homeScreen = null
        searchScreen = null
        alertsScreen = null
        occurrencesScreen = null
        occurrenceForm = null
        trackingScreen = null

        fecharDrawer()
        txtOffline.visibility = View.GONE
        chromeTop.visibility = View.GONE
        chromeBottom.visibility = View.GONE

        val view = LayoutInflater.from(this).inflate(R.layout.view_login, content, false)
        loginScreen = LoginScreen(view, api, prefs, lifecycleScope, temBiometria() && prefs.biometriaAtivo, {
            mostrarPromptBiometrico { validarSessao() }
        }) { u ->
            mostrarPortal(u)
        }
        content.removeAllViews()
        content.addView(view)
        mensagem?.let { loginScreen?.definirErro(it) }
    }

    private fun mostrarPortal(u: Usuario) {
        usuario = u
        telas.clear()
        chromeTop.visibility = View.VISIBLE
        chromeBottom.visibility = View.VISIBLE

        val homeRoot = LayoutInflater.from(this).inflate(R.layout.view_home, content, false)
        homeScreen = HomeScreen(homeRoot, api, db, lifecycleScope, u) { id -> selecionarAba(id) }

        val searchRoot = LayoutInflater.from(this).inflate(R.layout.view_search, content, false)
        searchScreen = SearchScreen(searchRoot, api, db, lifecycleScope)

        val alertsRoot = LayoutInflater.from(this).inflate(R.layout.view_alertas, content, false)
        alertsScreen = AlertsScreen(alertsRoot, api, lifecycleScope)

        val occurrencesRoot = LayoutInflater.from(this).inflate(R.layout.view_ocorrencias, content, false)
        occurrencesScreen = OccurrencesScreen(occurrencesRoot, api, db, lifecycleScope, u.nivel)

        val formRoot = LayoutInflater.from(this).inflate(R.layout.view_ocorrencia_form, content, false)
        occurrenceForm = OccurrenceFormScreen(
            root = formRoot,
            locationHelper = locationHelper,
            onSolicitarCamera = { uri, _ ->
                val intent = Intent(MediaStore.ACTION_IMAGE_CAPTURE)
                    .putExtra(MediaStore.EXTRA_OUTPUT, uri)
                    .addFlags(Intent.FLAG_GRANT_WRITE_URI_PERMISSION)
                cameraLauncher.launch(intent)
            },
            onSolicitarLocalizacao = { solicitarPermissaoLocalizacao() },
            onGuardar = { item -> guardarOcorrencia(item) }
        )

        val trackingRoot = LayoutInflater.from(this).inflate(R.layout.view_estado, content, false)
        trackingScreen = TrackingScreen(trackingRoot, api, db, lifecycleScope)

        telas[R.id.nav_home] = homeRoot
        telas[R.id.nav_pesquisa] = searchRoot
        telas[R.id.nav_alertas] = alertsRoot
        telas[R.id.nav_ocorrencias] = occurrencesRoot
        telas[R.id.nav_nova] = formRoot
        telas[R.id.nav_estado] = trackingRoot

        atualizarInfoUsuario(u)
        atualizarEstadoRede(sync.isOnline())
        lifecycleScope.launch {
            val pendentes = runCatching {
                withContext(Dispatchers.IO) { db.contarPendentes() }
            }.getOrDefault(0)
            atualizarInfoPendentes(pendentes)
        }
        selecionarAba(R.id.nav_home)
    }

    private fun selecionarAba(itemId: Int) {
        val view = telas[itemId] ?: return
        content.removeAllViews()
        content.addView(view)

        when (itemId) {
            R.id.nav_home -> homeScreen?.carregar()
            R.id.nav_alertas -> alertsScreen?.carregar()
            R.id.nav_ocorrencias -> occurrencesScreen?.carregar()
            R.id.nav_nova -> occurrenceForm?.limpar()
        }

        atualizarAbaSelecionada(itemId)
    }

    private fun atualizarAbaSelecionada(itemId: Int) {
        val corAtivaFundo = android.graphics.Color.parseColor("#E9AC00")
        val corAtivaIcone = android.graphics.Color.parseColor("#7A1F04")
        val corAtivaTexto = android.graphics.Color.WHITE
        val corInativaIcone = android.graphics.Color.WHITE
        val corInativaTexto = android.graphics.Color.parseColor("#B3FFFFFF")

        navIds.forEach { id ->
            val item = tabsStrip.findViewById<ViewGroup>(id)
            val ativo = id == itemId

            // Estrutura: [0] = círculo do ícone (FrameLayout), [1] = etiqueta
            val circulo = item.getChildAt(0)
            val icone = (circulo as? ViewGroup)?.getChildAt(0) as? ImageView
            val etiqueta = item.getChildAt(1) as? TextView

            if (ativo) {
                circulo?.background = android.graphics.drawable.GradientDrawable()
                    .apply {
                        shape = android.graphics.drawable.GradientDrawable.OVAL
                        setColor(corAtivaFundo)
                    }
                icone?.setColorFilter(corAtivaIcone)
                etiqueta?.setTextColor(corAtivaTexto)
            } else {
                circulo?.setBackgroundResource(R.drawable.tab_circle)
                icone?.setColorFilter(corInativaIcone)
                etiqueta?.setTextColor(corInativaTexto)
            }
            item.alpha = if (ativo) 1.0f else 0.85f
        }
    }

    private fun guardarOcorrencia(item: OcorrenciaEnvio) {
        lifecycleScope.launch {
            withContext(Dispatchers.IO) { runCatching { db.guardarOcorrencia(item) } }
            occurrenceForm?.limpar()
            Toast.makeText(this@MainActivity, "Ocorrência guardada na fila local.", Toast.LENGTH_LONG).show()
            selecionarAba(R.id.nav_ocorrencias)
            sync.sincronizar()
        }
    }

    private fun solicitarPermissaoLocalizacao() {
        val fine = ContextCompat.checkSelfPermission(this, Manifest.permission.ACCESS_FINE_LOCATION)
        val coarse = ContextCompat.checkSelfPermission(this, Manifest.permission.ACCESS_COARSE_LOCATION)
        if (fine == PackageManager.PERMISSION_GRANTED || coarse == PackageManager.PERMISSION_GRANTED) {
            occurrenceForm?.tentarLocalizacao()
        } else {
            locationPermissionLauncher.launch(
                arrayOf(Manifest.permission.ACCESS_FINE_LOCATION, Manifest.permission.ACCESS_COARSE_LOCATION)
            )
        }
    }

    private fun atualizarInfoUsuario(u: Usuario) {
        val inicial = u.nomeExibicao.firstOrNull()?.uppercaseChar() ?: '?'
        txtDrawerAvatar.text = inicial.toString()
        txtDrawerNome.text = u.nomeExibicao
        txtDrawerNivel.text = "${u.perfil ?: "Utilizador"} • ${u.nivelNome}"
    }

    private fun atualizarInfoPendentes(pendentes: Int) {
        val u = usuario ?: return
        txtDrawerNivel.text = "${u.perfil ?: "Utilizador"} • ${u.nivelNome}" +
            if (pendentes > 0) " • $pendentes pendentes" else ""
    }

    private fun atualizarEstadoRede(online: Boolean) {
        txtOffline.visibility = if (online || usuario == null) View.GONE else View.VISIBLE
    }

    // ------------------------------------------------------------------
    // Notificações locais (polling de alertas enquanto a app está aberta)
    // ------------------------------------------------------------------

    private var ultimoTotalAlertas = -1
    private val handlerNotificacoes = android.os.Handler(android.os.Looper.getMainLooper())

    private fun iniciarPollNotificacoes() {
        handlerNotificacoes.removeCallbacksAndMessages(null)
        handlerNotificacoes.postDelayed(object : Runnable {
            override fun run() {
                verificarAlertasNotificacao()
                handlerNotificacoes.postDelayed(this, 60_000)
            }
        }, 30_000)
    }

    private fun verificarAlertasNotificacao() {
        if (usuario == null) return
        lifecycleScope.launch {
            try {
                val resp = api.alertas(50)
                val total = resp.optJSONArray("alertas")?.length() ?: 0
                if (total > 0 && total != ultimoTotalAlertas) {
                    ultimoTotalAlertas = total
                    notificarAlertas(total)
                } else if (total == 0) {
                    ultimoTotalAlertas = 0
                }
            } catch (_: Exception) { }
        }
    }

    private fun notificarAlertas(total: Int) {
        val nm = getSystemService(NotificationManager::class.java) ?: return
        if (Build.VERSION.SDK_INT >= 26) {
            nm.createNotificationChannel(
                NotificationChannel("alertas", "Alertas SIBINAC", NotificationManager.IMPORTANCE_HIGH)
            )
        }
        val intent = PendingIntent.getActivity(
            this, 0, Intent(this, MainActivity::class.java),
            PendingIntent.FLAG_UPDATE_CURRENT or PendingIntent.FLAG_IMMUTABLE
        )
        val notificacao = androidx.core.app.NotificationCompat.Builder(this, "alertas")
            .setSmallIcon(R.drawable.ic_nav_alert)
            .setContentTitle("SIBINAC — Alertas")
            .setContentText("$total alerta(s) crítico(s) requerem atenção.")
            .setContentIntent(intent)
            .setAutoCancel(true)
            .build()
        nm.notify(1001, notificacao)
    }

    private fun confirmarSaida() {
        AlertDialog.Builder(this)
            .setTitle("Sair")
            .setMessage("Deseja sair do sistema?")
            .setPositiveButton("SIM") { _, _ -> terminarSessao() }
            .setNegativeButton("NÃO", null)
            .show()
    }

    private fun mostrarNotificacoes() {
        lifecycleScope.launch {
            val pendentes = withContext(Dispatchers.IO) {
                runCatching { db.contarPendentes() }.getOrDefault(0)
            }

            var alertas = -1
            var registosHoje = -1L
            var procurados = -1L
            var online = true
            try {
                val dash = api.dashboard()
                val totais = dash.optJSONObject("dashboard")?.optJSONObject("totais") ?: JSONObject()
                registosHoje = totais.optLong("hoje")
                procurados = totais.optLong("procurados")
            } catch (_: Exception) {
                online = false
            }
            try {
                val resp = api.alertas(10)
                alertas = resp.optJSONArray("alertas")?.length() ?: 0
            } catch (_: Exception) {
                // sem ligação ou sem permissão — mantém -1
            }

            val linhas = mutableListOf<String>()
            if (pendentes > 0) {
                linhas.add("• $pendentes ocorrência(s) pendente(s) de sincronização")
            }
            if (alertas > 0) {
                linhas.add("• $alertas alerta(s) crítico(s) no servidor")
            } else if (alertas == 0) {
                linhas.add("• Sem alertas críticos no servidor")
            }
            if (registosHoje >= 0) {
                linhas.add("• Hoje: $registosHoje registo(s) • $procurados procurado(s)")
            }
            if (!online) {
                linhas.add("• Sem ligação ao servidor — dados apenas locais")
            }

            val mensagem = if (linhas.isEmpty()) {
                "Sem notificações no momento."
            } else {
                linhas.joinToString("\n")
            }

            val scroll = ScrollView(this@MainActivity)
            val texto = TextView(this@MainActivity).apply {
                text = mensagem
                textSize = 14f
                setPadding(48, 36, 48, 24)
                setTextColor(android.graphics.Color.parseColor("#1F2937"))
            }
            scroll.addView(texto)

            AlertDialog.Builder(this@MainActivity)
                .setTitle("Notificações")
                .setView(scroll)
                .setPositiveButton("VER ALERTAS") { _, _ -> selecionarAba(R.id.nav_alertas) }
                .setNegativeButton("FECHAR", null)
                .show()
        }
    }

    private fun terminarSessao() {
        lifecycleScope.launch {
            try { api.logout() } catch (_: Exception) { }
            withContext(Dispatchers.IO) { runCatching { db.limparCache() } }
            prefs.limparSessao()
            mostrarLogin()
        }
    }

    private fun encerrarSessao(mensagem: String) {
        if (usuario == null && loginScreen != null) return
        prefs.limparSessao()
        mostrarLogin(mensagem)
    }
}
