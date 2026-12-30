using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using NTwain;
using NTwain.Data;

namespace SibinacDesktop.Services
{
    public sealed class ScannerService : IDisposable
    {
        private readonly object _sync = new object();
        private TwainSession _session;
        private DataSource _fonteAtual;
        private readonly List<Image> _imagens = new List<Image>();
        private readonly List<string> _resolucoes = new List<string>();
        private bool _cancelar;
        private int _ppiActual = 500;
        private bool _finalizado;
        private bool _eventosLigados;
        private bool _emAquisicao;

        public event Action<string> EstadoAlterado;
        public event Action<ResultadoDigitalizacao> DigitalizacaoConcluida;
        public event Action<Image> ImagemEmProcessamento;

        public bool TWAINDisponivel
        {
            get
            {
                try
                {
                    GarantirSessao();
                    return _session.GetSources().Any();
                }
                catch
                {
                    return false;
                }
            }
        }

        public IReadOnlyList<string> ListarFontes()
        {
            GarantirSessao();
            return _session.GetSources().Select(s => s.Name).Where(n => !string.IsNullOrWhiteSpace(n)).ToList();
        }

        public void IniciarAquisicao(string nomeFonte, IntPtr janelaHandle, int ppi = 500)
        {
            lock (_sync)
            {
                if (_emAquisicao)
                    throw new InvalidOperationException("Já existe uma digitalização em curso.");

                _emAquisicao = true;
                _cancelar = false;
                _finalizado = false;
                _imagens.Clear();
                _resolucoes.Clear();
                _ppiActual = ppi > 0 ? ppi : 500;
            }

            try
            {
                string fonteNome = ResolverNomeFonte(nomeFonte);

                DataSource fonte = AbrirFonte(nomeFonte);
                ConfigurarFonte(fonte);

                // Tenta sempre NoUI primeiro: é a via silenciosa preferida.
                // Se o driver não suportar ou falhar, cai para WIA e só depois
                // para a UI do driver (ShowUI).
                var rc = fonte.Enable(SourceEnableMode.NoUI, false, janelaHandle);

                if (rc != ReturnCode.Success)
                {
                    try { fonte.Close(); } catch { }
                    _fonteAtual = null;

                    // Digitalização silenciosa via WIA (não abre o Epson Scan).
                    if (IniciarAquisicaoWia(fonteNome))
                    {
                        NotificarEstado("A preparar o scanner para digitalização silenciosa...");
                        return;
                    }

                    // Último recurso: UI do driver.
                    fonte = AbrirFonte(nomeFonte);
                    ConfigurarFonte(fonte);
                    rc = fonte.Enable(SourceEnableMode.ShowUI, false, janelaHandle);
                }
                if (rc != ReturnCode.Success)
                {
                    Finalizar(new ResultadoDigitalizacao
                    {
                        Erro = FormatarMensagemErroAmigavel(nomeFonte, null)
                    });
                    return;
                }

                NotificarEstado("Scanner pronto. Coloque o documento e aguarde a digitalização.");
            }
            catch (Exception ex)
            {
                // Último recurso: se o TWAIN falhou por completo mas existe um
                // scanner WIA, tenta digitalizar por ele em silêncio.
                try
                {
                    if (IniciarAquisicaoWia(ResolverNomeFonte(nomeFonte)))
                    {
                        NotificarEstado("A digitalizar através do scanner do sistema...");
                        return;
                    }
                }
                catch { }

                Finalizar(new ResultadoDigitalizacao
                {
                    Erro = FormatarMensagemErroAmigavel(nomeFonte, ex.Message)
                });
            }
        }

        public static string FormatarMensagemErroAmigavel(string nomeFonte, string erroTecnico)
        {
            string fonte = NomeFonteAmigavel(nomeFonte);
            string lower = (erroTecnico ?? "").ToLowerInvariant();

            if (lower.Contains("nenhum scanner") ||
                lower.Contains("nenhuma fonte") ||
                lower.Contains("not found") ||
                lower.Contains("não encontrado") ||
                lower.Contains("nao encontrado") ||
                lower.Contains("no scanner") ||
                lower.Contains("offline") ||
                lower.Contains("desconect"))
            {
                return $"Não foi possível detetar o scanner{fonte}.\r\n\r\n" +
                       "O que pode fazer:\r\n" +
                       "  • Confirme se o scanner está ligado à corrente elétrica;\r\n" +
                       "  • Verifique se o cabo USB ou de rede está bem ligado ao computador;\r\n" +
                       "  • Certifique-se de que o controlador (driver) do scanner está instalado.\r\n\r\n" +
                       "Se preferir, pode importar a imagem do boletim já digitalizado.";
            }

            if (lower.Contains("ocupado") ||
                lower.Contains("busy") ||
                lower.Contains("em uso") ||
                lower.Contains("in use") ||
                lower.Contains("já aberto") ||
                lower.Contains("already open"))
            {
                return $"O scanner{fonte} está ocupado neste momento.\r\n\r\n" +
                       "O que pode fazer:\r\n" +
                       "  • Feche outros programas que possam estar a usar o scanner (como o Epson Scan);\r\n" +
                       "  • Aguarde alguns segundos e tente novamente.";
            }

            if (lower.Contains("no paper") ||
                lower.Contains("alimentador vazio") ||
                lower.Contains("nenhuma página") ||
                lower.Contains("não devolveu nenhuma imagem"))
            {
                return $"O scanner{fonte} não detetou nenhum documento.\r\n\r\n" +
                       "Verifique se o boletim está bem posicionado no vidro ou no alimentador (ADF) e tente novamente.";
            }

            if (lower.Contains("timeout") || lower.Contains("tempo limite"))
            {
                return $"O scanner{fonte} demorou demasiado tempo a responder.\r\n\r\n" +
                       "Verifique se o equipamento está pronto (sem luzes de erro), desligue e volte a ligar o cabo se necessário, e tente novamente.";
            }

            return $"Não foi possível estabelecer ligação com o scanner{fonte}.\r\n\r\n" +
                   "Por favor, verifique:\r\n" +
                   "  • Se o scanner está ligado e conectado ao computador;\r\n" +
                   "  • Se não existe outro programa a utilizar o scanner (ex.: Epson Scan);\r\n" +
                   "  • Se os cabos estão bem encaixados.\r\n\r\n" +
                   "Se o problema continuar, reinicie o scanner ou importe a imagem diretamente.";
        }

        private static string NomeFonteAmigavel(string nomeFonte)
        {
            return string.IsNullOrWhiteSpace(nomeFonte) ? "" : " «" + nomeFonte.Trim() + "»";
        }

        private string ResolverNomeFonte(string nomeFonte)
        {
            if (!string.IsNullOrWhiteSpace(nomeFonte))
                return nomeFonte;

            try
            {
                // «Automático» = scanner predefinido do sistema operativo.
                GarantirSessao();
                var predefinida = _session.DefaultSource;
                if (predefinida != null && !string.IsNullOrWhiteSpace(predefinida.Name))
                    return predefinida.Name;
                return ListarFontes().FirstOrDefault();
            }
            catch
            {
                return null;
            }
        }

        public void Cancelar()
        {
            lock (_sync)
            {
                _cancelar = true;
            }

            try
            {
                if (_session != null && _session.IsSourceEnabled)
                    _session.ForceStepDown(4);
            }
            catch
            {
            }
        }

        private DataSource AbrirFonte(string nomeFonte)
        {
            GarantirSessao();

            if (_session.CurrentSource != null && _session.CurrentSource.IsOpen)
                _session.CurrentSource.Close();

            DataSource fonte = null;
            if (!string.IsNullOrWhiteSpace(nomeFonte))
                fonte = _session.GetSources().FirstOrDefault(s => string.Equals(s.Name, nomeFonte, StringComparison.OrdinalIgnoreCase));

            fonte = fonte ?? _session.DefaultSource ?? _session.GetSources().FirstOrDefault();
            if (fonte == null)
                throw new InvalidOperationException("Nenhuma fonte TWAIN foi encontrada no sistema.");

            var rc = fonte.Open();
            if (rc != ReturnCode.Success)
                throw new InvalidOperationException("Não foi possível abrir a fonte TWAIN '" + fonte.Name + "' (código " + rc + ").");

            _fonteAtual = fonte;
            return fonte;
        }

        private void ConfigurarFonte(DataSource fonte)
        {
            try
            {
                var caps = fonte.Capabilities;
                if (caps.ICapXResolution.CanSet)
                    caps.ICapXResolution.SetValue((TWFix32)_ppiActual);
                if (caps.ICapYResolution.CanSet)
                    caps.ICapYResolution.SetValue((TWFix32)_ppiActual);
            }
            catch
            {
            }
        }

        private void GarantirSessao()
        {
            if (_session != null)
                return;

            var appId = TWIdentity.CreateFromAssembly(DataGroups.Image, Assembly.GetEntryAssembly());
            _session = new TwainSession(appId)
            {
                EnforceState = false,
                StopOnTransferError = true,
                SynchronizationContext = SynchronizationContext.Current
            };
            LigarEventos();

            var rc = _session.Open();
            if (rc != ReturnCode.Success)
            {
                _session = null;
                throw new InvalidOperationException("Não foi possível abrir o gestor TWAIN (código " + rc + ").");
            }
        }

        private void LigarEventos()
        {
            if (_eventosLigados || _session == null)
                return;

            _eventosLigados = true;
            _session.TransferReady += Session_TransferReady;
            _session.DataTransferred += Session_DataTransferred;
            _session.SourceDisabled += Session_FinalizarEvento;
            _session.TransferCanceled += Session_TransferCanceled;
            _session.TransferError += Session_TransferError;
        }

        private void Session_TransferReady(object sender, TransferReadyEventArgs e)
        {
            lock (_sync)
            {
                e.CancelAll = _cancelar || _imagens.Count > 0;
            }
        }

        private void Session_DataTransferred(object sender, DataTransferredEventArgs e)
        {
            Image imagem = ExtrairImagem(e);
            if (imagem == null)
                return;

            string resolucao = ExtrairResolucao(e);
            lock (_sync)
            {
                _imagens.Add(imagem);
                _resolucoes.Add(resolucao);
            }

            ImagemEmProcessamento?.Invoke((Image)imagem.Clone());
            NotificarEstado("Imagem digitalizada (" + imagem.Width + " x " + imagem.Height + ").");
        }

        private void Session_FinalizarEvento(object sender, EventArgs e)
        {
            Image imagem = null;
            string resolucao = null;
            bool cancelar;
            lock (_sync)
            {
                if (_imagens.Count > 0)
                {
                    imagem = _imagens[0];
                    resolucao = _resolucoes.Count > 0 ? _resolucoes[0] : null;
                }
                cancelar = _cancelar;
            }

            Finalizar(imagem != null
                ? new ResultadoDigitalizacao { Imagem = imagem, Resolucao = resolucao }
                : new ResultadoDigitalizacao { Erro = cancelar ? "Digitalização cancelada." : "O scanner não devolveu nenhuma imagem." });
        }

        private void Session_TransferCanceled(object sender, TransferCanceledEventArgs e)
        {
            Finalizar(new ResultadoDigitalizacao { Erro = "Digitalização cancelada." });
        }

        private void Session_TransferError(object sender, TransferErrorEventArgs e)
        {
            Finalizar(new ResultadoDigitalizacao { Erro = e.Exception?.Message ?? "Erro durante a digitalização (" + e.ReturnCode + ")." });
        }

        private void Finalizar(ResultadoDigitalizacao resultado)
        {
            lock (_sync)
            {
                if (_finalizado)
                    return;

                _finalizado = true;
                _emAquisicao = false;
                _cancelar = false;
            }

            if (resultado == null)
                resultado = new ResultadoDigitalizacao { Erro = "Digitalização terminada sem resultado." };

            if (resultado.Imagem == null && string.IsNullOrWhiteSpace(resultado.Erro) && _cancelar)
                resultado.Erro = "Digitalização cancelada.";

            // Reconhece e recorta apenas a área do papel, removendo o fundo
            // escuro da mesa/capa do scanner à volta da folha.
            if (resultado.Imagem != null)
            {
                NotificarEstado("A processar a imagem (reconhecimento do papel)...");
                try
                {
                    resultado.Imagem = AplicarRecortePapel(resultado.Imagem);
                }
                catch
                {
                    // Se o recorte falhar, entrega a imagem original — nunca
                    // deixar a aquisição "presa" à espera do utilizador.
                }
            }

            NotificarEstado(resultado.Erro ?? "Digitalização concluída.");
            DigitalizacaoConcluida?.Invoke(resultado);
        }

        private static Image ExtrairImagem(DataTransferredEventArgs e)
        {
            try
            {
                if (e.NativeData != IntPtr.Zero)
                {
                    using (var stream = e.GetNativeImageStream())
                    {
                        if (stream == null)
                            return null;

                        using (var original = Image.FromStream(stream))
                            return new Bitmap(original);
                    }
                }

                if (!string.IsNullOrWhiteSpace(e.FileDataPath) && File.Exists(e.FileDataPath))
                {
                    using (var original = Image.FromFile(e.FileDataPath))
                        return new Bitmap(original);
                }
            }
            catch
            {
            }

            return null;
        }

        private static string ExtrairResolucao(DataTransferredEventArgs e)
        {
            try
            {
                var info = e.ImageInfo;
                if (info != null && info.XResolution > 0)
                    return info.XResolution + " ppi";
            }
            catch
            {
            }

            return "500 ppi";
        }

        // ------------------------------------------------------------------
        // Digitalização silenciosa via WIA (Windows Image Acquisition)
        // ------------------------------------------------------------------

        private static bool WiaTemScanner()
        {
            try
            {
                dynamic dm = Activator.CreateInstance(Type.GetTypeFromProgID("WIA.DeviceManager"));
                foreach (dynamic di in dm.DeviceInfos)
                {
                    int tipo = -1;
                    try { tipo = (int)di.Type; } catch { }
                    if (tipo == 1) // 1 = Scanner
                        return true;
                }
            }
            catch { }
            return false;
        }

        /// <summary>
        /// Inicia uma digitalização silenciosa via WIA num thread STA.
        /// Devolve false se não existir nenhum dispositivo WIA de scanner.
        /// </summary>
        private bool IniciarAquisicaoWia(string nomeFonte)
        {
            if (!WiaTemScanner())
                return false;

            var contexto = SynchronizationContext.Current;
            var thread = new Thread(() =>
            {
                ResultadoDigitalizacao resultado;
                try
                {
                    resultado = EscanearViaWia(nomeFonte);
                }
                catch (Exception ex)
                {
                    resultado = new ResultadoDigitalizacao { Erro = ex.Message };
                }

                if (contexto != null)
                    contexto.Post(_ => Finalizar(resultado), null);
                else
                    Finalizar(resultado);
            })
            { IsBackground = true };
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            return true;
        }

        private ResultadoDigitalizacao EscanearViaWia(string nomeFonte)
        {
            dynamic dm;
            try
            {
                dm = Activator.CreateInstance(Type.GetTypeFromProgID("WIA.DeviceManager"));
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Não foi possível iniciar o WIA DeviceManager: " + ex.Message, ex);
            }

            dynamic dispositivo = null;
            string nomeEncontrado = null;
            foreach (dynamic di in dm.DeviceInfos)
            {
                int tipo = -1;
                try { tipo = (int)di.Type; } catch { }
                if (tipo != -1 && tipo != 1) // 1 = Scanner; tipo desconhecido → tenta na mesma
                    continue;

                if (!string.IsNullOrWhiteSpace(nomeFonte) && !NomeDispositivoCorresponde(di, nomeFonte))
                    continue;

                try
                {
                    dispositivo = di.Connect();
                    nomeEncontrado = NomeDispositivoWia(di);
                    break;
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(
                        "Não foi possível ligar ao scanner WIA '" + NomeDispositivoWia(di) + "': " + ex.Message, ex);
                }
            }

            if (dispositivo == null && !string.IsNullOrWhiteSpace(nomeFonte))
            {
                // O nome TWAIN nem sempre corresponde ao nome WIA — repete a
                // busca ignorando o nome e fica com o primeiro scanner.
                foreach (dynamic di in dm.DeviceInfos)
                {
                    int tipo = -1;
                    try { tipo = (int)di.Type; } catch { }
                    if (tipo != -1 && tipo != 1)
                        continue;
                    try
                    {
                        dispositivo = di.Connect();
                        nomeEncontrado = NomeDispositivoWia(di);
                        break;
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException(
                            "Não foi possível ligar ao scanner WIA '" + NomeDispositivoWia(di) + "': " + ex.Message, ex);
                    }
                }
            }

            if (dispositivo == null)
                throw new InvalidOperationException("Nenhum scanner WIA foi encontrado para a fonte '" + (nomeFonte ?? "automático") + "'.");

            // Força a mesa (flatbed): DocumentHandlingSelect é propriedade do
            // DISPOSITIVO — FEEDER=1, FLATBED=2. Sem isto o driver tenta usar o
            // alimentador e o Transfer falha.
            try
            {
                DefinirPropriedadeWia(dispositivo.Properties, "3088", 2); // FLATBED
                DefinirPropriedadeWia(dispositivo.Properties, "3096", 1); // Pages = 1
            }
            catch { }

            var itens = ListarItensCandidatos(dispositivo);
            if (itens.Count == 0)
                throw new InvalidOperationException("O scanner WIA '" + nomeEncontrado + "' não expõe nenhum item digitalizável.");

            // 500 ppi quando o driver o permitir (IDs WIA: XRES/YRES).
            foreach (dynamic item in itens)
            {
                try
                {
                    DefinirPropriedadeWia(item.Properties, "6147", _ppiActual);
                    DefinirPropriedadeWia(item.Properties, "6148", _ppiActual);
                }
                catch { }
            }

            string arquivo = Path.Combine(Path.GetTempPath(),
                "sibinac_scan_" + Guid.NewGuid().ToString("N") + ".png");

            object transferencia = null;
            Exception ultimoErro = null;

            // Alguns drivers WIA (ex.: Epson Perfection V-series) falham num
            // item mas funcionam noutro — tenta cada candidato.
            foreach (dynamic item in itens)
            {
                foreach (string fmt in new[]
                {
                    "{B96B3CAE-0728-11D3-9D7B-0000F81EF32E}", // wiaFormatPNG
                    "{B96B3CB1-0728-11D3-9D7B-0000F81EF32E}"  // wiaFormatJPEG
                })
                {
                    string tentativa = fmt.Contains("CB1")
                        ? Path.ChangeExtension(arquivo, ".jpg")
                        : arquivo;

                    try
                    {
                        transferencia = item.Transfer(tentativa, fmt);
                        arquivo = tentativa;
                        break;
                    }
                    catch (Exception ex)
                    {
                        ultimoErro = ex;
                        try { File.Delete(tentativa); } catch { }
                    }
                }
                if (transferencia != null)
                    break;
            }

            if (transferencia == null)
            {
                throw new InvalidOperationException(
                    FormatarMensagemErroAmigavel(nomeEncontrado, ultimoErro?.Message));
            }

            string caminho = ExtrairCaminhoTransferencia(transferencia) ?? arquivo;

            Image imagem;
            using (var original = Image.FromFile(caminho))
                imagem = new Bitmap(original);

            try { File.Delete(caminho); } catch { }
            try { File.Delete(arquivo); } catch { }

            bool cancelar;
            lock (_sync)
                cancelar = _cancelar;

            if (cancelar)
            {
                imagem.Dispose();
                return new ResultadoDigitalizacao { Erro = "Digitalização cancelada." };
            }

            return new ResultadoDigitalizacao { Imagem = imagem, Resolucao = _ppiActual + " ppi" };
        }

        private static bool NomeDispositivoCorresponde(dynamic deviceInfo, string nomeFonte)
        {
            string nomeWia = NomeDispositivoWia(deviceInfo);
            if (string.IsNullOrWhiteSpace(nomeWia))
                return true; // sem nome para comparar — aceita o primeiro scanner

            return nomeWia.IndexOf(nomeFonte, StringComparison.OrdinalIgnoreCase) >= 0 ||
                   nomeFonte.IndexOf(nomeWia, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string NomeDispositivoWia(dynamic deviceInfo)
        {
            return LerPropriedadeTexto(deviceInfo, "Name", "DeviceName", "Description", "Manufacturer", "Server");
        }

        private static string NomeItemWia(dynamic item)
        {
            return LerPropriedadeTexto(item, "Name", "Description");
        }

        private static string LerPropriedadeTexto(dynamic alvo, params string[] chaves)
        {
            foreach (string chave in chaves)
            {
                try
                {
                    var valor = alvo.Properties[chave].Value;
                    if (valor != null)
                        return valor.ToString();
                }
                catch { }
                try
                {
                    var valor = alvo.Properties.Item(chave).Value;
                    if (valor != null)
                        return valor.ToString();
                }
                catch { }
            }
            return string.Empty;
        }

        /// <summary>
        /// Devolve os itens WIA candidatas a digitalização, com a mesa
        /// (flatbed) primeiro e o alimentador (ADF) por último.
        /// </summary>
        private static List<dynamic> ListarItensCandidatos(dynamic dispositivo)
        {
            var mesa = new List<dynamic>();
            var alimentador = new List<dynamic>();

            foreach (dynamic item in dispositivo.Items)
            {
                string nome = NomeItemWia(item);
                bool pareceAlimentador =
                    nome.IndexOf("feeder", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    nome.IndexOf("adf", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    nome.IndexOf("document", StringComparison.OrdinalIgnoreCase) >= 0;

                (pareceAlimentador ? alimentador : mesa).Add(item);
            }

            mesa.AddRange(alimentador);
            return mesa;
        }

        private static void DefinirPropriedadeWia(dynamic propriedades, string idOuNome, object valor)
        {
            int idNumerico;
            bool ehNumerico = int.TryParse(idOuNome, out idNumerico);

            if (ehNumerico)
            {
                try
                {
                    dynamic prop = propriedades[idNumerico];
                    if (prop != null)
                    {
                        prop.Value = valor;
                        return;
                    }
                }
                catch { }
                try
                {
                    dynamic prop = propriedades.Item(idNumerico);
                    if (prop != null)
                    {
                        prop.Value = valor;
                        return;
                    }
                }
                catch { }
            }

            try
            {
                dynamic prop = propriedades[idOuNome];
                if (prop != null)
                {
                    prop.Value = valor;
                    return;
                }
            }
            catch { }
            try
            {
                dynamic prop = propriedades.Item(idOuNome);
                if (prop != null)
                    prop.Value = valor;
            }
            catch { }
        }

        private static string ExtrairCaminhoTransferencia(object transferencia)
        {
            if (transferencia == null)
                return null;

            string caminho = transferencia as string;
            if (!string.IsNullOrWhiteSpace(caminho))
                return caminho;

            // Em digitalizações multipágina o WIA devolve um Vector de caminhos.
            try
            {
                dynamic vetor = transferencia;
                int total = vetor.Count;
                for (int i = 1; i <= total; i++)
                {
                    string elemento = vetor.Item(i) as string;
                    if (!string.IsNullOrWhiteSpace(elemento))
                        return elemento;
                }
            }
            catch { }

            return null;
        }

        // ------------------------------------------------------------------
        // Reconhecimento e recorte do papel
        // ------------------------------------------------------------------

        private static Image AplicarRecortePapel(Image imagem)
        {
            try
            {
                Image recortada = RecortarPapel(imagem);
                if (!ReferenceEquals(recortada, imagem))
                    imagem.Dispose();
                return recortada;
            }
            catch
            {
                return imagem;
            }
        }

        /// <summary>
        /// Detecta a região do papel (zona clara) no fundo escuro do scanner e
        /// devolve uma nova imagem apenas com essa área. Se a deteção falhar,
        /// devolve a imagem original.
        /// </summary>
        private static Image RecortarPapel(Image origem)
        {
            int w = origem.Width;
            int h = origem.Height;
            if (w < 300 || h < 300)
                return origem;

            const int maxDimensao = 700;
            float escalaAmostra = Math.Min(1f, maxDimensao / (float)Math.Max(w, h));
            int sw = Math.Max(1, (int)(w * escalaAmostra));
            int sh = Math.Max(1, (int)(h * escalaAmostra));

            RectangleF caixa;
            using (var amostra = new Bitmap(sw, sh, PixelFormat.Format24bppRgb))
            {
                using (var g = Graphics.FromImage(amostra))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.DrawImage(origem, 0, 0, sw, sh);
                }

                caixa = DetectarCaixaPapel(amostra);
            }

            if (caixa.IsEmpty)
                return origem;

            // Converte as coordenadas da amostra para a imagem original.
            float fx = w / (float)sw;
            float fy = h / (float)sh;
            int margem = Math.Max(4, (int)(Math.Min(w, h) * 0.01f));

            int x = Math.Max(0, (int)Math.Floor(caixa.Left * fx) - margem);
            int y = Math.Max(0, (int)Math.Floor(caixa.Top * fy) - margem);
            int direita = Math.Min(w, (int)Math.Ceiling(caixa.Right * fx) + margem);
            int baixo = Math.Min(h, (int)Math.Ceiling(caixa.Bottom * fy) + margem);

            int largura = direita - x;
            int altura = baixo - y;
            if (largura < 50 || altura < 50)
                return origem;

            // Se o recorte cobre praticamente tudo, não há nada a ganhar.
            if (largura >= w * 0.97f && altura >= h * 0.97f)
                return origem;

            var recorte = new Bitmap(largura, altura);
            using (var g = Graphics.FromImage(recorte))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(origem,
                    new Rectangle(0, 0, largura, altura),
                    new Rectangle(x, y, largura, altura),
                    GraphicsUnit.Pixel);
            }

            return recorte;
        }

        /// <summary>
        /// Encontra o retângulo que envolve a zona clara (papel) usando um
        /// limiar de Otsu sobre a luminância, em coordenadas da imagem amostra.
        /// </summary>
        private static RectangleF DetectarCaixaPapel(Bitmap amostra)
        {
            int w = amostra.Width;
            int h = amostra.Height;
            if (w < 50 || h < 50)
                return RectangleF.Empty;

            var dados = amostra.LockBits(
                new Rectangle(0, 0, w, h),
                ImageLockMode.ReadOnly,
                PixelFormat.Format24bppRgb);

            int stride = Math.Abs(dados.Stride);
            byte[] pixels = new byte[stride * h];
            Marshal.Copy(dados.Scan0, pixels, 0, pixels.Length);
            amostra.UnlockBits(dados);

            // Luminância por pixel.
            var lum = new byte[w * h];
            var histograma = new int[256];
            for (int y = 0; y < h; y++)
            {
                int linha = y * stride;
                int baseIdx = y * w;
                for (int x = 0; x < w; x++)
                {
                    int i = linha + x * 3;
                    int l = (pixels[i + 2] * 299 + pixels[i + 1] * 587 + pixels[i] * 114) / 1000;
                    lum[baseIdx + x] = (byte)l;
                    histograma[l]++;
                }
            }

            int limiar = LimiarOtsu(histograma);
            int total = w * h;

            // Passagem 1: limiar de Otsu com fração mínima — candidato amplo.
            RectangleF caixa1 = EncontrarCaixa(brilho => brilho > limiar, w, h, lum,
                Math.Max(4, (int)(Math.Min(w, h) * 0.08)));

            // Passagem 2: limiar estrito (papel quase branco) com fração maior —
            // aperta as bordas e elimina sombras/margens que não são documento.
            int limiarEstrito = Math.Max(limiar, 175);
            RectangleF caixa2 = EncontrarCaixa(brilho => brilho > limiarEstrito, w, h, lum,
                Math.Max(4, (int)(Math.Min(w, h) * 0.15)));

            RectangleF caixaFinal = !caixa2.IsEmpty ? caixa2 : caixa1;
            if (caixaFinal.IsEmpty)
                return RectangleF.Empty;

            return caixaFinal;
        }

        /// <summary>
        /// Projeção em linhas/colunas: encontra o retângulo que contém os
        /// pixels que satisfazem o predicado (papel claro), com validação de
        /// tamanho mínimo e densidade.
        /// </summary>
        private static RectangleF EncontrarCaixa(Func<int, bool> ehClaro, int w, int h, byte[] lum, int fracaoMin)
        {
            int minY = h, maxY = -1, minX = w, maxX = -1;
            for (int y = 0; y < h; y++)
            {
                int contagem = 0;
                int baseIdx = y * w;
                for (int x = 0; x < w; x++)
                    if (ehClaro(lum[baseIdx + x]))
                        contagem++;
                if (contagem >= fracaoMin)
                {
                    if (y < minY) minY = y;
                    maxY = y;
                }
            }
            for (int x = 0; x < w; x++)
            {
                int contagem = 0;
                for (int y = 0; y < h; y++)
                    if (ehClaro(lum[y * w + x]))
                        contagem++;
                if (contagem >= fracaoMin)
                {
                    if (x < minX) minX = x;
                    maxX = x;
                }
            }

            if (maxX < minX || maxY < minY)
                return RectangleF.Empty;

            int bw = maxX - minX + 1;
            int bh = maxY - minY + 1;
            if (bw < w * 0.15f || bh < h * 0.15f)
                return RectangleF.Empty;

            int dentro = 0;
            for (int y = minY; y <= maxY; y++)
            {
                int baseIdx = y * w;
                for (int x = minX; x <= maxX; x++)
                    if (ehClaro(lum[baseIdx + x]))
                        dentro++;
            }
            if (dentro < bw * bh * 0.25)
                return RectangleF.Empty;

            return new RectangleF(minX, minY, bw, bh);
        }

        private static int LimiarOtsu(int[] histograma)
        {
            double somaTotal = 0;
            int total = 0;
            for (int i = 0; i < 256; i++)
            {
                somaTotal += i * histograma[i];
                total += histograma[i];
            }
            if (total == 0)
                return 128;

            double somaFundo = 0, pesoFundo = 0, melhor = -1;
            int limiar = 128;
            for (int t = 0; t < 256; t++)
            {
                pesoFundo += histograma[t];
                if (pesoFundo == 0)
                    continue;
                double pesoFrente = total - pesoFundo;
                if (pesoFrente == 0)
                    break;

                somaFundo += t * histograma[t];
                double mediaFundo = somaFundo / pesoFundo;
                double mediaFrente = (somaTotal - somaFundo) / pesoFrente;
                double entre = pesoFundo * pesoFrente * (mediaFundo - mediaFrente) * (mediaFundo - mediaFrente);
                if (entre > melhor)
                {
                    melhor = entre;
                    limiar = t;
                }
            }
            return limiar;
        }

        private void NotificarEstado(string estado)
        {
            EstadoAlterado?.Invoke(estado);
        }

        public void Dispose()
        {
            TwainSession session;
            lock (_sync)
            {
                session = _session;
                _session = null;
            }

            if (session == null)
                return;

            try
            {
                if (session.IsSourceOpen)
                    session.CurrentSource?.Close();
                if (session.IsDsmOpen)
                    session.Close();
            }
            catch
            {
            }
        }
    }
}
