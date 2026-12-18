using System;
using System.Collections.Generic;

namespace SibinacDesktop.Forms.AoVivo.AquisicaoAoVivo
{
    public enum NivelOrganicoSernic
    {
        Brigada,
        PostoSernic,
        DireccaoDistrital,
        DireccaoProvincial,
        DireccaoNacional,
        DireccaoGeralDIRP
    }

    public enum EtapaAquisicao
    {
        MaoDireitaRoladas = 0,
        MaoEsquerdaRoladas = 1,
        QuatroDedosEsquerda = 2,
        QuatroDedosDireita = 3,
        DoisPolegares = 4,
        PalmaDireita = 5,
        LateralPalmaDireita = 6,
        PalmaEsquerda = 7,
        LateralPalmaEsquerda = 8,
        FaceFrontal = 9,
        FaceLateralEsquerda = 10,
        FaceLateralDireita = 11,
        DadosDemograficos = 12
    }

    public sealed class ConfiguracaoEstacao
    {
        public NivelOrganicoSernic Nivel { get; set; } = NivelOrganicoSernic.DireccaoGeralDIRP;
        public string NomeUnidade { get; set; } = "DIRP — Departamento de Identificação e Registo Policial";
        public string CodigoUnidade { get; set; } = "0101-02";
        public string Provincia { get; set; } = "Maputo";
        public string Distrito { get; set; } = "KaMpfumo";
        public string UrlServidorCentral { get; set; } = "";
        public bool ModoOfflineForcado { get; set; } = false;
        public string ModeloScanner { get; set; } = "IDEMIA Live-Scan Biométrico";
    }

    public sealed class ImagemBiometricaCapturada
    {
        public EtapaAquisicao Etapa { get; set; }
        public string CodigoSlot { get; set; }
        public string Titulo { get; set; }
        public byte[] PngBytes { get; set; }
        public string HashSha256 { get; set; }
        public int Qualidade { get; set; }
        public bool EncaixeValido { get; set; }
        public bool Concluida { get; set; }
        public DateTime CapturadaEm { get; set; }
        public string Origem { get; set; } = "IDEMIA Live-Scan";
    }

    public sealed class RegistoAquisicaoAoVivo
    {
        public string NumeroRegisto { get; set; }
        public string NumeroCadastro { get; set; }
        public string Agente { get; set; }
        public NivelOrganicoSernic NivelOrganico { get; set; }
        public string NomeUnidade { get; set; }
        public DateTime CriadoEm { get; set; } = DateTime.Now;
        public string EstadoSincronizacao { get; set; } = "PendenteSincronizacao";
        public string HashIntegridadeGeral { get; set; }

        // Dados Demográficos (MODELO-BIP — exatamente como na foto)
        public string NomeCompleto { get; set; } = "";
        public string NomePai { get; set; } = "";
        public string NomeMae { get; set; } = "";
        public string DataNascimento { get; set; } = "";
        public string Nacionalidade { get; set; } = "MOÇAMBICANA";
        public string NaturalDe { get; set; } = "";
        public string Provincia { get; set; } = "";
        public string Distrito { get; set; } = "";
        public string PostoAdministrativo { get; set; } = "";
        public string Localidade { get; set; } = "";
        public string NumeroBI { get; set; } = "";
        public string Residencia { get; set; } = "";
        public string Sexo { get; set; } = "Masculino";
        public string EstadoCivil { get; set; } = "Solteiro(a)";
        public string LocalTrabalho { get; set; } = "";
        public string EntidadeIdentificadora { get; set; } = "SERNIC - DIRP";
        public string DataIdentificacao { get; set; } = DateTime.Now.ToString("dd/MM/yyyy");
        public string EnderecoLocalTrabalho { get; set; } = "";
        public string MotivoBoletim { get; set; } = "Identificação Pessoal";

        public Dictionary<EtapaAquisicao, ImagemBiometricaCapturada> Capturas { get; set; }
            = new Dictionary<EtapaAquisicao, ImagemBiometricaCapturada>();

        public bool TemCapturaValida(EtapaAquisicao etapa)
        {
            return Capturas.TryGetValue(etapa, out var cap) && cap != null && cap.Concluida && cap.PngBytes != null && cap.PngBytes.Length > 0;
        }
    }

    public static class EtapasCatalogo
    {
        public static readonly EtapaAquisicao[] Todas =
        {
            EtapaAquisicao.MaoDireitaRoladas,
            EtapaAquisicao.MaoEsquerdaRoladas,
            EtapaAquisicao.QuatroDedosEsquerda,
            EtapaAquisicao.QuatroDedosDireita,
            EtapaAquisicao.DoisPolegares,
            EtapaAquisicao.PalmaDireita,
            EtapaAquisicao.LateralPalmaDireita,
            EtapaAquisicao.PalmaEsquerda,
            EtapaAquisicao.LateralPalmaEsquerda,
            EtapaAquisicao.FaceFrontal,
            EtapaAquisicao.FaceLateralEsquerda,
            EtapaAquisicao.FaceLateralDireita,
            EtapaAquisicao.DadosDemograficos
        };

        public static string ObterTitulo(EtapaAquisicao e)
        {
            switch (e)
            {
                case EtapaAquisicao.MaoDireitaRoladas: return "A.1 — Mão Direita (5 dedos)";
                case EtapaAquisicao.MaoEsquerdaRoladas: return "A.2 — Mão Esquerda (5 dedos)";
                case EtapaAquisicao.QuatroDedosEsquerda: return "A.3 — 4 Dedos Mão Esquerda";
                case EtapaAquisicao.QuatroDedosDireita: return "A.4 — 4 Dedos Mão Direita";
                case EtapaAquisicao.DoisPolegares: return "A.5 — 2 Polegares (simultâneo)";
                case EtapaAquisicao.PalmaDireita: return "A.6 — Palma Direita";
                case EtapaAquisicao.LateralPalmaDireita: return "A.7 — Lateral Palma Direita";
                case EtapaAquisicao.PalmaEsquerda: return "A.8 — Palma Esquerda";
                case EtapaAquisicao.LateralPalmaEsquerda: return "A.9 — Lateral Palma Esquerda";
                case EtapaAquisicao.FaceFrontal: return "B.1 — Face Frontal";
                case EtapaAquisicao.FaceLateralEsquerda: return "B.2 — Face Lateral Esquerda";
                case EtapaAquisicao.FaceLateralDireita: return "B.3 — Face Lateral Direita";
                case EtapaAquisicao.DadosDemograficos: return "C — Dados Demográficos";
                default: return e.ToString();
            }
        }

        public static bool EhFacial(EtapaAquisicao e)
        {
            return e == EtapaAquisicao.FaceFrontal
                || e == EtapaAquisicao.FaceLateralEsquerda
                || e == EtapaAquisicao.FaceLateralDireita;
        }

        public static bool EhPalmar(EtapaAquisicao e)
        {
            return e == EtapaAquisicao.PalmaDireita
                || e == EtapaAquisicao.LateralPalmaDireita
                || e == EtapaAquisicao.PalmaEsquerda
                || e == EtapaAquisicao.LateralPalmaEsquerda;
        }

        public static string ObterCodigoSlot(EtapaAquisicao e)
        {
            return e.ToString().ToUpperInvariant();
        }

        public static string ObterNomeNivel(NivelOrganicoSernic n)
        {
            switch (n)
            {
                case NivelOrganicoSernic.Brigada: return "Brigada Móvel";
                case NivelOrganicoSernic.PostoSernic: return "Posto do SERNIC";
                case NivelOrganicoSernic.DireccaoDistrital: return "Direcção Distrital";
                case NivelOrganicoSernic.DireccaoProvincial: return "Direcção Provincial";
                case NivelOrganicoSernic.DireccaoNacional: return "Direcção Nacional";
                case NivelOrganicoSernic.DireccaoGeralDIRP: return "Direcção Geral (DIRP)";
                default: return n.ToString();
            }
        }
    }
}
