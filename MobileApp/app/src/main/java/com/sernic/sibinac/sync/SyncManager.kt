package com.sernic.sibinac.sync

import android.content.Context
import android.net.ConnectivityManager
import android.net.Network
import android.net.NetworkCapabilities
import android.net.NetworkRequest
import com.sernic.sibinac.data.AppDatabase
import com.sernic.sibinac.data.OcorrenciaEnvio
import com.sernic.sibinac.network.ApiClient
import com.sernic.sibinac.network.ApiException
import com.sernic.sibinac.network.SessaoExpiradaException
import java.io.IOException
import java.time.Instant
import java.util.UUID
import kotlinx.coroutines.CoroutineScope
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.Job
import kotlinx.coroutines.launch
import kotlinx.coroutines.sync.Mutex
import kotlinx.coroutines.sync.withLock
import kotlinx.coroutines.withContext
import org.json.JSONObject

class SyncManager(
    context: Context,
    private val api: ApiClient,
    private val db: AppDatabase,
    private val scope: CoroutineScope
) {
    private val connectivity = context.getSystemService(Context.CONNECTIVITY_SERVICE) as ConnectivityManager
    private val mutex = Mutex()
    private var callback: ConnectivityManager.NetworkCallback? = null
    private var job: Job? = null

    var onPendentesAlterados: ((Int) -> Unit)? = null
    var onSessaoExpirada: (() -> Unit)? = null
    var onEstadoSync: ((String) -> Unit)? = null
    var onOnlineChange: ((Boolean) -> Unit)? = null

    fun iniciar() {
        if (callback != null) return
        val request = NetworkRequest.Builder()
            .addCapability(NetworkCapabilities.NET_CAPABILITY_INTERNET)
            .build()
        val cb = object : ConnectivityManager.NetworkCallback() {
            override fun onAvailable(network: Network) {
                onOnlineChange?.invoke(true)
                sincronizar()
            }

            override fun onLost(network: Network) {
                onOnlineChange?.invoke(isOnline())
            }
        }
        callback = cb
        connectivity.registerNetworkCallback(request, cb)
        sincronizar()
    }

    fun parar() {
        callback?.let { runCatching { connectivity.unregisterNetworkCallback(it) } }
        callback = null
        job?.cancel()
        job = null
    }

    fun isOnline(): Boolean {
        val network = connectivity.activeNetwork ?: return false
        val caps = connectivity.getNetworkCapabilities(network) ?: return false
        return caps.hasCapability(NetworkCapabilities.NET_CAPABILITY_INTERNET)
    }

    fun sincronizar(forcar: Boolean = false) {
        if (job?.isActive == true) return
        job = scope.launch {
            mutex.withLock {
                if (!forcar) {
                    val auto = withContext(Dispatchers.IO) {
                        runCatching { db.obterDefinicao("sync_auto", "1") }.getOrDefault("1")
                    }
                    if (auto != "1") {
                        notificarPendentes()
                        return@withLock
                    }
                }
                if (!api.temToken) {
                    notificarPendentes()
                    return@withLock
                }
                onEstadoSync?.invoke("A sincronizar fila local…")
                sincronizarPendentes()
                notificarPendentes()
                onEstadoSync?.invoke("Sincronização concluída.")
            }
        }
    }

    private suspend fun sincronizarPendentes() {
        val pendentes = withContext(Dispatchers.IO) {
            runCatching {
                db.listarOcorrencias().filter { it["sincronizado"]?.toString() != "1" }
            }.getOrDefault(emptyList())
        }

        for (row in pendentes) {
            val id = row["id"]?.toString() ?: continue
            val item = OcorrenciaEnvio(
                id = id,
                tipo = row["tipo"]?.toString(),
                titulo = row["titulo"]?.toString().orEmpty(),
                numeroRegisto = row["numero_registo"]?.toString(),
                unidade = row["unidade"]?.toString(),
                observacoes = row["observacoes"]?.toString().orEmpty(),
                latitude = row["latitude"]?.toString()?.toDoubleOrNull(),
                longitude = row["longitude"]?.toString()?.toDoubleOrNull(),
                precisaoMetros = row["precisao_metros"]?.toString()?.toFloatOrNull()?.toDouble(),
                prioridade = row["prioridade"]?.toString() ?: "Normal",
                criadoEmDispositivo = row["criado_em_dispositivo"]?.toString() ?: Instant.now().toString(),
                fotoPath = row["foto_path"]?.toString(),
                fotoNome = row["foto_nome"]?.toString()
            )

            try {
                val resposta = api.criarOcorrencia(item)
                val ocorrencia = resposta.optJSONObject("ocorrencia") ?: JSONObject()
                withContext(Dispatchers.IO) {
                    db.marcarSincronizado(id, ocorrencia.optString("status", "Pendente de Revisão"))
                }
            } catch (e: SessaoExpiradaException) {
                onSessaoExpirada?.invoke()
                return
            } catch (e: ApiException) {
                if (e.status == 401) {
                    onSessaoExpirada?.invoke()
                    return
                }
                withContext(Dispatchers.IO) { db.registarErro(id, e.message ?: "Erro da API") }
            } catch (e: IOException) {
                withContext(Dispatchers.IO) { db.registarErro(id, "Sem ligação ao servidor") }
                return
            } catch (e: Exception) {
                withContext(Dispatchers.IO) { db.registarErro(id, e.message ?: "Erro inesperado") }
            }
        }
    }

    private suspend fun notificarPendentes() {
        val pendentes = withContext(Dispatchers.IO) {
            runCatching { db.contarPendentes() }.getOrDefault(0)
        }
        onPendentesAlterados?.invoke(pendentes)
    }

    companion object {
        fun novoId(): String = UUID.randomUUID().toString()
    }
}
