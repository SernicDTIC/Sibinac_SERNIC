package com.sernic.sibinac.ui

import android.graphics.Color
import android.graphics.drawable.GradientDrawable
import android.view.View
import android.widget.TextView

internal object UiStyle {
    const val ORANGE_PRIMARY = 0xFFEC3C0C.toInt()
    const val ORANGE_SOFT = 0xFFFFF7ED.toInt()
    const val DARK_SURFACE = 0xFF14171F.toInt()
    const val DARK_CARD = 0xFF1E2330.toInt()
    const val CARD_WHITE = 0xFFFFFFFF.toInt()
    const val BORDER_LIGHT = 0xFFE2E8F0.toInt()
    const val TEXT_DARK = 0xFF0F172A.toInt()
    const val TEXT_MUTED = 0xFF64748B.toInt()
    const val TEXT_LIGHT = 0xFFF8FAFC.toInt()
    const val SUCCESS_BG = 0xFFDCFCE7.toInt()
    const val SUCCESS_FG = 0xFF15803D.toInt()
    const val WARN_BG = 0xFFFFEDD5.toInt()
    const val WARN_FG = 0xFFC2410C.toInt()

    fun aplicarCartao(
        view: View,
        corFundo: Int = CARD_WHITE,
        corBorda: Int = BORDER_LIGHT,
        raioDp: Float = 18f,
        bordaDp: Float = 1f,
        elevacaoDp: Float = 3f
    ) {
        val density = view.resources.displayMetrics.density
        val drawable = GradientDrawable().apply {
            shape = GradientDrawable.RECTANGLE
            cornerRadius = raioDp * density
            setColor(corFundo)
            if (bordaDp > 0f) {
                setStroke((bordaDp * density).toInt().coerceAtLeast(1), corBorda)
            }
        }
        view.background = drawable
        view.elevation = elevacaoDp * density
    }

    fun aplicarPilula(
        view: TextView,
        corFundo: Int,
        corTexto: Int,
        raioDp: Float = 999f
    ) {
        val density = view.resources.displayMetrics.density
        view.background = GradientDrawable().apply {
            shape = GradientDrawable.RECTANGLE
            cornerRadius = raioDp * density
            setColor(corFundo)
        }
        view.setTextColor(corTexto)
    }

    fun aplicarBannerDestaque(view: View, corBase: Int = ORANGE_PRIMARY, raioDp: Float = 20f) {
        val density = view.resources.displayMetrics.density
        val corFim = escurecer(corBase, 0.85f)
        view.background = GradientDrawable(
            GradientDrawable.Orientation.TL_BR,
            intArrayOf(corBase, corFim)
        ).apply {
            shape = GradientDrawable.RECTANGLE
            cornerRadius = raioDp * density
        }
        view.elevation = 4f * density
    }

    private fun escurecer(color: Int, fator: Float): Int {
        val r = (Color.red(color) * fator).toInt().coerceIn(0, 255)
        val g = (Color.green(color) * fator).toInt().coerceIn(0, 255)
        val b = (Color.blue(color) * fator).toInt().coerceIn(0, 255)
        return Color.argb(Color.alpha(color), r, g, b)
    }
}