using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace SibinacDesktop.Models
{
    /// <summary>
    /// Modelo que representa um boletim digitalizado (frente e verso + dados demográficos),
    /// armazenado sem extração de impressões digitais para posterior carregamento na Captura de Boletim.
    /// </summary>
    public class BoletimDigitalizado
    {
        public long Id { get; set; }
        public Guid ClientOperationId { get; set; } = Guid.NewGuid();
        public string NumeroRegisto { get; set; }

        // Metadados de aquisição
        public string TipoRegisto { get; set; }
        public string Procurado { get; set; }
        public string NumeroProcesso { get; set; }
        public string NumeroAuto { get; set; }
        public string TipoBoletim { get; set; }
        public string TipoImpressoes { get; set; }
        public int ResolucaoPpi { get; set; } = 500;
        public bool UsarAdf { get; set; }
        public string Fonte { get; set; }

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
        public string Infracoes { get; set; }

        // Imagens digitalizadas (bytes PNG)
        public byte[] ImagemFrente { get; set; }
        public byte[] ImagemVerso { get; set; }
        public string FrenteDimensoes { get; set; }
        public string VersoDimensoes { get; set; }
        public bool TemFrente { get; set; }
        public bool TemVerso { get; set; }

        // Estado e auditoria
        public string Status { get; set; } = "Digitalizado";
        public bool JaCapturadoNaBd { get; set; }
        public string OperadorNome { get; set; }
        public string OperadorPerfil { get; set; }
        public DateTime CriadoEm { get; set; } = DateTime.Now;
        public DateTime AtualizadoEm { get; set; } = DateTime.Now;
        public DateTime? CapturadoEm { get; set; }

        public string ResumoPaginas
        {
            get
            {
                if (TemFrente && TemVerso) return "Frente + Verso";
                if (TemFrente) return "Só Frente";
                if (TemVerso) return "Só Verso";
                return "Sem imagem";
            }
        }

        public List<string> ObterListaInfracoes()
        {
            var lista = new List<string>();
            if (string.IsNullOrWhiteSpace(Infracoes)) return lista;
            foreach (var parte in Infracoes.Split(new[] { ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string limpo = parte.Trim();
                if (limpo.Length > 0) lista.Add(limpo);
            }
            return lista;
        }

        public static byte[] ImagemParaBytesPng(Image imagem)
        {
            if (imagem == null) return null;
            using (var ms = new MemoryStream())
            {
                imagem.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        public static Image BytesParaImagem(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) return null;
            using (var ms = new MemoryStream(bytes))
            using (var temp = Image.FromStream(ms))
            {
                return new Bitmap(temp);
            }
        }
    }
}
