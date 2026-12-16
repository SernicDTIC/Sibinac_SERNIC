using System;
using System.Collections.Generic;
using System.Drawing;

namespace SIBINAC.Pericia
{
    public enum TipoFilaPericial
    {
        ControloQualidade, // QCQ
        BuscaReversa,      // RVQ
        PessoaPessoa,      // TPQ
        PessoaLatente,     // TPLQ / PPQ
        LatenteLatente     // LLVQ
    }

    public enum OrigemAquisicao
    {
        Scanner,
        NIST,
        Imagem
    }

    public enum TipoDecisaoComparacao
    {
        NoDecision,
        Ident,
        Nonident
    }

    public class CandidatoComparacao
    {
        public int Posicao { get; set; }
        public string IdCandidato { get; set; }
        public string EstadoDecisao { get; set; } = "Sem decisão";
        public int Score { get; set; }
        public bool Visualizado { get; set; }
        public TipoDecisaoComparacao Decisao { get; set; }
        public string Observacao { get; set; } = string.Empty;
    }

    public class EventoWorkflowTransacao
    {
        public string From { get; set; }
        public string To { get; set; }
        public string Event { get; set; }
        public string Operator { get; set; }
        public string Host { get; set; }
        public DateTime DataHora { get; set; }
        public string Duracao { get; set; }
    }

    public class DetalhesTransacaoMBIS
    {
        public string Id { get; set; }
        public string WfoId { get; set; }
        public string StateId { get; set; }
        public string WorkflowId { get; set; }
        public string PersonId { get; set; }
        public string IncidentId { get; set; }
        public string DigitalJusticeId { get; set; }
        public DateTime DataTransacao { get; set; }
        public DateTime CollectionDate { get; set; }
        public string CbdWorkFile { get; set; }
        public string DpsDestinationUrl { get; set; }
        public string DpsSourceUrl { get; set; }
        public string BiosHost { get; set; }
        public string FirstManualUser { get; set; }
        public string CurrentState { get; set; }
        public string TotalElapsed { get; set; }
        public string ActiveTime { get; set; }
        public string IdleTime { get; set; }
        public string ElapsedCurrentState { get; set; }
        public List<EventoWorkflowTransacao> HistoricoWorkflow { get; set; } = new List<EventoWorkflowTransacao>();
    }

    public class CasoPericial
    {
        public string Id { get; set; }
        public string DossierId { get; set; }
        public string Nota { get; set; } = string.Empty;
        public string TipoRegisto { get; set; }
        public DateTime DataSubmissao { get; set; }
        public int Prioridade { get; set; }
        public string UsuarioOperador { get; set; }
        public string Agencia { get; set; }
        public string Estado { get; set; }
        public TipoFilaPericial Fila { get; set; }
        public OrigemAquisicao Origem { get; set; }

        // Dados Demográficos (Tab Demográficos)
        public string Procurado { get; set; } = "Não";
        public string NumeroAuto { get; set; } = "";
        public string NumeroProcesso { get; set; } = "215/18/06/26";
        public string NomeCompleto { get; set; } = "";
        public string Apelido { get; set; } = "";
        public string NomeProprio { get; set; } = "";
        public string NomeMeio { get; set; } = "";
        public string ApelidoSolteira { get; set; } = "";
        public string Alcunha { get; set; } = "";
        public string NomePai { get; set; } = "";
        public string NomeMae { get; set; } = "";
        public DateTime DataNascimento { get; set; } = new DateTime(1990, 5, 10);
        public string NumeroBI { get; set; } = "";
        public string Nacionalidade { get; set; } = "MOÇAMBICANA";
        public string Naturalidade { get; set; } = "INHAMBANE";
        public string Provincia { get; set; } = "INHAMBANE";
        public string Distrito { get; set; } = "MAXIXE";
        public string PostoAdministrativo { get; set; } = "";
        public string Localidade { get; set; } = "";
        public string Residencia { get; set; } = "FOMENTO MATOLA";
        public string EstadoCivil { get; set; } = "Solteiro(a)";
        public string Sexo { get; set; } = "Masculino";
        public string ClassificacaoCrime { get; set; } = "Outros";
        public string LocalCaptura { get; set; } = string.Empty;
        public DateTime DataCaptura { get; set; } = DateTime.Today;
        public string IdentidadeReal { get; set; } = string.Empty;
        public string Comentarios { get; set; } = string.Empty;
        public string Referencia { get; set; } = string.Empty;
        public bool EnviarEurodac { get; set; }

        // Metadados NIST Tipo 1
        public string TypeOfTrans { get; set; } = "TENPRINT_REC";
        public string DestAgency { get; set; } = "SERNIC_CENTRAL";
        public string OrigAgency { get; set; } = "DP_MAPUTO";
        public string TransControlNum { get; set; } = "TCN-2026-00981";
        public string TransControlRef { get; set; } = string.Empty;
        public string ScanRes { get; set; } = "19.69 ppmm (500 DPI)";
        public string TransRes { get; set; } = "19.69 ppmm (500 DPI)";

        public List<ImpressaoDedo> Impressoes { get; set; } = new List<ImpressaoDedo>();
        public List<CandidatoComparacao> Candidatos { get; set; } = new List<CandidatoComparacao>();
        public DetalhesTransacaoMBIS DetalhesTransacao { get; set; } = new DetalhesTransacaoMBIS();
    }

    public class ImpressaoDedo
    {
        public int NumeroDedo { get; set; } // 1..10 rolados, 11..14 planos/simultâneos
        public int CodigoDedo { get; set; }
        public string NomeDedo { get; set; }
        public string TipoCaptura { get; set; } = "Rolada";
        public bool IsPlano { get; set; }
        public string Padrao { get; set; } // W, L, R, A, U
        public int QualidadeNFIQ { get; set; } // Q: 105..151
        public int TotalMinucias { get; set; } // M: 52..106
        public string Status { get; set; } = "OK";
        public float AnguloRotacao { get; set; } = 0f;
        public byte[] ImagemBrutaBytes { get; set; }
        public bool Isento { get; set; }
        public string MotivoIsencao { get; set; } = "Nenhum";
        public string PreferenciaComposta { get; set; } = "Automático";
        public string ModoInversao { get; set; } = "Nenhum";
        public int LimiteMinucia { get; set; } = 35;
        public int Brilho { get; set; }
        public int Contraste { get; set; }
        public RectangleF BoundingBoxNormalizado { get; set; } = RectangleF.Empty;
        public List<PointF> Minucias { get; set; } = new List<PointF>();
    }

}
