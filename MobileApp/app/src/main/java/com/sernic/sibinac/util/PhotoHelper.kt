package com.sernic.sibinac.util

import android.content.Context
import android.graphics.Bitmap
import android.graphics.BitmapFactory
import android.graphics.Matrix
import android.net.Uri
import android.widget.ImageView
import androidx.core.content.FileProvider
import androidx.exifinterface.media.ExifInterface
import java.io.File
import java.io.FileOutputStream

object PhotoHelper {
    fun novoFicheiro(context: Context): Pair<File, Uri> {
        val dir = File(context.filesDir, "ocorrencias").apply { mkdirs() }
        val file = File(dir, "ocorrencia_${System.currentTimeMillis()}.jpg")
        val uri = FileProvider.getUriForFile(context, "${context.packageName}.fileprovider", file)
        return file to uri
    }

    fun carregarImagem(imageView: ImageView, caminho: String?) {
        if (caminho.isNullOrBlank() || !File(caminho).exists()) {
            imageView.setImageDrawable(null)
            return
        }

        val bounds = BitmapFactory.Options().apply { inJustDecodeBounds = true }
        BitmapFactory.decodeFile(caminho, bounds)
        if (bounds.outWidth <= 0 || bounds.outHeight <= 0) return

        var sample = 1
        while (bounds.outWidth / sample > 1600 || bounds.outHeight / sample > 1600) sample *= 2

        val opts = BitmapFactory.Options().apply { inSampleSize = sample }
        var bitmap = BitmapFactory.decodeFile(caminho, opts) ?: return
        bitmap = rodarConformeExif(caminho, bitmap)
        imageView.setImageBitmap(bitmap)
    }

    private fun rodarConformeExif(caminho: String, bitmap: Bitmap): Bitmap {
        val exif = runCatching { ExifInterface(caminho) }.getOrNull() ?: return bitmap
        val orientacao = exif.getAttributeInt(ExifInterface.TAG_ORIENTATION, ExifInterface.ORIENTATION_NORMAL)
        val graus = when (orientacao) {
            ExifInterface.ORIENTATION_ROTATE_90 -> 90f
            ExifInterface.ORIENTATION_ROTATE_180 -> 180f
            ExifInterface.ORIENTATION_ROTATE_270 -> 270f
            else -> 0f
        }
        if (graus == 0f) return bitmap
        val matrix = Matrix().apply { postRotate(graus) }
        return Bitmap.createBitmap(bitmap, 0, 0, bitmap.width, bitmap.height, matrix, true)
    }

    fun compactarSeNecessario(file: File): File {
        if (file.length() <= 8 * 1024 * 1024) return file
        val bitmap = BitmapFactory.decodeFile(file.absolutePath) ?: return file
        val saida = File(file.parentFile, file.nameWithoutExtension + "_compact.jpg")
        FileOutputStream(saida).use { out ->
            bitmap.compress(Bitmap.CompressFormat.JPEG, 82, out)
        }
        return saida
    }
}
