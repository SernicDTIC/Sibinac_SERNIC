using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Services;

namespace SibinacDesktop.Forms.Main;

internal sealed class FormGestaoApi : Form
{
    private readonly ServidoresLocais _servidoresLocais;
    private readonly Label _lblEstado;
    private readonly Label _lblDetalhe;
    private readonly Button _btnIniciar;
    private readonly Button _btnAtualizar;
    private readonly Timer _timer;
    private bool _ocupado;
    private bool _apiAtiva;

    public FormGestaoApi(ServidoresLocais servidoresLocais)
    {
        _servidoresLocais = servidoresLocais ?? throw new ArgumentNullException(nameof(servidoresLocais));

        Text = "SIBINAC — Gestão da API";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(640, 380);
        MinimumSize = new Size(560, 340);
        BackColor = Paleta.FundoAvinado;
        Font = new Font("Segoe UI", 10f);

        var titulo = new Label
        {
            Text = "SERVIÇO DA API",
            Font = new Font("Segoe UI", 17f, FontStyle.Bold),
            ForeColor = Paleta.Texto,
            AutoSize = true,
            Location = new Point(32, 28)
        };
        var descricao = new Label
        {
            Text = "Inicie e acompanhe o serviço central do SIBINAC sem usar o terminal.",
            ForeColor = Paleta.TextoSuave,
            AutoSize = true,
            Location = new Point(34, 68)
        };
        var cartao = new Panel
        {
            BackColor = Paleta.Cartao,
            Location = new Point(32, 112),
            Size = new Size(560, 150),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        var lblEndereco = new Label
        {
            Text = "ENDEREÇO",
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = Paleta.TextoSuave,
            AutoSize = true,
            Location = new Point(20, 18)
        };
        var lblUrl = new Label
        {
            Text = "http://127.0.0.1:5080",
            Font = new Font("Segoe UI Semibold", 12f, FontStyle.Bold),
            ForeColor = Paleta.Texto,
            AutoSize = true,
            Location = new Point(20, 42)
        };
        _lblEstado = new Label
        {
            Text = "A verificar...",
            Font = new Font("Segoe UI Semibold", 11f, FontStyle.Bold),
            ForeColor = Paleta.Aviso,
            AutoSize = true,
            Location = new Point(20, 88)
        };
        _lblDetalhe = new Label
        {
            Text = "A consultar a disponibilidade da API.",
            ForeColor = Paleta.TextoSuave,
            AutoSize = true,
            Location = new Point(20, 116)
        };
        cartao.Controls.Add(lblEndereco);
        cartao.Controls.Add(lblUrl);
        cartao.Controls.Add(_lblEstado);
        cartao.Controls.Add(_lblDetalhe);

        _btnIniciar = new Button
        {
            Text = "Iniciar API",
            Location = new Point(32, 286),
            Size = new Size(150, 42),
            BackColor = Paleta.Vermelho,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left
        };
        _btnIniciar.FlatAppearance.BorderSize = 0;
        _btnIniciar.Click += IniciarApi_Click;

        _btnAtualizar = new Button
        {
            Text = "Atualizar estado",
            Location = new Point(194, 286),
            Size = new Size(150, 42),
            BackColor = Paleta.Cartao,
            ForeColor = Paleta.Texto,
            FlatStyle = FlatStyle.Flat,
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left
        };
        _btnAtualizar.FlatAppearance.BorderSize = 1;
        _btnAtualizar.FlatAppearance.BorderColor = Paleta.Borda;
        _btnAtualizar.Click += async (sender, args) => await AtualizarEstadoAsync();

        Controls.Add(titulo);
        Controls.Add(descricao);
        Controls.Add(cartao);
        Controls.Add(_btnIniciar);
        Controls.Add(_btnAtualizar);

        _timer = new Timer { Interval = 5000 };
        _timer.Tick += async (sender, args) => await AtualizarEstadoAsync();
        Shown += async (sender, args) =>
        {
            await AtualizarEstadoAsync();
            _timer.Start();
        };
        FormClosed += (sender, args) => _timer.Dispose();
    }

    private async void IniciarApi_Click(object sender, EventArgs e)
    {
        _ocupado = true;
        AtualizarBotoes(apiAtiva: false);
        _lblEstado.Text = "A iniciar...";
        _lblEstado.ForeColor = Paleta.Aviso;
        _lblDetalhe.Text = "Aguarde enquanto o serviço fica disponível.";

        try
        {
            await _servidoresLocais.IniciarApiCentralAsync();
            _lblDetalhe.Text = "O serviço está disponível para os clientes SIBINAC.";
        }
        catch (Exception ex)
        {
            _lblDetalhe.Text = "Não foi possível iniciar a API.";
            MessageBox.Show(this, ex.Message, "SIBINAC — Falha ao iniciar a API",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _ocupado = false;
            AtualizarBotoes(_apiAtiva);
            await AtualizarEstadoAsync();
        }
    }

    private async Task AtualizarEstadoAsync()
    {
        if (_ocupado || IsDisposed)
        {
            return;
        }

        _ocupado = true;
        try
        {
            bool apiAtiva = await _servidoresLocais.ApiCentralAtivaAsync();
            _apiAtiva = apiAtiva;
            _lblEstado.Text = apiAtiva ? "● API em execução" : "○ API parada";
            _lblEstado.ForeColor = apiAtiva ? Paleta.Sucesso : Paleta.Perigo;
            _lblDetalhe.Text = apiAtiva
                ? "O serviço está disponível para os clientes SIBINAC."
                : "Inicie a API para disponibilizar os serviços do sistema.";
            AtualizarBotoes(apiAtiva);
        }
        finally
        {
            _ocupado = false;
            AtualizarBotoes(_apiAtiva);
        }
    }

    private void AtualizarBotoes(bool apiAtiva)
    {
        _btnIniciar.Enabled = !_ocupado && !apiAtiva;
        _btnAtualizar.Enabled = !_ocupado;
    }
}
