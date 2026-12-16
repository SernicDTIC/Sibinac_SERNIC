using System.Drawing;

namespace SibinacDesktop.Controls
{
    /// <summary>
    /// Paleta institucional do SIBINAC — cores extraídas do emblema oficial
    /// «Sibinac logo.png»: vermelho institucional, dourado e ciano,
    /// sobre superfícies escuras quentes e fundos claros neutros.
    /// </summary>
    public static class Paleta
    {
        // Cores do emblema
        public static readonly Color Vermelho = Color.FromArgb(236, 61, 13);    // #EC3D0D — cor principal do logo
        public static readonly Color VermelhoEscuro = Color.FromArgb(196, 52, 14); // variante para texto/ícones
        public static readonly Color Dourado = Color.FromArgb(233, 172, 0);     // #E9AC00 — acento secundário do logo
        public static readonly Color CianoLogo = Color.FromArgb(112, 208, 240); // #70D0F0 — realce do logo

        // Núcleo escuro (tons quentes do emblema)
        public static readonly Color Noite = Color.FromArgb(18, 11, 8);         // fundo mais profundo
        public static readonly Color CastanhoNoite = Color.FromArgb(24, 15, 11); // primária escura
        public static readonly Color CastanhoPetroleo = Color.FromArgb(40, 25, 18); // sidebar/painéis
        public static readonly Color AzulNoite = Color.FromArgb(24, 15, 11);    // alias legado
        public static readonly Color AzulPetroleo = Color.FromArgb(40, 25, 18); // alias legado
        public static readonly Color AzulAco = Color.FromArgb(196, 52, 14);     // alias legado -> vermelho

        // Acentos tecnológicos
        public static readonly Color Ciano = Color.FromArgb(64, 178, 228);
        public static readonly Color CianoClaro = Color.FromArgb(112, 208, 240);
        public static readonly Color AzulBrilhante = Color.FromArgb(112, 208, 240);

        // Superfícies claras
        public static readonly Color FundoApp = Color.FromArgb(240, 244, 248); // fundo geral
        public static readonly Color FundoAvinado = Color.FromArgb(255, 248, 235); // superfície com tonalidade do logo
        public static readonly Color FundoAzulado = Color.FromArgb(255, 248, 235); // alias legado
        public static readonly Color FundoSuave = Color.FromArgb(233, 238, 243);
        public static readonly Color Cartao = Color.White;

        // Texto e linhas
        public static readonly Color Texto = Color.FromArgb(42, 27, 20);
        public static readonly Color TextoSuave = Color.FromArgb(118, 90, 70);
        public static readonly Color Borda = Color.FromArgb(203, 213, 225);
        public static readonly Color BordaForte = Color.FromArgb(152, 126, 106);

        // Semânticas
        public static readonly Color Perigo = Color.FromArgb(200, 60, 60);
        public static readonly Color Aviso = Color.FromArgb(217, 119, 6);
        public static readonly Color Sucesso = Color.FromArgb(5, 150, 105);
    }
}
