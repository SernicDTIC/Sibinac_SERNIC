package com.sernic.sibinac.ui

import android.text.InputType
import android.view.View
import android.widget.Button
import android.widget.EditText
import android.widget.ImageButton
import android.widget.TextView
import android.widget.Toast
import com.sernic.sibinac.R
import com.sernic.sibinac.data.Prefs
import com.sernic.sibinac.data.Usuario
import com.sernic.sibinac.network.ApiClient
import com.sernic.sibinac.network.ApiException
import java.io.IOException
import kotlinx.coroutines.CoroutineScope
import kotlinx.coroutines.launch
import org.json.JSONObject

class LoginScreen(
    root: View,
    private val api: ApiClient,
    private val prefs: Prefs,
    private val scope: CoroutineScope,
    temBiometria: Boolean,
    private val onBiometria: () -> Unit,
    private val onLoginSucesso: (Usuario) -> Unit
) {
    private val appContext = root.context.applicationContext
    private val edtUsername = root.findViewById<EditText>(R.id.edtUsername)
    private val edtPassword = root.findViewById<EditText>(R.id.edtPassword)
    private val txtErro = root.findViewById<TextView>(R.id.txtLoginErro)
    private val btnLogin = root.findViewById<Button>(R.id.btnLogin)
    private val btnCancelar = root.findViewById<Button>(R.id.btnCancelar)
    private val btnEyePassword = root.findViewById<ImageButton>(R.id.btnEyePassword)
    private val btnBiometria = root.findViewById<Button>(R.id.btnBiometria)
    private var passwordVisivel = false

    init {
        edtUsername.setText(prefs.ultimoUsername)
        btnLogin.setOnClickListener { iniciarSessao() }
        btnCancelar.setOnClickListener { cancelar() }
        btnEyePassword.setOnClickListener { alternarVisibilidadePassword() }
        if (temBiometria) {
            btnBiometria.visibility = View.VISIBLE
            btnBiometria.setOnClickListener { onBiometria() }
        }
        esconderErro()
    }

    private fun alternarVisibilidadePassword() {
        passwordVisivel = !passwordVisivel
        edtPassword.inputType = if (passwordVisivel) {
            InputType.TYPE_CLASS_TEXT or InputType.TYPE_TEXT_VARIATION_VISIBLE_PASSWORD
        } else {
            InputType.TYPE_CLASS_TEXT or InputType.TYPE_TEXT_VARIATION_PASSWORD
        }
        edtPassword.setSelection(edtPassword.text?.length ?: 0)
        btnEyePassword.setImageResource(
            if (passwordVisivel) R.drawable.ic_eye_off else R.drawable.ic_eye
        )
    }

    private fun cancelar() {
        edtUsername.setText("")
        edtPassword.setText("")
        passwordVisivel = false
        edtPassword.inputType = InputType.TYPE_CLASS_TEXT or InputType.TYPE_TEXT_VARIATION_PASSWORD
        edtPassword.setSelection(0)
        btnEyePassword.setImageResource(R.drawable.ic_eye)
        esconderErro()
        edtUsername.requestFocus()
    }

    private fun iniciarSessao() {
        val username = edtUsername.text.toString().trim()
        val password = edtPassword.text.toString()

        if (username.isBlank() || password.isBlank()) {
            mostrarErro("Preencha o utilizador e a palavra-passe.")
            return
        }

        prefs.ultimoUsername = username
        btnLogin.isEnabled = false
        btnCancelar.isEnabled = false
        btnLogin.text = "A AUTENTICAR…"
        esconderErro()

        scope.launch {
            try {
                val (token, usuario) = api.login(username, password)
                prefs.token = token
                prefs.usuarioJson = JSONObject()
                    .put("id", usuario.id)
                    .put("username", usuario.username)
                    .put("nome", usuario.nome.orEmpty())
                    .put("nomeExibicao", usuario.nomeExibicao)
                    .put("perfil", usuario.perfil.orEmpty())
                    .put("email", usuario.email.orEmpty())
                    .put("nivel", usuario.nivel)
                    .put("nivelNome", usuario.nivelNome)
                    .toString()
                onLoginSucesso(usuario)
            } catch (e: ApiException) {
                mostrarErro(e.message ?: "Credenciais inválidas.")
            } catch (e: IOException) {
                mostrarErro("Não foi possível contactar o servidor SIBINAC.")
            } catch (e: Exception) {
                mostrarErro(e.message ?: "Falha ao autenticar.")
            } finally {
                btnLogin.isEnabled = true
                btnCancelar.isEnabled = true
                btnLogin.text = "ENTRAR"
            }
        }
    }

    private fun mostrarErro(mensagem: String) {
        txtErro.text = mensagem
        txtErro.visibility = View.VISIBLE
    }

    private fun esconderErro() {
        txtErro.visibility = View.GONE
    }

    fun mostrarToast(mensagem: String) {
        Toast.makeText(appContext, mensagem, Toast.LENGTH_LONG).show()
    }

    fun definirErro(mensagem: String) {
        mostrarErro(mensagem)
    }
}