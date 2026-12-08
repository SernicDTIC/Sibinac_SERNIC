using System.Drawing;

namespace SibinacDesktop.Controls
{
    /// <summary>
    /// Paleta institucional do SIBINAC — visual tecnológico de alta gama,
    /// inspirado em sistemas internacionais de comparação biométrica (AFIS/ABIS):
    /// azul-noite profundo, acento ciano e superfícies claras frias.
    /// </summary>
    public static class Paleta
    {
        // Núcleo escuro
        public static readonly Color Noite = Color.FromArgb(10, 22, 40);        // fundo mais profundo
        public static readonly Color AzulNoite = Color.FromArgb(13, 27, 42);    // primária escura
        public static readonly Color AzulPetroleo = Color.FromArgb(15, 35, 60); // sidebar/painéis
        public static readonly Color AzulAco = Color.FromArgb(29, 91, 140);     // acento intermédio

        // Acentos tecnológicos
        public static readonly Color Ciano = Color.FromArgb(0, 170, 220);       // acento principal
        public static readonly Color CianoClaro = Color.FromArgb(0, 200, 230);  // destaque
        public static readonly Color AzulBrilhante = Color.FromArgb(56, 189, 248);

        // Superfícies claras
        public static readonly Color FundoApp = Color.FromArgb(240, 244, 248); // fundo geral
        public static readonly Color FundoAzulado = Color.FromArgb(227, 245, 254);
        public static readonly Color FundoSuave = Color.FromArgb(233, 238, 243);
        public static readonly Color Cartao = Color.White;

        // Texto e linhas
        public static readonly Color Texto = Color.FromArgb(30, 41, 59);
        public static readonly Color TextoSuave = Color.FromArgb(100, 116, 139);
        public static readonly Color Borda = Color.FromArgb(203, 213, 225);
        public static readonly Color BordaForte = Color.FromArgb(148, 163, 184);

        // Semânticas
        public static readonly Color Perigo = Color.FromArgb(200, 60, 60);
        public static readonly Color Aviso = Color.FromArgb(217, 119, 6);
        public static readonly Color Sucesso = Color.FromArgb(5, 150, 105);
    }
}
