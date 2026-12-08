package com.sernic.sibinac.location

import android.Manifest
import android.content.Context
import android.content.pm.PackageManager
import android.location.Location
import android.location.LocationListener
import android.location.LocationManager
import android.os.Handler
import android.os.Looper
import androidx.core.content.ContextCompat
import com.sernic.sibinac.data.LocalizacaoData

class LocationHelper(context: Context) {
    private val appContext = context.applicationContext
    private val locationManager = appContext.getSystemService(Context.LOCATION_SERVICE) as LocationManager
    private val mainHandler = Handler(Looper.getMainLooper())

    fun temPermissao(): Boolean {
        return ContextCompat.checkSelfPermission(appContext, Manifest.permission.ACCESS_FINE_LOCATION) == PackageManager.PERMISSION_GRANTED ||
            ContextCompat.checkSelfPermission(appContext, Manifest.permission.ACCESS_COARSE_LOCATION) == PackageManager.PERMISSION_GRANTED
    }

    fun obterLocalizacao(callback: (LocalizacaoData?) -> Unit) {
        if (!temPermissao()) {
            callback(null)
            return
        }

        val providers = listOf(LocationManager.GPS_PROVIDER, LocationManager.NETWORK_PROVIDER)
            .filter { runCatching { locationManager.isProviderEnabled(it) }.getOrDefault(false) }

        val ultima = providers
            .mapNotNull { runCatching { locationManager.getLastKnownLocation(it) }.getOrNull() }
            .maxByOrNull { it.time }

        if (ultima != null && System.currentTimeMillis() - ultima.time < 60_000) {
            callback(ultima.toData())
            return
        }

        if (providers.isEmpty()) {
            callback(ultima?.toData())
            return
        }

        var concluido = false
        val listener = object : LocationListener {
            override fun onLocationChanged(location: Location) {
                if (!concluido) {
                    concluido = true
                    locationManager.removeUpdates(this)
                    callback(location.toData())
                }
            }

            @Deprecated("Deprecated in Java")
            override fun onStatusChanged(provider: String?, status: Int, extras: android.os.Bundle?) {}
        }

        mainHandler.postDelayed({
            if (!concluido) {
                concluido = true
                runCatching { locationManager.removeUpdates(listener) }
                callback(ultima?.toData())
            }
        }, 12_000)

        providers.forEach { provider ->
            runCatching { locationManager.requestSingleUpdate(provider, listener, Looper.getMainLooper()) }
        }
    }

    private fun Location.toData() = LocalizacaoData(
        latitude = latitude,
        longitude = longitude,
        precisaoMetros = if (hasAccuracy()) accuracy else null
    )
}
