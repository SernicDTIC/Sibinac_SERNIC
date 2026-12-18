using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace SibinacDesktop.Forms.AoVivo.AquisicaoAoVivo
{
    public partial class FormNovaAquisicao : Form
    {
        private readonly ConfiguracaoEstacao _config;
        private readonly string _agente;
        private readonly RegistoAquisicaoAoVivo _registo;
        private readonly Dictionary<string, TextBox> _camposDemograficos = new Dictionary<string, TextBox>();

        // Estado da câmara e métricas de posicionamento / meio corpo
        private Timer _timerCameraPreview;
        private bool _cameraAtiva = false;
        private object _videoCaptureDevice;
        private object _openCvCapture;
        private IntPtr _avicapHwnd = IntPtr.Zero;
        private int _indiceCameraSelecionada = 0;

        private int _qualidadeOpticaAtual = 0;
        private int _pontuacaoPosicaoAtual = 0;
        private bool _sujeitoBemPosicionado = false;
        private string _mensagemPosicionamento = "Ligue a câmara e posicione o sujeito em plano de meio corpo (cabeça até à cintura).";
        private RectangleF _caixaEnquadramentoNormalizada = new RectangleF(0.28f, 0.14f, 0.44f, 0.76f);

        private int _indiceAtual = 0;
        private bool _atualizandoLista = false;
        private Timer _timerAnimacaoEtapas;
        private float _anguloSpinnerEtapas = 0f;

        public bool DesejaNovaAquisicao { get; private set; }

        #region Win32 AVICap32 (sem dependências externas)
        private const int WM_USER = 0x0400;
        private const int WM_CAP_START = WM_USER;
        private const int WM_CAP_DRIVER_CONNECT = WM_CAP_START + 10;
        private const int WM_CAP_DRIVER_DISCONNECT = WM_CAP_START + 11;
        private const int WM_CAP_EDIT_COPY = WM_CAP_START + 30;
        private const int WM_CAP_SET_PREVIEW = WM_CAP_START + 50;
        private const int WM_CAP_SET_PREVIEWRATE = WM_CAP_START + 52;
        private const int WM_CAP_SET_SCALE = WM_CAP_START + 53;
        private const int WM_CAP_GRAB_FRAME = WM_CAP_START + 60;
        private const int WS_CHILD = 0x40000000;
        private const int WS_VISIBLE = 0x10000000;

        [DllImport("avicap32.dll", CharSet = CharSet.Ansi, EntryPoint = "capCreateCaptureWindowA")]
        private static extern IntPtr capCreateCaptureWindowA(
            string lpszWindowName,
            int dwStyle,
            int x,
            int y,
            int nWidth,
            int nHeight,
            IntPtr hWndParent,
            int nID);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyWindow(IntPtr hWnd);

        [DllImport("avicap32.dll", CharSet = CharSet.Ansi, EntryPoint = "capGetDriverDescriptionA")]
        private static extern bool capGetDriverDescriptionA(
            short wDriverIndex,
            StringBuilder lpszName,
            int cbName,
            StringBuilder lpszVer,
            int cbVer);
        #endregion

        public FormNovaAquisicao()
            : this(new ConfiguracaoEstacao(), "Agente SERNIC")
        {
        }

        public FormNovaAquisicao(ConfiguracaoEstacao config, string agente)
        {
            _config = config ?? new ConfiguracaoEstacao();
            _agente = string.IsNullOrWhiteSpace(agente) ? "Agente SERNIC" : agente;
            _registo = new RegistoAquisicaoAoVivo
            {
                NumeroRegisto = AquisicaoStorageService.GerarNumeroRegisto(_config),
                NumeroCadastro = "CAD-" + DateTime.Now.ToString("yyyyMMdd-HHmm"),
                Agente = _agente,
                NivelOrganico = _config.Nivel,
                NomeUnidade = _config.NomeUnidade,
                Provincia = _config.Provincia,
                Distrito = _config.Distrito,
                EntidadeIdentificadora = $"SERNIC — {_config.NomeUnidade}"
            };

            InitializeComponent();
            ConstruirBarraSelecaoDispositivos();
            ConstruirFormularioDemografico();
            CarregarDispositivosInstalados();
            AtualizarListaEtapas();
            MostrarEtapa(0);

            _timerAnimacaoEtapas = new Timer { Interval = 100 };
            _timerAnimacaoEtapas.Tick += (s, e) =>
            {
                _anguloSpinnerEtapas = (_anguloSpinnerEtapas + 28f) % 360f;
                if (lstEtapas != null && !lstEtapas.IsDisposed && lstEtapas.Visible && lstEtapas.Items.Count > 0)
                {
                    lstEtapas.Invalidate();
                }
            };
            _timerAnimacaoEtapas.Start();

            FormClosing += FormNovaAquisicao_FormClosing;
        }

        private void FormNovaAquisicao_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_timerAnimacaoEtapas != null)
            {
                _timerAnimacaoEtapas.Stop();
                _timerAnimacaoEtapas.Dispose();
                _timerAnimacaoEtapas = null;
            }
            PararCamera();
        }

        private void ConstruirBarraSelecaoDispositivos()
        {
            if (_pnlDispositivos == null) return;

            _cmbDispositivoBiometrico.SelectedIndexChanged += (s, e) => AtualizarEstadoDispositivos();
            _cmbCamera.SelectedIndexChanged += (s, e) =>
            {
                _indiceCameraSelecionada = Math.Max(0, _cmbCamera.SelectedIndex);
                if (_cameraAtiva)
                {
                    PararCamera();
                    IniciarCamera();
                }
                AtualizarEstadoDispositivos();
            };

            _btnAtualizarDispositivos.Click += (s, e) => CarregarDispositivosInstalados();
            _btnPreVisualizarCamera.Click += btnPreVisualizarCamera_Click;
            _btnCapturarCamera.Click += btnCapturarCamera_Click;

            _timerCameraPreview = new Timer { Interval = 110 };
            _timerCameraPreview.Tick += TimerCameraPreview_Tick;
        }

        private void CarregarDispositivosInstalados()
        {
            _cmbDispositivoBiometrico.Items.Clear();
            _cmbCamera.Items.Clear();

            var dispositivosBiometricos = ObterDispositivosBiometricosInstalados();
            foreach (var item in dispositivosBiometricos)
            {
                _cmbDispositivoBiometrico.Items.Add(item);
            }

            if (!string.IsNullOrWhiteSpace(_config?.ModeloScanner) &&
                !dispositivosBiometricos.Any(x => x.IndexOf(_config.ModeloScanner, StringComparison.OrdinalIgnoreCase) >= 0))
            {
                _cmbDispositivoBiometrico.Items.Insert(0, _config.ModeloScanner);
            }
            if (_cmbDispositivoBiometrico.Items.Count == 0)
            {
                _cmbDispositivoBiometrico.Items.Add("Nenhum leitor biométrico detetado (Selecionar ficheiro)");
            }
            _cmbDispositivoBiometrico.SelectedIndex = 0;

            var camerasInstaladas = ObterCamerasInstaladas();
            foreach (var cam in camerasInstaladas)
            {
                _cmbCamera.Items.Add(cam);
            }
            if (_cmbCamera.Items.Count == 0)
            {
                _cmbCamera.Items.Add("Nenhuma câmara instalada detetada");
            }
            _cmbCamera.SelectedIndex = 0;
            _indiceCameraSelecionada = 0;

            AtualizarEstadoDispositivos();
        }

        private List<string> ObterDispositivosBiometricosInstalados()
        {
            var lista = new List<string>();
            try
            {
                using (var enumKey = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Enum\USB"))
                {
                    if (enumKey != null)
                    {
                        foreach (var devId in enumKey.GetSubKeyNames())
                        {
                            using (var devKey = enumKey.OpenSubKey(devId))
                            {
                                if (devKey == null) continue;
                                foreach (var instId in devKey.GetSubKeyNames())
                                {
                                    using (var instKey = devKey.OpenSubKey(instId))
                                    {
                                        if (instKey == null) continue;
                                        string nome = (instKey.GetValue("FriendlyName") as string
                                                    ?? instKey.GetValue("DeviceDesc") as string
                                                    ?? "").Trim();

                                        if (nome.Contains(";"))
                                            nome = nome.Substring(nome.LastIndexOf(';') + 1).Trim();

                                        if (string.IsNullOrWhiteSpace(nome)) continue;

                                        string lower = nome.ToLowerInvariant();
                                        if (lower.Contains("fingerprint") ||
                                            lower.Contains("biometric") ||
                                            lower.Contains("idemia") ||
                                            lower.Contains("morpho") ||
                                            lower.Contains("suprema") ||
                                            lower.Contains("secugen") ||
                                            lower.Contains("futronic") ||
                                            lower.Contains("digitalpersona") ||
                                            lower.Contains("impres") ||
                                            lower.Contains("scanner"))
                                        {
                                            if (!lista.Contains(nome))
                                                lista.Add(nome);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
            }
            return lista;
        }

        private List<string> ObterCamerasInstaladas()
        {
            var lista = new List<string>();

            try
            {
                var filterInfoCollectionType = Type.GetType("AForge.Video.DirectShow.FilterInfoCollection, AForge.Video.DirectShow");
                var videoCategoryType = Type.GetType("AForge.Video.DirectShow.FilterCategory, AForge.Video.DirectShow");
                var guid = videoCategoryType?.GetField("VideoInputDevice")?.GetValue(null);
                if (filterInfoCollectionType != null && guid != null)
                {
                    var collection = Activator.CreateInstance(filterInfoCollectionType, guid);
                    if (collection is System.Collections.IEnumerable enumerable)
                    {
                        foreach (var info in enumerable)
                        {
                            string name = info?.GetType().GetProperty("Name")?.GetValue(info)?.ToString();
                            if (!string.IsNullOrWhiteSpace(name) && !lista.Contains(name))
                                lista.Add(name);
                        }
                    }
                }
            }
            catch
            {
            }

            try
            {
                using (var enumKey = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Enum\USB"))
                {
                    if (enumKey != null)
                    {
                        foreach (var devId in enumKey.GetSubKeyNames())
                        {
                            using (var devKey = enumKey.OpenSubKey(devId))
                            {
                                if (devKey == null) continue;
                                foreach (var instId in devKey.GetSubKeyNames())
                                {
                                    using (var instKey = devKey.OpenSubKey(instId))
                                    {
                                        if (instKey == null) continue;
                                        string pnpClass = (instKey.GetValue("Class") as string ?? "").Trim();
                                        string nome = (instKey.GetValue("FriendlyName") as string
                                                    ?? instKey.GetValue("DeviceDesc") as string
                                                    ?? "").Trim();

                                        if (nome.Contains(";"))
                                            nome = nome.Substring(nome.LastIndexOf(';') + 1).Trim();

                                        if (string.IsNullOrWhiteSpace(nome)) continue;

                                        string lower = nome.ToLowerInvariant();
                                        if (string.Equals(pnpClass, "Camera", StringComparison.OrdinalIgnoreCase) ||
                                            string.Equals(pnpClass, "Image", StringComparison.OrdinalIgnoreCase) ||
                                            lower.Contains("camera") ||
                                            lower.Contains("webcam") ||
                                            lower.Contains("câmara") ||
                                            lower.Contains("uvc") ||
                                            lower.Contains("integrated camera") ||
                                            lower.Contains("usb video"))
                                        {
                                            if (!lista.Contains(nome))
                                                lista.Add(nome);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
            }

            if (lista.Count == 0)
            {
                StringBuilder nameBuf = new StringBuilder(256);
                StringBuilder verBuf = new StringBuilder(256);
                for (short i = 0; i < 10; i++)
                {
                    nameBuf.Clear();
                    verBuf.Clear();
                    if (capGetDriverDescriptionA(i, nameBuf, 256, verBuf, 256))
                    {
                        string desc = nameBuf.ToString().Trim();
                        if (!string.IsNullOrWhiteSpace(desc) && !lista.Contains(desc))
                            lista.Add(desc);
                    }
                }
            }

            return lista;
        }

        private void AtualizarEstadoDispositivos()
        {
            if (_lblEstadoDispositivos == null) return;
            string bio = _cmbDispositivoBiometrico?.SelectedItem?.ToString() ?? "N/D";
            string cam = _cmbCamera?.SelectedItem?.ToString() ?? "N/D";
            bool temCamReal = !string.IsNullOrWhiteSpace(cam) && !cam.StartsWith("Nenhuma câmara", StringComparison.OrdinalIgnoreCase);

            _btnPreVisualizarCamera.Enabled = temCamReal;
            _btnCapturarCamera.Enabled = temCamReal;
            _btnPreVisualizarCamera.Text = _cameraAtiva ? "Desligar" : "Ligar Câmara";

            _lblEstadoDispositivos.Text = $"Biometria: {bio}  |  Câmara: {cam}  |  Estado Câmara: {(_cameraAtiva ? "Ativa" : "Parada")}";
        }

        private void btnPreVisualizarCamera_Click(object sender, EventArgs e)
        {
            if (_cameraAtiva)
            {
                PararCamera();
            }
            else
            {
                IniciarCamera();
            }
            AtualizarEstadoDispositivos();
        }

        private void IniciarCamera()
        {
            string camSelecionada = _cmbCamera?.SelectedItem?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(camSelecionada) || camSelecionada.StartsWith("Nenhuma câmara", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Nenhuma câmara instalada foi selecionada.", "SIBINAC — Câmara Indisponível",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var filterInfoCollectionType = Type.GetType("AForge.Video.DirectShow.FilterInfoCollection, AForge.Video.DirectShow");
                var videoCaptureDeviceType = Type.GetType("AForge.Video.DirectShow.VideoCaptureDevice, AForge.Video.DirectShow");
                var videoCategoryType = Type.GetType("AForge.Video.DirectShow.FilterCategory, AForge.Video.DirectShow");

                if (filterInfoCollectionType != null && videoCaptureDeviceType != null && videoCategoryType != null)
                {
                    var guid = videoCategoryType.GetField("VideoInputDevice")?.GetValue(null);
                    var collection = Activator.CreateInstance(filterInfoCollectionType, guid);
                    if (collection is System.Collections.IEnumerable enumerable)
                    {
                        foreach (var info in enumerable)
                        {
                            string name = info?.GetType().GetProperty("Name")?.GetValue(info)?.ToString();
                            string moniker = info?.GetType().GetProperty("MonikerString")?.GetValue(info)?.ToString();
                            if (string.Equals(name, camSelecionada, StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(moniker))
                            {
                                var device = Activator.CreateInstance(videoCaptureDeviceType, moniker);
                                var newFrameEvent = videoCaptureDeviceType.GetEvent("NewFrame");
                                if (device != null && newFrameEvent != null)
                                {
                                    var handlerType = newFrameEvent.EventHandlerType;
                                    var method = GetType().GetMethod(nameof(OnDirectShowNewFrame), BindingFlags.Instance | BindingFlags.NonPublic);
                                    if (method != null)
                                    {
                                        var del = Delegate.CreateDelegate(handlerType, this, method);
                                        newFrameEvent.AddEventHandler(device, del);
                                    }
                                    device.GetType().GetMethod("Start")?.Invoke(device, null);
                                    _videoCaptureDevice = device;
                                    _cameraAtiva = true;
                                    AtualizarMedidoresPosicao("Câmara ligada. Posicione o sujeito em meio corpo dentro da moldura.", 15, 10, false);
                                    AtualizarEstadoDispositivos();
                                    return;
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
            }

            try
            {
                var vcType = Type.GetType("OpenCvSharp.VideoCapture, OpenCvSharp");
                var matType = Type.GetType("OpenCvSharp.Mat, OpenCvSharp");
                var extType = Type.GetType("OpenCvSharp.Extensions.BitmapConverter, OpenCvSharp.Extensions");
                if (vcType != null && matType != null && extType != null)
                {
                    var cap = Activator.CreateInstance(vcType, _indiceCameraSelecionada);
                    bool isOpened = (bool)(vcType.GetProperty("IsOpened")?.GetValue(cap) ?? false);
                    if (isOpened)
                    {
                        _openCvCapture = cap;
                        _cameraAtiva = true;
                        _timerCameraPreview?.Start();
                        AtualizarMedidoresPosicao("Câmara ligada via OpenCV. Ajuste o plano de meio corpo.", 15, 10, false);
                        AtualizarEstadoDispositivos();
                        return;
                    }
                    (cap as IDisposable)?.Dispose();
                }
            }
            catch
            {
            }

            try
            {
                if (_avicapHwnd == IntPtr.Zero && picPreview != null && picPreview.IsHandleCreated)
                {
                    _avicapHwnd = capCreateCaptureWindowA(
                        "SIBINAC_CAM",
                        WS_CHILD | WS_VISIBLE,
                        0,
                        0,
                        Math.Max(1, picPreview.Width),
                        Math.Max(1, picPreview.Height),
                        picPreview.Handle,
                        1999);

                    if (_avicapHwnd != IntPtr.Zero)
                    {
                        IntPtr connected = SendMessage(_avicapHwnd, WM_CAP_DRIVER_CONNECT, (IntPtr)_indiceCameraSelecionada, IntPtr.Zero);
                        if (connected != IntPtr.Zero)
                        {
                            SendMessage(_avicapHwnd, WM_CAP_SET_SCALE, (IntPtr)1, IntPtr.Zero);
                            SendMessage(_avicapHwnd, WM_CAP_SET_PREVIEWRATE, (IntPtr)66, IntPtr.Zero);
                            SendMessage(_avicapHwnd, WM_CAP_SET_PREVIEW, (IntPtr)1, IntPtr.Zero);
                            _cameraAtiva = true;
                            _timerCameraPreview?.Start();
                            AtualizarMedidoresPosicao("Câmara ligada. Posicione o sujeito de meio corpo no centro.", 15, 10, false);
                            AtualizarEstadoDispositivos();
                            return;
                        }
                        DestroyWindow(_avicapHwnd);
                        _avicapHwnd = IntPtr.Zero;
                    }
                }
            }
            catch
            {
            }

            _cameraAtiva = false;
            AtualizarMedidoresPosicao($"Fluxo direto indisponível para '{camSelecionada}'. Carregue fotografia real de meio corpo.", 0, 0, false);
            AtualizarEstadoDispositivos();
            MessageBox.Show(
                $"Não foi possível abrir o fluxo de vídeo direto para '{camSelecionada}'.\n" +
                "Verifique se a câmara está em uso por outra aplicação ou utilize 'Foto Meio Corpo' / 'Carregar Ficheiro'.",
                "SIBINAC — Fluxo de Câmara",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void OnDirectShowNewFrame(object sender, object eventArgs)
        {
            try
            {
                var frameProp = eventArgs?.GetType().GetProperty("Frame");
                var frame = frameProp?.GetValue(eventArgs) as Bitmap;
                if (frame == null) return;

                var clone = (Bitmap)frame.Clone();
                if (IsDisposed || Disposing)
                {
                    clone.Dispose();
                    return;
                }

                if (picPreview.InvokeRequired)
                {
                    picPreview.BeginInvoke(new Action(() => ExibirFrameCamera(clone)));
                }
                else
                {
                    ExibirFrameCamera(clone);
                }
            }
            catch
            {
            }
        }

        private void ExibirFrameCamera(Bitmap frame)
        {
            if (picPreview == null || picPreview.IsDisposed)
            {
                frame?.Dispose();
                return;
            }

            AvaliarEnquadramentoMeioCorpoEQualidade(frame);

            var anterior = picPreview.Image;
            picPreview.Image = frame;
            anterior?.Dispose();
            picPreview.Invalidate();
        }

        private void AvaliarEnquadramentoMeioCorpoEQualidade(Bitmap frame)
        {
            if (frame == null || frame.Width < 32 || frame.Height < 32)
            {
                AtualizarMedidoresPosicao("Sem sinal de imagem válido na câmara.", 0, 0, false);
                return;
            }

            int stepX = Math.Max(1, frame.Width / 80);
            int stepY = Math.Max(1, frame.Height / 60);

            long somaLuminancia = 0;
            long somaLuminanciaQuad = 0;
            int totalAmostras = 0;

            int minX = frame.Width;
            int maxX = 0;
            int minY = frame.Height;
            int maxY = 0;
            int amostrasAtivas = 0;

            int bgLum = ObterLuminanciaPixel(frame, Math.Min(frame.Width - 1, 8), Math.Min(frame.Height - 1, 8));

            for (int y = 0; y < frame.Height; y += stepY)
            {
                for (int x = 0; x < frame.Width; x += stepX)
                {
                    Color c = frame.GetPixel(x, y);
                    int lum = (int)(0.299 * c.R + 0.587 * c.G + 0.114 * c.B);
                    somaLuminancia += lum;
                    somaLuminanciaQuad += (long)lum * lum;
                    totalAmostras++;

                    bool peleOuSujeito = (c.R > 80 && c.G > 40 && c.B > 20 && c.R > c.B && Math.Abs(c.R - c.G) > 10)
                                      || (Math.Abs(lum - bgLum) > 26);

                    if (peleOuSujeito)
                    {
                        amostrasAtivas++;
                        if (x < minX) minX = x;
                        if (x > maxX) maxX = x;
                        if (y < minY) minY = y;
                        if (y > maxY) maxY = y;
                    }
                }
            }

            if (totalAmostras == 0) return;

            double mediaLum = (double)somaLuminancia / totalAmostras;
            double variancia = Math.Max(0, (double)somaLuminanciaQuad / totalAmostras - mediaLum * mediaLum);
            double desvio = Math.Sqrt(variancia);

            int qualidadeOptica = (int)Math.Max(0, Math.Min(100, (desvio / 52.0) * 75.0 + (mediaLum >= 45 && mediaLum <= 225 ? 25.0 : 5.0)));

            if (amostrasAtivas < totalAmostras * 0.03 || maxX <= minX || maxY <= minY)
            {
                AtualizarMedidoresPosicao(
                    "SUJEITO FORA DO PLANO: Aproxime-se e enquadre da cabeça até à cintura (meio corpo).",
                    qualidadeOptica,
                    18,
                    false);
                return;
            }

            float nxMin = (float)minX / frame.Width;
            float nxMax = (float)maxX / frame.Width;
            float nyMin = (float)minY / frame.Height;
            float nyMax = (float)maxY / frame.Height;

            float centroX = (nxMin + nxMax) * 0.5f;
            float alturaRelativa = nyMax - nyMin;
            float larguraRelativa = nxMax - nxMin;

            int pontosPosicao = 100;
            List<string> ajustes = new List<string>();

            if (Math.Abs(centroX - 0.5f) > 0.14f)
            {
                pontosPosicao -= 28;
                ajustes.Add(centroX < 0.5f ? "mova-se para a DIREITA" : "mova-se para a ESQUERDA");
            }

            if (nyMin > 0.24f)
            {
                pontosPosicao -= 22;
                ajustes.Add("baixe um pouco a câmara ou suba o tronco (cabeça baixa)");
            }
            else if (nyMin < 0.03f)
            {
                pontosPosicao -= 22;
                ajustes.Add("afaste-se ligeiramente (topo da cabeça muito perto da borda)");
            }

            if (alturaRelativa < 0.38f)
            {
                pontosPosicao -= 25;
                ajustes.Add("aproxime-se para plano de meio corpo");
            }
            else if (alturaRelativa > 0.94f && nyMax > 0.96f)
            {
                pontosPosicao -= 20;
                ajustes.Add("recue ligeiramente para incluir cintura/ombros");
            }

            if (larguraRelativa < 0.16f)
            {
                pontosPosicao -= 15;
                ajustes.Add("centralize os ombros");
            }

            if (mediaLum < 45)
            {
                pontosPosicao -= 15;
                ajustes.Add("melhore a iluminação frontal");
            }

            pontosPosicao = Math.Max(0, Math.Min(100, pontosPosicao));
            bool bemPosicionado = pontosPosicao >= 72 && qualidadeOptica >= 45 && ajustes.Count == 0;

            string msg = bemPosicionado
                ? "POSIÇÃO CORRETA (MEIO CORPO): Sujeito bem enquadrado e estável. Pronto para capturar."
                : "AJUSTAR POSIÇÃO: " + string.Join("; ", ajustes.Take(2)) + ".";

            AtualizarMedidoresPosicao(msg, qualidadeOptica, pontosPosicao, bemPosicionado);
        }

        private static int ObterLuminanciaPixel(Bitmap bmp, int x, int y)
        {
            Color c = bmp.GetPixel(x, y);
            return (int)(0.299 * c.R + 0.587 * c.G + 0.114 * c.B);
        }

        private void AtualizarMedidoresPosicao(string mensagem, int qualidadeOptica, int pontuacaoPosicao, bool bemPosicionado)
        {
            _qualidadeOpticaAtual = Math.Max(0, Math.Min(100, qualidadeOptica));
            _pontuacaoPosicaoAtual = Math.Max(0, Math.Min(100, pontuacaoPosicao));
            _sujeitoBemPosicionado = bemPosicionado;
            _mensagemPosicionamento = mensagem;

            if (lblStatusPosicao != null)
            {
                lblStatusPosicao.Text = mensagem;
                lblStatusPosicao.ForeColor = bemPosicionado
                    ? Color.FromArgb(74, 222, 128)
                    : Color.FromArgb(251, 191, 36);
            }

            if (lblMetricaQualidadeCam != null)
                lblMetricaQualidadeCam.Text = $"Qualidade Ótica: {_qualidadeOpticaAtual}%";

            if (pbQualidadeCam != null)
                pbQualidadeCam.Value = _qualidadeOpticaAtual;

            if (lblMetricaPosicao != null)
                lblMetricaPosicao.Text = $"Posição / Meio Corpo: {_pontuacaoPosicaoAtual}% ({(bemPosicionado ? "Apto" : "Ajustar")})";

            if (pbPosicao != null)
                pbPosicao.Value = _pontuacaoPosicaoAtual;
        }

        private void TimerCameraPreview_Tick(object sender, EventArgs e)
        {
            if (!_cameraAtiva) return;

            if (_openCvCapture != null)
            {
                try
                {
                    var matType = Type.GetType("OpenCvSharp.Mat, OpenCvSharp");
                    var extType = Type.GetType("OpenCvSharp.Extensions.BitmapConverter, OpenCvSharp.Extensions");
                    var readMethod = _openCvCapture.GetType().GetMethod("Read", new[] { matType });
                    var toBitmapMethod = extType?.GetMethod("ToBitmap", new[] { matType });

                    if (matType != null && readMethod != null && toBitmapMethod != null)
                    {
                        using (var mat = Activator.CreateInstance(matType) as IDisposable)
                        {
                            bool ok = (bool)(readMethod.Invoke(_openCvCapture, new object[] { mat }) ?? false);
                            if (ok && mat != null)
                            {
                                var bmp = toBitmapMethod.Invoke(null, new object[] { mat }) as Bitmap;
                                if (bmp != null)
                                {
                                    ExibirFrameCamera(bmp);
                                    return;
                                }
                            }
                        }
                    }
                }
                catch
                {
                }
            }

            if (_avicapHwnd != IntPtr.Zero)
            {
                try
                {
                    SendMessage(_avicapHwnd, WM_CAP_GRAB_FRAME, IntPtr.Zero, IntPtr.Zero);
                    SendMessage(_avicapHwnd, WM_CAP_EDIT_COPY, IntPtr.Zero, IntPtr.Zero);
                    if (Clipboard.ContainsImage())
                    {
                        using (var img = Clipboard.GetImage())
                        {
                            if (img != null)
                            {
                                ExibirFrameCamera(new Bitmap(img));
                            }
                        }
                    }
                }
                catch
                {
                }
            }
        }

        private void PararCamera()
        {
            _cameraAtiva = false;
            _timerCameraPreview?.Stop();

            try
            {
                if (_videoCaptureDevice != null)
                {
                    var stopMethod = _videoCaptureDevice.GetType().GetMethod("SignalToStop") ?? _videoCaptureDevice.GetType().GetMethod("Stop");
                    stopMethod?.Invoke(_videoCaptureDevice, null);
                    if (_videoCaptureDevice is IDisposable disp)
                        disp.Dispose();
                    _videoCaptureDevice = null;
                }
            }
            catch
            {
            }

            try
            {
                if (_openCvCapture != null)
                {
                    _openCvCapture.GetType().GetMethod("Release")?.Invoke(_openCvCapture, null);
                    if (_openCvCapture is IDisposable cvDisp)
                        cvDisp.Dispose();
                    _openCvCapture = null;
                }
            }
            catch
            {
            }

            try
            {
                if (_avicapHwnd != IntPtr.Zero)
                {
                    SendMessage(_avicapHwnd, WM_CAP_DRIVER_DISCONNECT, IntPtr.Zero, IntPtr.Zero);
                    DestroyWindow(_avicapHwnd);
                    _avicapHwnd = IntPtr.Zero;
                }
            }
            catch
            {
            }

            AtualizarEstadoDispositivos();
        }

        private Bitmap RecortarPlanoMeioCorpo(Bitmap origem)
        {
            if (origem == null || origem.Width < 10 || origem.Height < 10)
                return origem != null ? new Bitmap(origem) : null;

            int targetW = (int)(origem.Width * 0.62f);
            int targetH = (int)(origem.Height * 0.86f);
            targetW = Math.Max(120, Math.Min(origem.Width, targetW));
            targetH = Math.Max(160, Math.Min(origem.Height, targetH));

            int x = Math.Max(0, (origem.Width - targetW) / 2);
            int y = Math.Max(0, (int)(origem.Height * 0.04f));
            if (y + targetH > origem.Height)
                y = Math.Max(0, origem.Height - targetH);

            var rect = new Rectangle(x, y, targetW, targetH);
            var recortado = new Bitmap(rect.Width, rect.Height, PixelFormat.Format24bppRgb);
            using (var g = Graphics.FromImage(recortado))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(origem, new Rectangle(0, 0, rect.Width, rect.Height), rect, GraphicsUnit.Pixel);
            }
            return recortado;
        }

        private void btnCapturarCamera_Click(object sender, EventArgs e)
        {
            string camSelecionada = _cmbCamera?.SelectedItem?.ToString() ?? "Câmara";

            if (_cameraAtiva && !_sujeitoBemPosicionado)
            {
                var resp = MessageBox.Show(
                    $"O enquadramento atual ainda não está ideal para meio corpo:\n\n{_mensagemPosicionamento}\n\nDeseja capturar mesmo assim?",
                    "SIBINAC — Verificação de Posicionamento",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (resp != DialogResult.Yes)
                    return;
            }

            Bitmap frameBruto = null;

            if (_cameraAtiva && _avicapHwnd != IntPtr.Zero)
            {
                try
                {
                    SendMessage(_avicapHwnd, WM_CAP_GRAB_FRAME, IntPtr.Zero, IntPtr.Zero);
                    SendMessage(_avicapHwnd, WM_CAP_EDIT_COPY, IntPtr.Zero, IntPtr.Zero);
                    if (Clipboard.ContainsImage())
                    {
                        using (var img = Clipboard.GetImage())
                        {
                            if (img != null)
                                frameBruto = new Bitmap(img);
                        }
                    }
                }
                catch
                {
                }
            }

            if (frameBruto == null && picPreview?.Image != null)
            {
                frameBruto = new Bitmap(picPreview.Image);
            }

            if (frameBruto != null)
            {
                using (frameBruto)
                using (var meioCorpo = RecortarPlanoMeioCorpo(frameBruto))
                {
                    PararCamera();
                    var bytes = ImagemProcessamentoService.ParaPngBytes(meioCorpo);
                    GuardarFicheiroCapturaReal(EtapasCatalogo.Todas[_indiceAtual], bytes, "camera");
                    RegistarImagemEtapa(EtapasCatalogo.Todas[_indiceAtual], bytes, $"Câmara Meio Corpo: {camSelecionada}");
                    return;
                }
            }

            using (var ofd = new System.Windows.Forms.OpenFileDialog
            {
                Title = "Selecionar fotografia de meio corpo",
                Filter = "Imagens de Câmara|*.jpg;*.jpeg;*.png;*.bmp;*.tif;*.webp|Todos os ficheiros|*.*"
            })
            {
                if (ofd.ShowDialog(this) != DialogResult.OK) return;
                using (var imgOriginal = Image.FromFile(ofd.FileName))
                using (var bmpOrig = new Bitmap(imgOriginal))
                using (var meioCorpo = RecortarPlanoMeioCorpo(bmpOrig))
                {
                    byte[] bytes = ImagemProcessamentoService.ParaPngBytes(meioCorpo);
                    GuardarFicheiroCapturaReal(EtapasCatalogo.Todas[_indiceAtual], bytes, "camera");
                    RegistarImagemEtapa(EtapasCatalogo.Todas[_indiceAtual], bytes, $"Câmara Meio Corpo ({camSelecionada}): {Path.GetFileName(ofd.FileName)}");
                }
            }
        }

        private void ConstruirFormularioDemografico()
        {
            _camposDemograficos.Clear();
            _camposDemograficos["cadastro"] = txtCadastro;
            _camposDemograficos["registo"] = txtRegisto;
            _camposDemograficos["nome"] = txtNome;
            _camposDemograficos["bi"] = txtBI;
            _camposDemograficos["pai"] = txtPai;
            _camposDemograficos["mae"] = txtMae;
            _camposDemograficos["nasc"] = txtNasc;
            _camposDemograficos["nac"] = txtNac;
            _camposDemograficos["nat"] = txtNat;
            _camposDemograficos["prov"] = txtProv;
            _camposDemograficos["dist"] = txtDist;
            _camposDemograficos["pa"] = txtPA;
            _camposDemograficos["loc"] = txtLoc;
            _camposDemograficos["res"] = txtRes;
            _camposDemograficos["lt"] = txtLocalTrabalho;
            _camposDemograficos["di"] = txtDataIdent;
            _camposDemograficos["ei"] = txtEntidadeIdent;
            _camposDemograficos["et"] = txtEndTrabalho;
            _camposDemograficos["mot"] = txtMotivo;

            txtCadastro.Text = _registo.NumeroCadastro ?? "";
            txtRegisto.Text = _registo.NumeroRegisto ?? "";
            txtNac.Text = "MOÇAMBICANA";
            txtProv.Text = _registo.Provincia ?? "";
            txtDist.Text = _registo.Distrito ?? "";
            txtDataIdent.Text = DateTime.Now.ToString("dd/MM/yyyy");
            txtEntidadeIdent.Text = _registo.EntidadeIdentificadora ?? "";
            txtMotivo.Text = "Identificação Pessoal";

            if (_cmbSexo.Items.Count > 0) _cmbSexo.SelectedIndex = 0;
            if (_cmbEstadoCivil.Items.Count > 0) _cmbEstadoCivil.SelectedIndex = 0;
        }

        private void AtualizarListaEtapas()
        {
            _atualizandoLista = true;
            lstEtapas.Items.Clear();
            foreach (var e in EtapasCatalogo.Todas)
            {
                lstEtapas.Items.Add(EtapasCatalogo.ObterTitulo(e));
            }
            if (_indiceAtual >= 0 && _indiceAtual < lstEtapas.Items.Count)
                lstEtapas.SelectedIndex = _indiceAtual;
            _atualizandoLista = false;
            lstEtapas.Invalidate();
        }

        private void lstEtapas_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= EtapasCatalogo.Todas.Length) return;
            if (e.Bounds.Width <= 0 || e.Bounds.Height <= 0) return;

            using (var buffer = new Bitmap(e.Bounds.Width, e.Bounds.Height))
            using (var g = Graphics.FromImage(buffer))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                var localBounds = new Rectangle(0, 0, e.Bounds.Width, e.Bounds.Height);
                using (var fundoLista = new SolidBrush(Color.FromArgb(247, 239, 224)))
                    g.FillRectangle(fundoLista, localBounds);

                var etapa = EtapasCatalogo.Todas[e.Index];
                bool ehDemo = etapa == EtapaAquisicao.DadosDemograficos;
                bool concluida = !ehDemo && _registo.TemCapturaValida(etapa);
                bool ativa = e.Index == _indiceAtual;

                int qualidade = 0;
                if (concluida && _registo.Capturas.TryGetValue(etapa, out var cap) && cap != null)
                    qualidade = cap.Qualidade;

                var cardRect = new Rectangle(4, 3, e.Bounds.Width - 8, e.Bounds.Height - 6);

                Color corFundoCard;
                Color corBordaCard;
                Color corBarraEsq;
                Color corTitulo;
                Color corSub;
                string subtitulo;

                if (concluida)
                {
                    corFundoCard = ativa ? Color.FromArgb(236, 253, 245) : Color.White;
                    corBordaCard = ativa ? Color.FromArgb(233, 172, 0) : Color.FromArgb(167, 243, 208);
                    corBarraEsq = Color.FromArgb(5, 150, 105);
                    corTitulo = Color.FromArgb(40, 25, 18);
                    corSub = Color.FromArgb(5, 120, 85);
                    subtitulo = qualidade > 0 ? $"Concluída • {qualidade}%" : "Concluída";
                }
                else if (ativa)
                {
                    corFundoCard = Color.FromArgb(255, 243, 220);
                    corBordaCard = Color.FromArgb(233, 172, 0);
                    corBarraEsq = Color.FromArgb(236, 61, 13);
                    corTitulo = Color.FromArgb(40, 25, 18);
                    corSub = Color.FromArgb(180, 56, 12);
                    subtitulo = ehDemo ? "A preencher dados..." : "Em curso • A aguardar captura";
                }
                else
                {
                    corFundoCard = Color.FromArgb(252, 249, 243);
                    corBordaCard = Color.FromArgb(226, 214, 196);
                    corBarraEsq = Color.FromArgb(217, 170, 90);
                    corTitulo = Color.FromArgb(95, 75, 60);
                    corSub = Color.FromArgb(152, 118, 72);
                    subtitulo = ehDemo ? "A aguardar etapas anteriores" : "A processar • Aguarda";
                }

                using (var pathCard = CriarRetanguloArredondado(cardRect, 6))
                using (var brushCard = new SolidBrush(corFundoCard))
                using (var penBorda = new Pen(corBordaCard, ativa ? 1.5f : 1f))
                {
                    g.FillPath(brushCard, pathCard);

                    var oldClip = g.Clip;
                    g.SetClip(pathCard);
                    using (var brushBarra = new SolidBrush(corBarraEsq))
                        g.FillRectangle(brushBarra, cardRect.X, cardRect.Y, 4, cardRect.Height);
                    g.Clip = oldClip;

                    g.DrawPath(penBorda, pathCard);
                }

                int iconSize = 20;
                var iconRect = new Rectangle(cardRect.X + 12, cardRect.Y + (cardRect.Height - iconSize) / 2, iconSize, iconSize);

                if (concluida)
                {
                    using (var brushCheck = new SolidBrush(Color.FromArgb(5, 150, 105)))
                        g.FillEllipse(brushCheck, iconRect);
                    using (var penCheck = new Pen(Color.White, 2.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                    {
                        g.DrawLines(penCheck, new[]
                        {
                            new PointF(iconRect.X + 5f, iconRect.Y + 10.5f),
                            new PointF(iconRect.X + 8.8f, iconRect.Y + 14.2f),
                            new PointF(iconRect.X + 15.2f, iconRect.Y + 6.2f)
                        });
                    }
                }
                else
                {
                    Color corTrilha = ativa ? Color.FromArgb(245, 212, 165) : Color.FromArgb(232, 222, 206);
                    Color corArco = ativa ? Color.FromArgb(236, 61, 13) : Color.FromArgb(217, 150, 20);
                    var spinRect = new Rectangle(iconRect.X + 1, iconRect.Y + 1, iconRect.Width - 2, iconRect.Height - 2);
                    using (var penTrilha = new Pen(corTrilha, 2.4f))
                        g.DrawEllipse(penTrilha, spinRect);
                    float startAngle = (_anguloSpinnerEtapas + e.Index * 35f) % 360f;
                    using (var penArco = new Pen(corArco, 2.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                        g.DrawArc(penArco, spinRect, startAngle, 105f);
                }

                int textX = iconRect.Right + 10;
                int textW = Math.Max(40, cardRect.Right - textX - 8);
                var sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };

                using (var fonteTitulo = new Font("Segoe UI", 8.6F, ativa ? FontStyle.Bold : FontStyle.Regular))
                using (var brushTitulo = new SolidBrush(corTitulo))
                {
                    g.DrawString(EtapasCatalogo.ObterTitulo(etapa), fonteTitulo, brushTitulo,
                        new RectangleF(textX, cardRect.Y + 5, textW, 18), sf);
                }

                using (var fonteSub = new Font("Segoe UI", 7.4F, FontStyle.Bold))
                using (var brushSub = new SolidBrush(corSub))
                {
                    g.DrawString(subtitulo, fonteSub, brushSub,
                        new RectangleF(textX, cardRect.Y + 22, textW, 15), sf);
                }

                e.Graphics.DrawImageUnscaled(buffer, e.Bounds.Location);
            }
        }

        private static GraphicsPath CriarRetanguloArredondado(Rectangle rect, int raio)
        {
            var path = new GraphicsPath();
            int d = raio * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void lstEtapas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_atualizandoLista || lstEtapas.SelectedIndex < 0) return;
            int maxPermitido = ObterIndiceMaxPermitido();
            if (lstEtapas.SelectedIndex > maxPermitido)
            {
                _atualizandoLista = true;
                lstEtapas.SelectedIndex = _indiceAtual;
                _atualizandoLista = false;
                return;
            }
            MostrarEtapa(lstEtapas.SelectedIndex);
        }

        private int ObterIndiceMaxPermitido()
        {
            for (int i = 0; i < EtapasCatalogo.Todas.Length - 1; i++)
            {
                if (!_registo.TemCapturaValida(EtapasCatalogo.Todas[i]))
                    return i;
            }
            return EtapasCatalogo.Todas.Length - 1;
        }

        private void MostrarEtapa(int indice)
        {
            _indiceAtual = indice;
            var etapa = EtapasCatalogo.Todas[indice];
            lblEtapaBadge.Text = $"Etapa {indice + 1} / {EtapasCatalogo.Todas.Length}";
            bool ehDemo = etapa == EtapaAquisicao.DadosDemograficos;

            pnlCaptura.Visible = !ehDemo;
            pnlDemograficos.Visible = ehDemo;
            btnAnterior.Enabled = indice > 0;
            btnProximo.Visible = !ehDemo;
            btnSubmeter.Visible = ehDemo;

            if (!ehDemo)
            {
                bool ehFacial = EtapasCatalogo.EhFacial(etapa);
                pnlMedidoresPosicao.Visible = ehFacial;

                string scannerSelecionado = _cmbDispositivoBiometrico?.SelectedItem?.ToString() ?? _config.ModeloScanner;
                string cameraSelecionada = _cmbCamera?.SelectedItem?.ToString() ?? "Câmara";

                lblInstrucao.Text = ehFacial
                    ? $"{EtapasCatalogo.ObterTitulo(etapa)} — Enquadramento de meio corpo ({cameraSelecionada}) ou carregue fotografia real (mínimo 55%)."
                    : $"{EtapasCatalogo.ObterTitulo(etapa)} — Capture do leitor biométrico ({scannerSelecionado}) ou carregue imagem real.";

                if (_registo.Capturas.TryGetValue(etapa, out var cap) && cap?.PngBytes != null)
                {
                    if (!_cameraAtiva)
                    {
                        picPreview.Image?.Dispose();
                        picPreview.Image = ImagemProcessamentoService.DeBytes(cap.PngBytes);
                    }
                    pbQualidade.Value = Math.Max(0, Math.Min(100, cap.Qualidade));
                    lblQualidade.Text = $"Qualidade: {cap.Qualidade}% {(cap.Concluida ? "— Aprovada" : "— Insuficiente")}";
                    btnProximo.Enabled = cap.Concluida;
                    btnEditarImagem.Enabled = true;
                    lblAvisoBloqueio.Text = cap.Concluida
                        ? "Etapa concluída com dados reais. Pode avançar."
                        : "Qualidade insuficiente. Recapture ou ajuste a imagem.";
                    lblAvisoBloqueio.ForeColor = cap.Concluida ? Color.FromArgb(5, 150, 105) : Color.FromArgb(196, 52, 14);
                }
                else
                {
                    if (!_cameraAtiva)
                    {
                        picPreview.Image?.Dispose();
                        picPreview.Image = null;
                    }
                    pbQualidade.Value = 0;
                    lblQualidade.Text = "Qualidade: Aguardando captura real";
                    btnProximo.Enabled = false;
                    btnEditarImagem.Enabled = false;
                    lblAvisoBloqueio.Text = "Realize a captura do dispositivo ou carregue o ficheiro real para avançar.";
                    lblAvisoBloqueio.ForeColor = Color.FromArgb(196, 52, 14);
                }
                picPreview.Invalidate();
            }
            else
            {
                PararCamera();
                lblAvisoBloqueio.Text = "Preencha os dados pessoais obrigatórios (*) e clique em Submeter.";
                lblAvisoBloqueio.ForeColor = Color.FromArgb(40, 25, 18);
            }

            AtualizarListaEtapas();
        }

        private void btnCapturarScanner_Click(object sender, EventArgs e)
        {
            var etapa = EtapasCatalogo.Todas[_indiceAtual];
            if (EtapasCatalogo.EhFacial(etapa))
            {
                btnCapturarCamera_Click(sender, e);
                return;
            }

            string leitorSelecionado = _cmbDispositivoBiometrico?.SelectedItem?.ToString() ?? _config.ModeloScanner;

            string capturaReal = ProcurarCapturaRecente();
            if (!string.IsNullOrWhiteSpace(capturaReal))
            {
                try
                {
                    byte[] bytes = File.ReadAllBytes(capturaReal);
                    GuardarFicheiroCapturaReal(etapa, bytes, "biometria");
                    RegistarImagemEtapa(etapa, bytes, $"Scanner: {leitorSelecionado} ({Path.GetFileName(capturaReal)})");
                    return;
                }
                catch
                {
                }
            }

            using (var ofd = new System.Windows.Forms.OpenFileDialog
            {
                Title = $"Selecionar captura biométrica ({leitorSelecionado})",
                Filter = "Imagens Biométricas|*.png;*.bmp;*.tif;*.tiff;*.jpg;*.jpeg;*.wsq|Todos os ficheiros|*.*"
            })
            {
                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    using (var img = Image.FromFile(ofd.FileName))
                    {
                        byte[] pngBytes = ImagemProcessamentoService.ParaPngBytes(img);
                        GuardarFicheiroCapturaReal(etapa, pngBytes, "biometria");
                        RegistarImagemEtapa(etapa, pngBytes, $"Scanner ({leitorSelecionado}): {Path.GetFileName(ofd.FileName)}");
                    }
                }
            }
        }

        private void btnCarregarImagem_Click(object sender, EventArgs e)
        {
            var etapa = EtapasCatalogo.Todas[_indiceAtual];
            using (var ofd = new System.Windows.Forms.OpenFileDialog
            {
                Title = $"Carregar imagem para {EtapasCatalogo.ObterTitulo(etapa)}",
                Filter = "Imagens|*.png;*.jpg;*.jpeg;*.bmp;*.tif;*.tiff;*.webp|Todos os ficheiros|*.*"
            })
            {
                if (ofd.ShowDialog(this) != DialogResult.OK) return;
                using (var img = Image.FromFile(ofd.FileName))
                {
                    byte[] pngBytes = ImagemProcessamentoService.ParaPngBytes(img);
                    string categoria = EtapasCatalogo.EhFacial(etapa) ? "camera" : "biometria";
                    GuardarFicheiroCapturaReal(etapa, pngBytes, categoria);
                    RegistarImagemEtapa(etapa, pngBytes, "Ficheiro: " + Path.GetFileName(ofd.FileName));
                }
            }
        }

        private void btnEditarImagem_Click(object sender, EventArgs e)
        {
            var etapa = EtapasCatalogo.Todas[_indiceAtual];
            if (!_registo.Capturas.TryGetValue(etapa, out var cap) || cap?.PngBytes == null) return;

            using (var editor = new FormEditorImagemBiometrica(cap.PngBytes, EtapasCatalogo.EhFacial(etapa), EtapasCatalogo.ObterTitulo(etapa)))
            {
                if (editor.ShowDialog(this) == DialogResult.OK)
                {
                    string categoria = EtapasCatalogo.EhFacial(etapa) ? "camera" : "biometria";
                    GuardarFicheiroCapturaReal(etapa, editor.ImagemEditadaBytes, categoria);
                    RegistarImagemEtapa(etapa, editor.ImagemEditadaBytes, cap.Origem + " (Editada)");
                }
            }
        }

        private string ProcurarCapturaRecente()
        {
            try
            {
                string pastaBase = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "SIBINAC",
                    "CapturasTemporarias");

                if (!Directory.Exists(pastaBase))
                    return null;

                var ficheiro = Directory.GetFiles(pastaBase, "*.*")
                    .Where(f =>
                    {
                        string ext = Path.GetExtension(f).ToLowerInvariant();
                        return ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".bmp" || ext == ".tif" || ext == ".tiff";
                    })
                    .OrderByDescending(f => File.GetLastWriteTime(f))
                    .FirstOrDefault();

                if (ficheiro != null && (DateTime.Now - File.GetLastWriteTime(ficheiro)).TotalSeconds <= 15)
                {
                    return ficheiro;
                }
            }
            catch
            {
            }
            return null;
        }

        private void GuardarFicheiroCapturaReal(EtapaAquisicao etapa, byte[] pngBytes, string subpasta)
        {
            if (pngBytes == null || pngBytes.Length == 0) return;
            try
            {
                string codigoRegisto = string.IsNullOrWhiteSpace(_registo.NumeroRegisto) ? _registo.NumeroCadastro : _registo.NumeroRegisto;
                string pastaDestino = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                    "SIBINAC",
                    "AquisicoesAoVivo",
                    SanitizarNomeFicheiro(codigoRegisto),
                    subpasta);

                Directory.CreateDirectory(pastaDestino);
                string nomeFicheiro = $"{EtapasCatalogo.ObterCodigoSlot(etapa)}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                string caminhoCompleto = Path.Combine(pastaDestino, nomeFicheiro);
                File.WriteAllBytes(caminhoCompleto, pngBytes);
            }
            catch
            {
            }
        }

        private static string SanitizarNomeFicheiro(string nome)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                nome = nome.Replace(c, '_');
            }
            return string.IsNullOrWhiteSpace(nome) ? "SEM_REGISTO" : nome.Trim();
        }

        private void RegistarImagemEtapa(EtapaAquisicao etapa, byte[] pngBytes, string origem)
        {
            bool ehFacial = EtapasCatalogo.EhFacial(etapa);
            int qualidade;
            using (var bmp = ImagemProcessamentoService.DeBytes(pngBytes))
            {
                qualidade = ImagemProcessamentoService.AvaliarQualidade(bmp, ehFacial);
            }

            int minimo = ehFacial ? 55 : 40;
            bool aprovada = qualidade >= minimo;

            _registo.Capturas[etapa] = new ImagemBiometricaCapturada
            {
                Etapa = etapa,
                CodigoSlot = EtapasCatalogo.ObterCodigoSlot(etapa),
                Titulo = EtapasCatalogo.ObterTitulo(etapa),
                PngBytes = pngBytes,
                HashSha256 = AquisicaoStorageService.CalcularSha256(pngBytes),
                Qualidade = qualidade,
                EncaixeValido = aprovada,
                Concluida = aprovada,
                CapturadaEm = DateTime.Now,
                Origem = origem
            };

            MostrarEtapa(_indiceAtual);
        }

        private void picPreview_Paint(object sender, PaintEventArgs e)
        {
            var etapa = EtapasCatalogo.Todas[_indiceAtual];
            if (!EtapasCatalogo.EhFacial(etapa)) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int w = picPreview.Width;
            int h = picPreview.Height;

            int boxW = Math.Min(250, (int)(w * 0.44f));
            int boxH = Math.Min(310, (int)(h * 0.78f));
            int boxX = (w - boxW) / 2;
            int boxY = Math.Max(28, (h - boxH) / 2 + 6);
            var molduraMeioCorpo = new Rectangle(boxX, boxY, boxW, boxH);

            int headW = (int)(boxW * 0.46f);
            int headH = (int)(boxH * 0.34f);
            var ovalCabeca = new Rectangle(boxX + (boxW - headW) / 2, boxY + 8, headW, headH);

            Color corGuia = _sujeitoBemPosicionado ? Color.FromArgb(74, 222, 128) : Color.FromArgb(233, 172, 0);

            using (var penGuia = new Pen(corGuia, 2.2f) { DashStyle = DashStyle.Dash })
            using (var penCabeca = new Pen(corGuia, 1.8f))
            {
                g.DrawRectangle(penGuia, molduraMeioCorpo);
                g.DrawEllipse(penCabeca, ovalCabeca);
            }

            int cinturaY = boxY + (int)(boxH * 0.86f);
            using (var penCintura = new Pen(Color.FromArgb(140, 255, 255, 255), 1.2f) { DashStyle = DashStyle.Dot })
            {
                g.DrawLine(penCintura, boxX - 18, cinturaY, boxX + boxW + 18, cinturaY);
            }

            string guia = etapa == EtapaAquisicao.FaceFrontal
                ? "MEIO CORPO FRONTAL (Cabeça à Cintura)"
                : (etapa == EtapaAquisicao.FaceLateralEsquerda
                    ? "MEIO CORPO — Perfil Esquerdo"
                    : "MEIO CORPO — Perfil Direito");

            using (var bg = new SolidBrush(Color.FromArgb(205, 40, 25, 18)))
            using (var f = new Font("Segoe UI", 8.5F, FontStyle.Bold))
            {
                var r = new Rectangle((w - 390) / 2, Math.Max(6, boxY - 26), 390, 22);
                g.FillRectangle(bg, r);
                g.DrawString(guia, f, new SolidBrush(corGuia), r, new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
            }
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (_indiceAtual > 0) MostrarEtapa(_indiceAtual - 1);
        }

        private void btnProximo_Click(object sender, EventArgs e)
        {
            var etapa = EtapasCatalogo.Todas[_indiceAtual];
            if (!_registo.TemCapturaValida(etapa))
            {
                MessageBox.Show("Conclua a etapa atual com qualidade válida antes de avançar.", "SIBINAC — Etapa Obrigatória",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_indiceAtual < EtapasCatalogo.Todas.Length - 1)
                MostrarEtapa(_indiceAtual + 1);
        }

        private void btnSubmeter_Click(object sender, EventArgs e)
        {
            PararCamera();

            _registo.NumeroCadastro = _camposDemograficos["cadastro"].Text.Trim();
            _registo.NumeroRegisto = _camposDemograficos["registo"].Text.Trim();
            _registo.NomeCompleto = _camposDemograficos["nome"].Text.Trim();
            _registo.NumeroBI = _camposDemograficos["bi"].Text.Trim();
            _registo.NomePai = _camposDemograficos["pai"].Text.Trim();
            _registo.NomeMae = _camposDemograficos["mae"].Text.Trim();
            _registo.DataNascimento = _camposDemograficos["nasc"].Text.Trim();
            _registo.Nacionalidade = _camposDemograficos["nac"].Text.Trim();
            _registo.NaturalDe = _camposDemograficos["nat"].Text.Trim();
            _registo.Provincia = _camposDemograficos["prov"].Text.Trim();
            _registo.Distrito = _camposDemograficos["dist"].Text.Trim();
            _registo.PostoAdministrativo = _camposDemograficos["pa"].Text.Trim();
            _registo.Localidade = _camposDemograficos["loc"].Text.Trim();
            _registo.Residencia = _camposDemograficos["res"].Text.Trim();
            _registo.Sexo = _cmbSexo.Text;
            _registo.EstadoCivil = _cmbEstadoCivil.Text;
            _registo.LocalTrabalho = _camposDemograficos["lt"].Text.Trim();
            _registo.DataIdentificacao = _camposDemograficos["di"].Text.Trim();
            _registo.EntidadeIdentificadora = _camposDemograficos["ei"].Text.Trim();
            _registo.EnderecoLocalTrabalho = _camposDemograficos["et"].Text.Trim();
            _registo.MotivoBoletim = _camposDemograficos["mot"].Text.Trim();

            if (string.IsNullOrWhiteSpace(_registo.NomeCompleto))
            {
                MessageBox.Show("Preencha o Nome Completo antes de submeter.", "SIBINAC — Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(_registo.NumeroBI))
            {
                MessageBox.Show("Preencha o B.I. Nº antes de submeter.", "SIBINAC — Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var ver = new FormVerificacaoSubmissao(_registo, _config))
            {
                if (ver.ShowDialog(this) == DialogResult.OK && ver.SubmetidoComSucesso)
                {
                    DesejaNovaAquisicao = ver.DesejaNovaAquisicao;
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
        }
    }
}