using System.Collections.Generic;

namespace SibinacDesktop.Models
{
    /// <summary>Zona de segmentação (ROI) de uma impressão no boletim.</summary>
    public class ZonaSegmentacao
    {
        public string Codigo { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float Largura { get; set; }
        public float Altura { get; set; }
        public float Angulo { get; set; }
        public bool Selecionada { get; set; }
    }

    /// <summary>
    /// Dados completos de uma captura de boletim (pessoa + registo +
    /// workflow de segmentação e pesquisa).
    /// </summary>
    public class BoletimCaptura
    {
        // Identificação do registo
        public string NumeroRegisto { get; set; }
        public string TipoRegisto { get; set; }
        public string Procurado { get; set; }
        public string Workflow { get; set; }

        // Dados demográficos
        public string NomeCompleto { get; set; }
        public string Alcunha { get; set; }
        public string NomePai { get; set; }
        public string NomeMae { get; set; }
        public string DataNascimento { get; set; }
        public string NumeroBI { get; set; }
        public string Naturalidade { get; set; }
        public string Nacionalidade { get; set; }
        public string Provincia { get; set; }
        public string Distrito { get; set; }
        public string PostoAdministrativo { get; set; }
        public string Localidade { get; set; }
        public string Residencia { get; set; }
        public string EstadoCivil { get; set; }
        public string Sexo { get; set; }
        public string NumeroProcesso { get; set; }
        public string NumeroAuto { get; set; }

        // Aquisição
        public string Boletim { get; set; }
        public string Impressoes { get; set; }
        public string Fonte { get; set; }

        // Pesquisa/submissão
        public string AdicionarUlf { get; set; }
        public string Isencoes { get; set; }
        public List<string> BasesPesquisa { get; set; } = new List<string>();
        public List<string> Infracoes { get; set; } = new List<string>();
        public List<ZonaSegmentacao> Zonas { get; set; } = new List<ZonaSegmentacao>();

        // Slots de imagem adquiridos
        public Dictionary<string, string> ImagensPorSlot { get; set; } = new Dictionary<string, string>();

        /// <summary>Imagens adquiridas por slot (bitmap) — gravadas em disco no submit.</summary>
        public Dictionary<string, System.Drawing.Image> ImagensBitmap { get; set; } =
            new Dictionary<string, System.Drawing.Image>();
    }
}
